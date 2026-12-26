using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ChanganApp
{
    public sealed class Compatibility
    {
        public bool Blocked, Warning, Unknown;
        readonly List<string> reasons=new List<string>();
        public string Report(Func<string,string> t)
        {
            var title=Blocked?"FitNo":Warning?"FitWarn":Unknown?"FitUnknown":"FitYes";
            return t(title)+(reasons.Count==0?"":"\n"+string.Join("\n",reasons));
        }

        public static Compatibility Evaluate(ApkInfo apk,DeviceProfile device,Func<string,string> t,
            bool checkedPackages=false,long? installed=null,ApkInfo previous=null)
        {
            var result=new Compatibility();
            var lines=result.reasons;
            if(apk.Split!=null || apk.NeedsSplits){
                result.Blocked=true;
                lines.Add(t("FitSplit"));
            }
            if(device==null){
                result.Unknown=true;
                lines.Add(t("FitConnect"));
                return result;
            }
            int sdk;
            if(!device.Api.HasValue || !int.TryParse(apk.Minimum,out sdk)){
                result.Unknown=true;lines.Add("API · "+t("ProfileUnknown"));
            }else if(sdk>device.Api.Value){
                result.Blocked=true;lines.Add("minSdk "+sdk+" > API "+device.Api);
            }
            if(apk.Abis.Count>0 && (device.Abis==null || !device.Abis.Split(',').Any(apk.Abis.Contains))){
                if(device.PrimaryOnly || device.Abis==null)result.Unknown=true;
                else result.Blocked=true;
                lines.Add("ABI · "+string.Join(", ",apk.Abis)+" / "+(device.Abis??t("ProfileUnknown")));
            }
            if(!device.FreeKiB.HasValue){
                result.Unknown=true;lines.Add(t("ProfileFree")+" · "+t("ProfileUnknown"));
            }else if(device.FreeKiB.Value<(apk.Bytes+1023)/1024){
                result.Warning=true;lines.Add(t("FitSpace"));
            }
            if(!checkedPackages){
                result.Unknown=true;lines.Add(t("FitInstalled")+" · "+t("ProfileUnknown"));
            }
            if(installed.HasValue){
                long code;
                lines.Add(t("FitInstalled")+" · "+installed+" → "+(apk.Code??"?"));
                if(!long.TryParse(apk.Code,out code))result.Unknown=true;
                else if(installed.Value>code){result.Warning=true;lines.Add(t("FitOlder"));}
                if(previous==null || previous.Package!=apk.Package || previous.Certificates.Count==0 || apk.Certificates.Count==0){
                    result.Unknown=true;lines.Add(t("ApkSign")+" · "+t("ProfileUnknown"));
                }else if(!apk.Certificates.SetEquals(previous.Certificates)){
                    result.Warning=true;lines.Add(t("FitCertificate"));
                }
            }
            return result;
        }

        // Never insert arbitrary manifest values or device paths into a shell command.
        public static async Task<Compatibility> Check(ApkInfo apk, DeviceProfile device, Func<string,string> t,
            Func<string,Task<string>> shell, Func<string,string,Task> pull)
        {
            bool known=false;
            long? version=null;
            ApkInfo previous=null;
            if(device!=null && Regex.IsMatch(apk.Package,@"\A[A-Za-z][A-Za-z0-9_]*(?:\.[A-Za-z][A-Za-z0-9_]*)*\z")){
                try{
                    var response=await shell("pm list packages -f --show-versioncode "+apk.Package+" && echo __735_LIST_OK__");
                    known=response.Contains("__735_LIST_OK__") && !response.Contains("Error");
                    foreach(string raw in response.Split('\n')){
                        var line=raw.Trim();
                        if(!line.StartsWith("package:",StringComparison.Ordinal))continue;
                        var match=Regex.Match(line,@"^package:(.+)=(\S+)\s+versionCode:(\d+)$");
                        if(!match.Success){known=false;continue;}
                        if(match.Groups[2].Value!=apk.Package)continue;
                        long code;
                        if(!long.TryParse(match.Groups[3].Value,out code)){known=false;break;}
                        version=code;
                        var remote=match.Groups[1].Value;
                        // Bound USB work. A missing fingerprint is never considered a match.
                        if(apk.Certificates.Count>0 && Regex.IsMatch(remote,@"\A/[a-zA-Z0-9_./=+~-]+\.apk\z") && !remote.Contains("..")){
                            var size=await shell("stat -c %s '"+remote+"'");
                            long bytes;
                            if(long.TryParse(size.Trim(),out bytes) && bytes>0 && bytes<=32*1024*1024){
                                var path=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".apk");
                                try{
                                    await pull(remote,path);
                                    previous=await Task.Run(()=>ApkLabel.Inspect(path,false));
                                }finally{File.Delete(path);}
                            }
                        }
                        break;
                    }
                }catch(IOException){}catch(TimeoutException){}catch(InvalidDataException){}catch(UnauthorizedAccessException){}
            }
            return Evaluate(apk,device,t,known,version,previous);
        }
    }
}