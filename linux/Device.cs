using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Text.Json;

namespace ChanganApp
{
    public sealed class Options
    {
        public string Lang {get;set;}
        public string Accent {get;set;}
        public string Vehicle {get;set;}
        public string Password {get;set;}
        public bool Light {get;set;}
        public bool Intro {get;set;}
        public int Mode {get;set;}
        public Options(){ Lang="az"; Accent="Mint"; Password="adb36987"; Vehicle=""; Intro=true; }
        static string FileName {
            get {
                string dir=Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
                if(string.IsNullOrEmpty(dir)||!Path.IsPathRooted(dir))
                    dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".config");
                return Path.Combine(dir,"changan735","settings.json");
            }
        }
        public static Options Load(){
            try {return JsonSerializer.Deserialize<Options>(File.ReadAllText(FileName))??new Options();}
            catch {return new Options();}
        }
        public void Save(){
            Directory.CreateDirectory(Path.GetDirectoryName(FileName));
            string temp=FileName+"."+Guid.NewGuid().ToString("N");
            using(var f=File.Open(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                if(!OperatingSystem.IsWindows()) File.SetUnixFileMode(temp,UnixFileMode.UserRead|UnixFileMode.UserWrite);
                JsonSerializer.Serialize(f,this);
            }
            File.Move(temp,FileName,true);
        }
    }

