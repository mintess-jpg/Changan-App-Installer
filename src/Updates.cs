using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Net.Http;
using System.Security.Cryptography;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ChanganApp
{
    internal sealed class Updates
    {
        internal const string Current="v2.1.0-beta.4";
        const string Repo="mintess-jpg/Changan-App-Installer";
        const string Modulus="mRow3/jpRGADmQtdBXB/SfqYhiytfUo70saXIlv7ub4ROYZK5G9nFu5RSfmhRoqLXMbvzuWIjToAD4LuQ+Id/+yFkKs5UsT3dD74QYefcTKEDJTklOivPUuMwDYbgcd387jEDvlMvH8VGNzhlJlHT7TFI9OrLwap2casbp2EvPVeW7R4sLZKGXPKGbxuP4ieq2PLoAL6UF6uvyJCpfR1VhYEs8BRIDJ7r5fG/BCf2LuK0gaKFBBq/5kvJTkDvkhSqqmjkS8UxA74WFu9kft5olMqsq8eZ/3IQQJgQoNG1hImCI6TqfUWvDMPUWATK6Bb5IM/qcez83llr4NVUP04VNjIouwK9n1o63s2u+tRvj9AhE6F4TIzoWfjUDRZ5vhzIaytyY3Tt2hklQ5p5a5H4xRoWbJPNVUJCSy8C4AXr+moMwQsNZCS0U8rMupRhjWfUEV8XS4jDinoksBQ32kTU/0h8kIikSmZMbsVwGPWq1LWt1wHtPaQxQFZpvi0JRkp";
        [DataContract] internal class Release {
            [DataMember] public string tag_name {get;set;}
            [DataMember] public string body {get;set;}
            [DataMember] public bool prerelease {get;set;}
            [DataMember] public bool draft {get;set;}
            [DataMember] public Asset[] assets {get;set;}
        }
        [DataContract] internal class Asset {
            [DataMember] public string name {get;set;}
            [DataMember] public long size {get;set;}
        }
        internal static int Active;
        internal bool Auto=true,Preview;
        internal string Skip="",Tag,Notes,Name;
        internal long Size;
        string hash;
        readonly string prefs=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Changan735","updates.cfg");
        internal Updates(){
            try{
                var lines=File.ReadAllLines(prefs);
                if(lines.Length==3){Auto=lines[0]=="1";Preview=lines[1]=="1";Skip=lines[2];}
            }catch(IOException){}catch(UnauthorizedAccessException){}
        }
        internal void Save(){
            Directory.CreateDirectory(Path.GetDirectoryName(prefs));
            File.WriteAllLines(prefs,new[]{Auto?"1":"0",Preview?"1":"0",Skip});
        }
        // Published tags use stable or numbered beta/rc identifiers.
        internal static Version Rank(string tag){
            var m=Regex.Match(tag??"", @"\Av(0|[1-9]\d{0,7})\.(0|[1-9]\d{0,7})\.(0|[1-9]\d{0,7})(?:-(beta|rc)\.(0|[1-9]\d{0,7}))?\z",RegexOptions.ECMAScript);
            if(!m.Success)return null;
            var g=m.Groups;
            return new Version(int.Parse(g[1].Value),int.Parse(g[2].Value),int.Parse(g[3].Value),
                !g[4].Success?int.MaxValue:(g[4].Value=="rc"?100000000:0)+int.Parse(g[5].Value));
        }
        internal static Release Choose(Release[] releases,bool preview){
            return releases.Where(r=>r!=null&&!r.draft&&Rank(r.tag_name)!=null&&Rank(r.tag_name)>Rank(Current)
                &&(preview||(!r.prerelease&&!r.tag_name.Contains("-")))).OrderByDescending(r=>Rank(r.tag_name)).FirstOrDefault();
        }
        internal static string Package(string tag,bool windows,bool deb){
            if(windows)return "Changan-App-Installer-"+tag+".zip";
            if(!deb)return "Changan735-linux-x64.tar.gz";
            if(tag.Contains("-rc."))throw new NotSupportedException();
            return "changan735_"+tag.Substring(1).Replace("-beta.","-")+"_amd64.deb";
        }
        internal static string Verify(byte[] data,byte[] sig,string tag,string name,long size){
            var key=new RSAParameters{Modulus=Convert.FromBase64String(Modulus),Exponent=new byte[]{1,0,1}};
#if NET8_0
            using(var rsa=RSA.Create()){
                rsa.ImportParameters(key);
                if(!rsa.VerifyData(data,sig,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1))throw new InvalidDataException();
#else
            using(var rsa=new RSACryptoServiceProvider()){
                rsa.ImportParameters(key);
                if(!rsa.VerifyData(data,"SHA256",sig))throw new InvalidDataException();
#endif
            }
            var lines=Encoding.ASCII.GetString(data).Split('\n');
            if(lines[0]!=tag||size<=0||size>536870912)throw new InvalidDataException();
            var match=lines.Skip(1).Where(x=>x.Length>64&&x.Substring(64)==" "+size+" "+name).ToArray();
            if(match.Length!=1||!Regex.IsMatch(match[0],"^[a-f0-9]{64} "))throw new InvalidDataException();
            return match[0].Substring(0,64);
        }
        static readonly HttpClient Client=new HttpClient();
        static async Task<long> Fetch(string url,Stream target,long limit,int seconds){
            using(var timer=new CancellationTokenSource(TimeSpan.FromSeconds(seconds)))
            using(var request=new HttpRequestMessage(HttpMethod.Get,url)){
                request.Headers.UserAgent.ParseAdd("Changan735/2.1");
                using(var response=await Client.SendAsync(request,HttpCompletionOption.ResponseHeadersRead,timer.Token)){
                    if((int)response.StatusCode==403||(int)response.StatusCode==429)throw new InvalidOperationException("UpdateLimit");
                    response.EnsureSuccessStatusCode();
                    if(response.RequestMessage.RequestUri.Scheme!="https"||response.Content.Headers.ContentLength>limit)throw new InvalidDataException();
                    using(var input=await response.Content.ReadAsStreamAsync())
                    using(timer.Token.Register(input.Dispose)){
                        var buffer=new byte[65536];long count=0;int n;
                        while((n=await input.ReadAsync(buffer,0,buffer.Length,timer.Token))>0){
                            if((count+=n)>limit)throw new InvalidDataException();
                            await target.WriteAsync(buffer,0,n,timer.Token);
                        }
                        return count;
                    }
                }
            }
        }
        static async Task<byte[]> Read(string url,int max){
            using(var output=new MemoryStream()){await Fetch(url,output,max,16);return output.ToArray();}
        }
        string Url(string file){return "https://github.com/"+Repo+"/releases/download/"+Tag+"/"+file;}
        internal async Task<bool> Check(bool manual){
            Tag=null;hash=null;
#if !NET8_0
            System.Net.ServicePointManager.SecurityProtocol|=System.Net.SecurityProtocolType.Tls12;
#endif
            var data=await Read("https://api.github.com/repos/"+Repo+"/releases?per_page=100",4194304);
            Release r;
            using(var stream=new MemoryStream(data)){
                var json=new DataContractJsonSerializer(typeof(Release[]));
                r=Choose((Release[])json.ReadObject(stream),Preview);
            }
            if(r==null||(!manual&&Skip==r.tag_name))return false;
            Tag=r.tag_name;Notes=r.body??"";
#if NET8_0
            if(!OperatingSystem.IsLinux()||System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture!=System.Runtime.InteropServices.Architecture.X64)throw new NotSupportedException();
            Name=Package(Tag,false,AppContext.BaseDirectory.TrimEnd('/')=="/opt/changan735");
#else
            Name=Package(Tag,true,false);
#endif
            var asset=(r.assets??new Asset[0]).FirstOrDefault(a=>a.name==Name);
            if(asset==null)throw new NotSupportedException();
            Size=asset.size;
            hash=Verify(await Read(Url("updates.txt"),8192),await Read(Url("updates.sig"),512),Tag,Name,Size);
            return true;
        }
        internal static void Validate(Stream file,string expected){
            using(var sha=SHA256.Create()){
                if(BitConverter.ToString(sha.ComputeHash(file)).Replace("-","").ToLowerInvariant()!=expected)
                    throw new InvalidDataException();
            }
        }
        internal string Folder {get;private set;}
        internal string Prepare(){
            Folder=Path.Combine(Path.GetDirectoryName(prefs),"versions",Tag+"-"+Guid.NewGuid().ToString("N").Substring(0,10));
            return Path.Combine(Folder,"portable",Name.EndsWith(".zip")?"":"Changan735-linux-x64");
        }
        internal async Task<string> Download(){
            if(hash==null)throw new InvalidDataException();
            string dir=Folder;
            Directory.CreateDirectory(dir);
            string dest=Path.Combine(dir,Name);
            try{
                using(var f=new FileStream(dest+".part",FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None)){
                    if(await Fetch(Url(Name),f,Size,300)!=Size)throw new InvalidDataException();
                    f.Position=0;Validate(f,hash);
                }
                File.Move(dest+".part",dest);
                return dest;
            }finally{File.Delete(dest+".part");}
        }
        internal static void Ready(){
            if(Environment.GetEnvironmentVariable("CHANGAN_UPDATE_READY")!=Current)return;
            Environment.SetEnvironmentVariable("CHANGAN_UPDATE_READY",null);
            try{File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,".ready"),Current);}catch(IOException){}catch(UnauthorizedAccessException){}
        }
        internal async Task<bool> Start(string file){
            string root=Path.GetDirectoryName(file);
            string dest=Path.Combine(root,"portable");
            using(var f=File.OpenRead(file))Validate(f,hash);
#if NET8_0
            if(Name.EndsWith(".deb")){
                var open=new ProcessStartInfo("xdg-open"){UseShellExecute=false};
                open.ArgumentList.Add(file);
                using(var p=Process.Start(open)){await p.WaitForExitAsync();if(p.ExitCode!=0)throw new IOException();}
                return false;
            }
            Directory.CreateDirectory(dest);
            using(var gzip=new System.IO.Compression.GZipStream(File.OpenRead(file),System.IO.Compression.CompressionMode.Decompress))
                System.Formats.Tar.TarFile.ExtractToDirectory(gzip,dest,false);
            dest=Path.Combine(dest,"Changan735-linux-x64");
            string exe=Path.Combine(dest,"Changan735");
#else
            System.IO.Compression.ZipFile.ExtractToDirectory(file,dest);
            foreach(string item in new[]{"app_settings.json","app_labels.txt"}){
                string src=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,item);
                if(File.Exists(src))File.Copy(src,Path.Combine(dest,item));
            }
            string exe=Path.Combine(dest,"Changan App Installer.exe");
#endif
            var info=new ProcessStartInfo(exe){WorkingDirectory=dest,UseShellExecute=false};
            info.EnvironmentVariables["CHANGAN_UPDATE_READY"]=Tag;
            Process child;
            try{child=Process.Start(info);}catch(System.ComponentModel.Win32Exception){throw new InvalidOperationException("UpdateRollback");}
            using(var next=child){
                for(int i=0;i<120&&!next.HasExited;i++){
                    await Task.Delay(250);
                    var marker=Path.Combine(dest,".ready");
                    if(File.Exists(marker)&&!next.HasExited){
                        try{if(File.ReadAllText(marker)==Tag){try{File.Delete(file);}catch(Exception){}return true;}}catch(IOException){}
                    }
                }
                if(!next.HasExited)next.Kill();
                throw new InvalidOperationException("UpdateRollback");
            }
        }
        internal static string Error(Exception e){
            if(e.Message=="UpdateLimit"||e.Message=="UpdateRollback")return e.Message;
            if(e is NotSupportedException)return "UpdatePlatform";
            if(e is InvalidDataException||e is CryptographicException)return "UpdateInvalid";
            if(e is IOException||e is UnauthorizedAccessException||e is System.ComponentModel.Win32Exception)return "UpdateDisk";
            return "UpdateNetwork";
        }
    }
}
