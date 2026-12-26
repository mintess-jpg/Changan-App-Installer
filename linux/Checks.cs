#if DEBUG
using System;
using System.IO;
using System.Threading.Tasks;
using ChanganApp;
class Checks{
    public static async Task<int> Run(string[] args){
        Environment.CurrentDirectory=Directory.CreateTempSubdirectory("changan735-").FullName;
        var d=new Device{Adb=args[1],Serial="TEST",Password="sample",Log=Console.WriteLine,T=x=>x};
        File.WriteAllText("vehicle.test","Qiyuan A05");
        var profile=DeviceProfile.Parse(await d.Run(new[]{"shell",DeviceProfile.Query}));
        if(profile.Api!=28 || profile.FreeKiB!=4194304 || profile.Dpi!=240)return 3;
        if(!(await d.Probe()).Contains("Qiyuan A05"))return 5;
        File.WriteAllText("prompt.test","ask");
        if(!(await d.Probe()).Contains("Qiyuan A05") || (await d.ReadProfile()).Api!=28)return 6;
        d.Password="wrong";
        try{await d.Probe();return 7;}catch(IOException ex){if(ex.Message!="ErrPassword")throw;}
        d.Password="sample";
        File.WriteAllText("prompt.test","slow");
        if((await d.ReadProfile(1)).Api!=null || d.Serial!="TEST")return 8;
        File.Delete("prompt.test");
        File.WriteAllText("retry.test","0");
        var data=new byte[65547];for(int i=0;i<data.Length;i++)data[i]=(byte)i;
        File.WriteAllBytes("binary test.apk",data);
        await d.Install("binary test.apk",true,false,true);
        await d.Install("binary test.apk",false,false,true);
        bool expired=false;
        try{await d.Run(new[]{"slow"},false,false,1);}catch(TimeoutException){expired=true;}
        if(!expired || File.ReadAllText("retry.test")!="1")return 1;
        Console.WriteLine("Transport PASS");
        Device.Sign(args[2],"signed.apk");
        Console.WriteLine("Signed: "+Path.GetFullPath("signed.apk"));
        if(ApkLabel.TryRead("signed.apk")!="Settings")return 2;
        var info=ApkLabel.Inspect("signed.apk");
        if(info.Certificates.Count!=1 || !info.Schemes.Contains("v2") || info.Package!="ru.hackchan.settings") return 4;
        var fit=await Compatibility.Check(info,profile,T=>T,cmd=>d.Shell(cmd),null);
        if(fit.Blocked || fit.Warning || fit.Unknown)return 9;
        Console.WriteLine("APK label PASS");
        return 0;
    }
}
#endif