    public sealed class Device
    {
        public static string Cert {get{return Path.Combine(AppContext.BaseDirectory,"cert.jks");}}
        public string Serial, Password;
        public Action<string> Log;
        public Func<string,string> T;
        public string Adb="adb";
        public static void Sign(string src,string dest){
            if(File.Exists(dest))throw new IOException(dest);
            string tmp=dest+"."+Guid.NewGuid().ToString("N");
            try {
                InAppApkSigner.SignWithJks(src,tmp,Cert,"123456789");
                File.Move(tmp,dest);
            } finally {File.Delete(tmp);}
        }
        // A password prompt may arrive on either stream, without a newline.
        static async Task<string> WatchPrompt(StreamReader reader, TaskCompletionSource<bool> prompt){
            if(prompt==null)return await reader.ReadToEndAsync();
            var buffer=new char[512];
            var text=new StringBuilder();
            int count;
            while((count=await reader.ReadAsync(buffer,0,buffer.Length))>0){
                text.Append(buffer,0,count);
                int start=Math.Max(0,text.Length-count-40);
                if(text.ToString(start,text.Length-start).Contains("verify password",StringComparison.OrdinalIgnoreCase))
                    prompt.TrySetResult(true);
            }
            return text.ToString();
        }
        static async Task AnswerPrompt(Process p,TaskCompletionSource<bool> prompt,Task exit,string password){
            if(await Task.WhenAny(prompt.Task,exit)==prompt.Task && !p.HasExited)
                await Feed(p,null,password);
        }
        public async Task<string> Probe(){
            const string cmd="echo; echo probe; getprop ro.product.model; getprop ro.build.version.release; getprop ro.product.name; getprop ro.product.device; getprop ro.product.marketname";
            var response=await Run(new[]{"shell",cmd},true,false,15,null,null,true);
            if(!response.Replace("\r","").Split('\n').Any(line=>line.Trim()=="probe"))
                throw new IOException(T("ErrPassword"));
            return response;
        }
        public async Task<DeviceProfile> ReadProfile(int seconds=5){
            try{
                var raw=await Run(new[]{"shell",DeviceProfile.Query},true,false,seconds,null,null,true);
                if(raw.Contains(DeviceProfile.Marker))return DeviceProfile.Parse(raw);
            }
            catch(TimeoutException){}
            catch(IOException){}
            Log(T("ProfileUnavailable"));
            return DeviceProfile.Parse("");
        }
        public async Task<string> Run(string[] args,bool target=true,bool auth=false,int seconds=15,
            Stream input=null,Stream output=null,bool watchPassword=false)
        {
            System.Threading.Interlocked.Increment(ref Updates.Active);
            try{
            var psi=new ProcessStartInfo(Adb){UseShellExecute=false,RedirectStandardOutput=true,
                RedirectStandardError=true,RedirectStandardInput=true,CreateNoWindow=true};
            if(target){
                if(string.IsNullOrWhiteSpace(Serial))throw new InvalidOperationException(T("DeviceRequiredMsg"));
                psi.ArgumentList.Add("-s");psi.ArgumentList.Add(Serial);
            }
            foreach(var a in args)psi.ArgumentList.Add(a);
            using(var p=new Process{StartInfo=psi})
            using(var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(seconds))){
                try{p.Start();}catch(System.ComponentModel.Win32Exception){throw new IOException(T("MissingToolTitle")+" · adb");}
                using(deadline.Token.Register(delegate{try{p.Kill(true);}catch{}})){
                    var prompt=watchPassword?new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously):null;
                    var exit=p.WaitForExitAsync();
                    var errors=WatchPrompt(p.StandardError,prompt);
                    var text=output==null?WatchPrompt(p.StandardOutput,prompt):null;
                    var drain=output==null?(Task)text:p.StandardOutput.BaseStream.CopyToAsync(output);
                    var feed=watchPassword?AnswerPrompt(p,prompt,exit,Password):Feed(p,input,auth?Password:null);
                    var all=Task.WhenAll(errors,drain,feed,exit);
                    try{await all.WaitAsync(deadline.Token);}
                    catch(Exception){if(deadline.IsCancellationRequested)throw new TimeoutException(T("Timeout"));throw;}
                    string message=((text==null?"":text.Result)+"\n"+errors.Result).Trim();
                    if(!string.IsNullOrEmpty(Password))message=message.Replace(Password,"***");
                    if(p.ExitCode!=0 && watchPassword && prompt.Task.IsCompleted)throw new IOException(T("ErrPassword"));
                    if(p.ExitCode!=0)throw new IOException(message.Length==0?T("EmptyResponse"):message);
                    return message;
                }
            }
            }finally{System.Threading.Interlocked.Decrement(ref Updates.Active);}
        }
        static async Task Feed(Process p,Stream data,string password){
            using(var stdin=p.StandardInput.BaseStream){
                if(data!=null)await data.CopyToAsync(stdin);
                else if(password!=null){
                    byte[] bytes=Encoding.UTF8.GetBytes(password+"\n");
                    try{await stdin.WriteAsync(bytes,0,bytes.Length);}catch(IOException){}
                }
            }
        }
        public Task<string> Shell(string command){return Run(new[]{"shell",command},true,true);}
        public async Task Install(string path,bool stream,bool grant,bool replace){
            bool needsCleanup=false;
            string flags=(replace?" -r":"")+(grant?" -g":"");
            string cmd="pm install"+flags;
            int limit=(int)Math.Min(3600,180+new FileInfo(path).Length/524288);
            string answer;
            if(stream){
                using(var f=File.OpenRead(path)){
                    var args=new List<string>{"exec-out","pm","install"};
                    if(replace)args.Add("-r");
                    if(grant)args.Add("-g");
                    args.Add("-S");args.Add(f.Length.ToString(System.Globalization.CultureInfo.InvariantCulture));
                    Log(cmd+" -S "+f.Length);
                    answer=await Run(args.ToArray(),true,false,limit,f);
                }
            } else {
                string remote="/data/local/tmp/changan_pkg_"+Guid.NewGuid().ToString("N")+".apk";
                var push=new[]{"push",path,remote};
                try{
                    bool retry=false;
                    try{await Run(push,true,false,limit);}
                    catch(IOException ex){
                        if(ex.Message.IndexOf("write failed",StringComparison.OrdinalIgnoreCase)<0)throw;
                        Log(ex.Message);retry=true;
                    }
                    if(retry){
                        Log(T("Retry"));await Task.Delay(1500);
                        await Run(new[]{"wait-for-device"});await Run(push,true,false,limit);
                    }
                    Log(cmd);
                    answer=await Run(new[]{"shell","setprop vecentek.model 1; "+cmd+" '"+remote+"'; rm -f '"+remote+"'"},true,true,180);
                }catch(Exception ex){
                    answer=ex.Message;
                    needsCleanup=true;
                }
                if(needsCleanup){
                    try{await Shell("rm -f '"+remote+"'");}catch{}
                    throw new IOException(answer);
                }
            }
            if(!answer.Split('\n').Any(x=>x.Trim()=="Success"))
                throw new IOException(answer.Length==0?T("EmptyResponse"):answer);
        }
    }
}
