using System;
using System.IO;
using System.Threading.Tasks;
using ChanganApp;
class CompatibilityTests {
 static string T(string k){return k;}
 static void Assert(bool b,string name){if(!b)throw new Exception(name);}
 static void Main(){
  var profile=DeviceProfile.Parse("__735_INFO__\nAPI=28\nABI=arm64-v8a,armeabi-v7a\n/dev/dm 1000 400 600 40% /data\n");
  var a=new ApkInfo{Minimum="24",Package="com.test",Code="11",Bytes=1024};
  a.Abis.Add("armeabi-v7a");
  Assert(Compatibility.Evaluate(a,profile,T,true).Report(T)=="FitYes","compatible");
  Assert(Compatibility.Evaluate(a,null,T).Unknown,"offline");
  a.Minimum="29";Assert(Compatibility.Evaluate(a,profile,T).Blocked,"sdk");
  a.Minimum="28";a.Abis.Clear();a.Abis.Add("x86");
  Assert(Compatibility.Evaluate(a,profile,T).Blocked,"abi");
  var partial=DeviceProfile.Parse("__735_INFO__\nAPI=28\nPRIMARY=arm64-v8a\n");
  Assert(!Compatibility.Evaluate(a,partial,T).Blocked,"partial");
  a.Abis.Clear();a.NeedsSplits=true;
  Assert(Compatibility.Evaluate(a,null,T).Blocked,"split");
  a.NeedsSplits=false;a.Bytes=1000000;
  Assert(Compatibility.Evaluate(a,profile,T).Warning,"space");
  a.Bytes=4000;
  Assert(Compatibility.Evaluate(a,profile,T,true,12).Warning,"downgrade");
  var old=new ApkInfo{Package=a.Package};
  a.Certificates.Add("aaa");old.Certificates.Add("bbb");
  Assert(Compatibility.Evaluate(a,profile,T,true,10,old).Warning,"certificate");
  old.Certificates.Clear();old.Certificates.Add("aaa");
  Assert(!Compatibility.Evaluate(a,profile,T,true,10,old).Warning,"same");
  var result=Compatibility.Check(a,profile,T,s=>Task.FromResult("package:/data/app/a/base.apk=com.test versionCode:12\n__735_LIST_OK__"),null).Result;
  Assert(result.Warning,"version parser");
  a.Package="bad; echo test";
  Assert(Compatibility.Check(a,profile,T,s=>{throw new Exception("unexpected shell");},null).Result.Unknown,"name");
 }
}