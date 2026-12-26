using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Reflection;
using ChanganApp;
class UpdateTests {
    static void Assert(bool value){if(!value)throw new Exception("Update assertion");}
    static void Reject(Action a){
        try{a();}catch(InvalidDataException){return;}catch(CryptographicException){return;}
        throw new Exception("Accepted invalid package");
    }
    static void Main(string[] args){
        if(Environment.GetEnvironmentVariable("CHANGAN_UPDATE_READY")==Updates.Current){
            Updates.Ready();
            System.Threading.Thread.Sleep(1400);
            return;
        }
        string dir=Path.GetFullPath(args[0]);
        var rows=File.ReadAllBytes(Path.Combine(dir,"updates.txt"));
        var sig=File.ReadAllBytes(Path.Combine(dir,"updates.sig"));
        string tag=Updates.Current;
        Assert(Updates.Rank("v2.1.0-beta.10")>Updates.Rank(tag));
        Assert(Updates.Rank("v2.1.0")>Updates.Rank("v2.1.0-rc.9"));
        Assert(Updates.Rank("v2.1.0-beta.01")==null&&Updates.Rank("v2.1.0/evil")==null);
        var sample=Encoding.UTF8.GetBytes("[{\"tag_name\":\"v2.2.0-beta.10\",\"prerelease\":true},{\"tag_name\":\"v2.1.0\",\"body\":\"hello\",\"assets\":[{\"name\":\"file\",\"size\":1}]},{\"tag_name\":\"v3.0.0\",\"draft\":true}]");
        var feed=(Updates.Release[])new DataContractJsonSerializer(typeof(Updates.Release[])).ReadObject(new MemoryStream(sample));
        Assert(Updates.Choose(feed,false).assets[0].name=="file");
        Assert(Updates.Choose(feed,true).tag_name=="v2.2.0-beta.10");
        Assert(Updates.Choose(new[]{new Updates.Release{tag_name=tag}},true)==null);
        foreach(var name in new[]{Updates.Package(tag,true,false),Updates.Package(tag,false,true),Updates.Package(tag,false,false)}){
            using(var f=File.OpenRead(Path.Combine(dir,name))){
                var hash=Updates.Verify(rows,sig,tag,name,f.Length);
                Updates.Validate(f,hash);
                Reject(()=>Updates.Verify(rows,sig,"v2.2.0",name,f.Length));
                Reject(()=>Updates.Verify(rows,sig,tag,"arm64",f.Length));
                Reject(()=>Updates.Verify(rows,sig,tag,name,f.Length+1));
                Reject(()=>Updates.Validate(new MemoryStream(new byte[]{1}),hash));
                rows[0]^=1;Reject(()=>Updates.Verify(rows,sig,tag,name,f.Length));rows[0]^=1;
            }
        }
        Assert(Updates.Error(new UnauthorizedAccessException())=="UpdateDisk");
        Assert(Updates.Error(new IOException())=="UpdateDisk");
        Assert(Updates.Error(new System.Net.Http.HttpRequestException())=="UpdateNetwork");
        Assert(Updates.Error(new InvalidOperationException("UpdateLimit"))=="UpdateLimit");
        string temp=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"))).FullName;
        string archive=Path.Combine(temp,"invalid.zip");
        File.WriteAllBytes(archive,new byte[]{80,75,5,6,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0});
        var u=new Updates{Name="invalid.zip",Tag=tag};
        using(var sha=SHA256.Create())typeof(Updates).GetField("hash",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(u,BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(archive))).Replace("-","").ToLowerInvariant());
        try{u.Start(archive).GetAwaiter().GetResult();throw new Exception("Rollback missing");}
        catch(InvalidOperationException e){Assert(e.Message=="UpdateRollback");}
        string stage=Directory.CreateDirectory(Path.Combine(temp,"handoff")).FullName;
        string fixture=Directory.CreateDirectory(Path.Combine(temp,"fixture")).FullName;
        File.Copy(Assembly.GetExecutingAssembly().Location,Path.Combine(fixture,"Changan App Installer.exe"));
        var package=Path.Combine(stage,"copy.zip");
        ZipFile.CreateFromDirectory(fixture,package);
        using(var sha=SHA256.Create())typeof(Updates).GetField("hash",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(u,BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(package))).Replace("-","").ToLowerInvariant());
        Assert(u.Start(package).GetAwaiter().GetResult());
        Assert(File.ReadAllText(Path.Combine(stage,"portable",".ready"))==tag);
        if(args.Length>1){u.Preview=true;u.Check(true).GetAwaiter().GetResult();}
    }
}
