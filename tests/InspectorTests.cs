using System;
using System.IO;
using ChanganApp;
class InspectorTests {
 static int Main(string[] args){
  foreach(string path in Directory.GetFiles(args[0],"*.apk")){
   var a=ApkLabel.Inspect(path);
   if(string.IsNullOrEmpty(a.Package)||a.Code==null||a.Bytes<=0)throw new Exception(path);
   Console.WriteLine("{0} {1} {2} {3} {4} {5}",a.Package,a.Version,a.Minimum,a.Abis.Count,a.Permissions.Count,string.Join(",",a.Schemes));
   foreach(string l in new[]{"az","ru","en"})if(!a.Report(k=>Localization.T(l,k)).Contains(a.Package))return 2;
  }
  try{ApkLabel.Inspect("InspectorTests.cs");return 1;}catch(InvalidDataException){}
  return 0;
 }
}