using System;
using System.IO;
class Mock {
 static int Main(string[] args) {
 string a=string.Join(" ",args);
 if(a=="devices"){Console.WriteLine("List of devices attached\nTEST\tdevice");return 0;}
 if(a.StartsWith("-s TEST ") && File.Exists("prompt.test") && a.Contains("shell ")){
    if(File.ReadAllText("prompt.test")=="slow" && a.Contains("__735_INFO__")){System.Threading.Thread.Sleep(6000);return 1;}
    Console.Error.Write("Please input verify ");Console.Error.Flush();System.Threading.Thread.Sleep(80);
    Console.Error.Write("password:");Console.Error.Flush();
    if(Console.ReadLine()!="sample")return 8;
 }
 if(a.Contains("__735_INFO__") && a.StartsWith("-s TEST ")) {Console.WriteLine("probe\n"+File.ReadAllText("vehicle.test")+"\n9\n__735_INFO__\nAPI=28\nABI=arm64-v8a,armeabi-v7a\nMemTotal: 2097152 kB\nPhysical size: 1920x720\nPhysical density: 240\n/dev/block/dm-2 8388608 4194304 4194304 50% /data\n__735_END__");return 0;}
 if(a.Contains("echo probe")){Console.WriteLine("probe\n"+File.ReadAllText("vehicle.test")+"\n11");return 0;}
 if(a=="slow"){System.Threading.Thread.Sleep(7000);return 1;}
 if(!a.StartsWith("-s TEST "))return 2;
 if(a.Contains("pm list packages -f --show-versioncode")){Console.WriteLine("__735_LIST_OK__");return 0;}
 if(a.Contains("exec-out")){
 if(File.Exists("sample.test")){
 if(Environment.GetEnvironmentVariable("CHANGAN_TEST_SIGNED")=="yes"){
  using(var input=new MemoryStream()){
   Console.OpenStandardInput().CopyTo(input);
   if(input.Length<100 || input.GetBuffer()[0]!=80 || input.GetBuffer()[1]!=75 || !a.Contains("install -r -S "+input.Length))return 9;
  }
  Console.WriteLine("Success");return 0;
 }
 var expected=File.ReadAllBytes("sample.test");
 if(!a.Contains("install -r -S "+expected.Length))return 3;
 using(var input=Console.OpenStandardInput()){
  for(int i=0;i<expected.Length;i++)if(input.ReadByte()!=expected[i])return 4;
  if(input.ReadByte()!=-1)return 5;
 }
 Console.WriteLine("Success");return 0;
 }
 if(!a.Contains("install -r -S 65547"))return 3;
 using(var m=new MemoryStream()){Console.OpenStandardInput().CopyTo(m);if(m.Length!=65547)return 4;
 for(int i=0;i<m.Length;i++)if(m.GetBuffer()[i]!=(byte)i)return 5;}
 }else if(a.Contains("push ")){
 if(!File.Exists("retry.test")||File.ReadAllText("retry.test")=="0"){File.WriteAllText("retry.test","1");Console.Error.Write("write failed");return 1;}
 }else if(!a.Contains("wait-for-device")&&!a.Contains("setprop vecentek.model 1; pm install -r "))return 6;
 Console.WriteLine("Success"); return 0;
 }
}

