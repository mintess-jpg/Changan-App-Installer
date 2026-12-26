using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace ChanganApp
{
    public sealed class Desktop : Application
    {
        [STAThread] public static int Main(string[] args)
        {
#if DEBUG
            if(args.Length>0 && args[0]=="--test")return Checks.Run(args).GetAwaiter().GetResult();
#endif
            return AppBuilder.Configure<Desktop>().UsePlatformDetect().StartWithClassicDesktopLifetime(args);
        }
        public override void Initialize(){Styles.Add(new FluentTheme());}
        public override void OnFrameworkInitializationCompleted()
        {
            var life=(IClassicDesktopStyleApplicationLifetime)ApplicationLifetime;
            var window=new MainView();
            life.MainWindow=window;
            if(life.Args.Contains("--smoke"))window.Opened+=async(s,e)=>{
                try{await window.Smoke();life.Shutdown(0);}
                catch(Exception ex){Console.Error.WriteLine(ex);life.Shutdown(1);}
            };
            base.OnFrameworkInitializationCompleted();
        }
    }

    public sealed partial class MainView : Window
    {
        readonly Options config=Options.Load();
        readonly Device dev=new Device();
        readonly List<string> queue=new List<string>();
        List<InstalledApp> packages=new List<InstalledApp>();
        readonly Dictionary<string,Bitmap> images=new Dictionary<string,Bitmap>();
        readonly string[] colors={"Mint","Ember","Rose","Gold"};
        readonly string[] methods={"SignModeAsk","SignedStd","Std","SignedAlt","Alt"};
        readonly string[] tabs={"TabInstall","TabSigner","TabApps","TabTools","TabSettings"};
        string serial,model,version,signFile="",journal="",query="";
        int tab,mode,sort;
        bool grant=true,replace=true,system,busy;
        string[] devices=new string[0];
        Grid layout;
        TextBox console;
        ListBox appList;
        IBrush accent,bg,paper,ink,muted,rule,onAccent;
        string T(string k){return Localization.T(config.Lang,k);}
        string F(string k,params object[] data){return string.Format(T(k),data);}
        static IBrush ColorOf(string x){return Brush.Parse(x);}
        string lastArt;
        Bitmap Picture(string name){
            if(!images.ContainsKey(name)){
                var image=new Bitmap(Path.Combine(AppContext.BaseDirectory,name));
                if(images.Count>=5){
                    string stale=images.Keys.First(k=>k.StartsWith("assets/trace") && k!=lastArt);
                    var old=images[stale];images.Remove(stale);
                    Avalonia.Threading.Dispatcher.UIThread.Post(()=>old.Dispose(),Avalonia.Threading.DispatcherPriority.Background);
                }
                images[name]=image;
            }
            if(name.StartsWith("assets/trace"))lastArt=name;
            return images[name];
        }
        public MainView(){
            Title="Changan App Installer   /   735";
            journal=T("InstallReadyLog")+"\n";
            Width=990;Height=740;MinWidth=840;MinHeight=620;
            WindowStartupLocation=WindowStartupLocation.CenterScreen;
            Icon=new WindowIcon(Path.Combine(AppContext.BaseDirectory,"logo.png"));
            FontFamily=new FontFamily("avares://Changan735/fonts#Geist, DejaVu Sans");
            mode=Math.Clamp(config.Mode,0,4);dev.T=T;dev.Log=Log;dev.Password=config.Password;
            Draw();
            KeyDown+=(s,e)=>{
                if(Content!=layout)return;
                int k=(int)e.Key-(int)Key.D1;
                if(!busy && e.KeyModifiers==KeyModifiers.Control && k>=0 && k<5){tab=k;Draw();e.Handled=true;}
            };
            Opened+=async(s,e)=>{
                if(Environment.GetCommandLineArgs().Contains("--smoke"))return;
                if(config.Intro)await Intro();
                await Execute(Refresh);
                await StartupUpdates();
            };
            Closing+=(s,e)=>{if(busy||starting)e.Cancel=true;};
            Closed+=(s,e)=>{foreach(var image in images.Values)image.Dispose();};
        }
        TextBlock Label(string text,double size=13,IBrush color=null,bool bold=false){
            return new TextBlock{Text=text,FontSize=size,Foreground=color??ink,FontWeight=bold?FontWeight.SemiBold:FontWeight.Normal,
                TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center};
        }
        StackPanel Stack(params Control[] content){
            var stack=new StackPanel{Spacing=10};
            foreach(var item in content)stack.Children.Add(item);
            return stack;
        }
        WrapPanel Row(params Control[] children){
            var row=new WrapPanel();
            foreach(var item in children){item.Margin=new Thickness(0,0,7,6);row.Children.Add(item);}
            return row;
        }
        Border Card(Control c){
            return new Border{Background=paper,BorderThickness=new Thickness(1),BorderBrush=rule,CornerRadius=new CornerRadius(4),Padding=new Thickness(15),Child=c};
        }
        Button Btn(string title,Func<Task> fn,bool primary=false){
            var b=new Button{Content=title,Background=primary?accent:bg,Foreground=primary?onAccent:ink,
                FontWeight=FontWeight.SemiBold,FontSize=13,MinHeight=35,Padding=new Thickness(13,6),CornerRadius=new CornerRadius(3),
                BorderBrush=primary?accent:rule,BorderThickness=new Thickness(1),HorizontalContentAlignment=HorizontalAlignment.Center};
            b.Click+=async(s,e)=>await Execute(fn);
            return b;
        }
        Button Click(string title,Action action,bool primary=false){
            return Btn(title,()=>{action();return Task.CompletedTask;},primary);
        }
        ComboBox Select(string[] options,int selected,Action<int> set){
            var c=new ComboBox{ItemsSource=options,SelectedIndex=selected,HorizontalAlignment=HorizontalAlignment.Stretch,MinHeight=34};
            c.SelectionChanged+=(s,e)=>{if(c.SelectedIndex>=0)set(c.SelectedIndex);};
            return c;
        }
        CheckBox Tick(string label,bool value,Action<bool> set){
            var c=new CheckBox{Content=label,IsChecked=value,FontSize=13};
            c.Click+=(s,e)=>set(c.IsChecked==true);
            return c;
        }
        static void Put(Grid grid,Control item,int row,int col=0,int span=1){
            Grid.SetRow(item,row);Grid.SetColumn(item,col);Grid.SetColumnSpan(item,span);grid.Children.Add(item);
        }
        async Task Execute(Func<Task> fn){
            if(busy)return;
            busy=true;layout.IsEnabled=false;
            try{await fn();}
            catch(Exception ex){Log(T("TagError")+" · "+ex.Message);}
            finally{busy=false;layout.IsEnabled=true;}
        }
        void Log(string line){
            if(!string.IsNullOrEmpty(config.Password))line=line.Replace(config.Password,"***");
            journal+=DateTime.Now.ToString("HH:mm:ss")+"   "+line+"\n";
            if(journal.Length>120000)journal=journal.Substring(journal.Length-120000);
            console.Text=journal;console.CaretIndex=journal.Length;
        }
        void Draw(){
            bool light=config.Light;
            RequestedThemeVariant=light?ThemeVariant.Light:ThemeVariant.Dark;
            int ci=Math.Max(0,Array.IndexOf(colors,config.Accent));
            accent=ColorOf((light?new[]{"#00674F","#A6400E","#A2244B","#815700"}:new[]{"#67E7BA","#F08A3C","#FF96AB","#F4C559"})[ci]);
            bg=ColorOf(light?"#F4F0E8":"#0D0C0A");paper=ColorOf(light?"#FFFDF8":"#16140F");
            ink=ColorOf(light?"#17140F":"#F5F0E4");muted=ColorOf(light?"#574F40":"#C5BCAC");
            rule=ColorOf(light?"#D8CFBE":"#40392F");onAccent=ColorOf(light?"#FFFFFF":"#15110C");
            Background=bg;Foreground=ink;
            layout=new Grid{RowDefinitions=new RowDefinitions("Auto,Auto,*,145"),ColumnDefinitions=new ColumnDefinitions("300,*"),Margin=new Thickness(18),IsEnabled=!busy};
            var brand=new StackPanel{Orientation=Orientation.Horizontal,Spacing=14,Margin=new Thickness(0,0,0,15)};
            brand.Children.Add(new Border{Width=32,Height=32,Background=accent,OpacityMask=new ImageBrush(Picture("logo.png"))});
            brand.Children.Add(Label(T("AppTitle"),19,ink,true));brand.Children.Add(Label("735",24,accent,true));brand.Children.Add(Label("LINUX   /   2.1.0 β4",11,muted));
            Put(layout,brand,0,0,2);
            var menu=new WrapPanel{Margin=new Thickness(0,0,0,8)};
            for(int i=0;i<tabs.Length;i++){
                int j=i;var b=Click(T(tabs[i]),()=>{tab=j;Draw();},tab==i);b.Margin=new Thickness(0,0,6,4);menu.Children.Add(b);
            }
            Put(layout,menu,1,0,2);
            if(tab!=4){
                var left=Card(new ScrollViewer{Content=Connection()});left.Margin=new Thickness(0,0,12,0);Put(layout,left,2);
            }
            Control body=tab==0?InstallView():tab==1?Signer():tab==2?Apps():tab==3?Tools():Settings();
            Put(layout,Card(tab==2?body:new ScrollViewer{Content=body}),2,tab==4?0:1,tab==4?2:1);
            console=new TextBox{IsReadOnly=true,Text=journal,AcceptsReturn=true,Background=bg,Foreground=ink,
                FontFamily=new FontFamily("avares://Changan735/fonts#Geist Mono, monospace"),FontSize=12,TextWrapping=TextWrapping.Wrap,
                BorderThickness=new Thickness(0)};
            var bottom=new Grid{RowDefinitions=new RowDefinitions("Auto,*"),ColumnDefinitions=new ColumnDefinitions("*,Auto")};
            Put(bottom,Label(T("TerminalHeader"),12,accent,true),0);
            Put(bottom,Btn(T("CopyLogs"),async()=>await Clipboard.SetTextAsync(journal)),0,1);
            Put(bottom,console,1,0,2);var card=Card(bottom);card.Padding=new Thickness(12,5);card.Margin=new Thickness(0,10,0,0);
            Put(layout,card,3,0,2);Content=layout;
            console.CaretIndex=journal.Length;
        }
        Control Connection(){
            int i=DetectModel(model);
            if(i<0)i=Array.IndexOf(Models,config.Vehicle);
            int art=i<0?2:i;
            var car=new Border{Background=accent,Height=144,OpacityMask=new ImageBrush(Picture("assets/trace"+art+".png")){Stretch=Stretch.Uniform}};
            var choose=Select(devices,Array.IndexOf(devices,serial),n=>{
                if(devices[n]==serial)return;
                serial=devices[n];Disconnect();Draw();
            });
            return Stack(Label(T("Device"),12,accent,true),car,Label((i<0?T("PreviewCar")+" · ":"")+Models[art],15,ink,true),
                Label(dev.Serial==null?T("ConnectHint"):T("ConnectedPrefix")+dev.Serial+"\n"+model+" · Android "+version,12,muted),choose,
                Row(Btn(T("RefreshDevices"),Refresh),Btn(T("Connect"),Connect,true)));
        }
        DeviceProfile profile;
        int catalogVersion;
        readonly Dictionary<string,string> labels=new Dictionary<string,string>();
        void Disconnect(){profile=null;catalogVersion++;dev.Serial=null;model=null;version=null;packages.Clear();}
        async Task Refresh(){
            Disconnect();devices=new string[0];Draw();
            var result=await dev.Run(new[]{"devices"},false);
            devices=result.Split('\n').Select(x=>Regex.Match(x,@"^(\S+)\s+device\s*$")).Where(x=>x.Success).Select(x=>x.Groups[1].Value).ToArray();
            if(!devices.Contains(serial))serial=devices.FirstOrDefault();
            Draw();if(serial!=null)await Connect();else Log(T("NoDevicesDetected")+"\n"+result);
        }
        async Task Connect(){
            Disconnect();
            if(serial==null){Log(T("DeviceRequiredMsg"));return;}
            dev.Serial=serial;
            try{
                var response=await dev.Probe();
                string[] parts=response.Replace("\r","").Split('\n');
                int start=Array.FindIndex(parts,x=>x.Trim()=="probe");
                if(start<0)throw new IOException(T("ErrPassword"));
                model=parts.Skip(start+1).FirstOrDefault(x=>DetectModel(x)>=0)??parts.ElementAtOrDefault(start+1)??"";
                version=parts.ElementAtOrDefault(start+2)??"?";Log(T("ConnectedPrefix")+serial);
                Draw();
                profile=await dev.ReadProfile();
                Log(profile.Describe(T));
            }catch{Disconnect();throw;}finally{Draw();}
        }
        async Task<string[]> Pick(bool many){
            var items=await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions{AllowMultiple=many,
                FileTypeFilter=new[]{new FilePickerFileType("APK"){Patterns=new[]{"*.apk","*.APK"}}}});
            return items.Select(f=>f.TryGetLocalPath()).Where(File.Exists).ToArray();
        }
        Task<Compatibility> CheckPackage(ApkInfo info){
            var reader=new Device{Adb=dev.Adb,Serial=dev.Serial,Password=dev.Password,T=T,Log=Log};
            return Compatibility.Check(info,reader.Serial==null?null:profile,T,
                command=>reader.Run(new[]{"shell",command},true,false,6,null,null,true),
                (remote,local)=>reader.Run(new[]{"pull",remote,local},true,false,15));
        }
        async Task InspectFile(string path){
            var dlg=new Window{Title=T("Inspector"),Width=580,Height=550,MinWidth=350,MinHeight=250,
                Background=bg,Foreground=ink,RequestedThemeVariant=RequestedThemeVariant,
                WindowStartupLocation=WindowStartupLocation.CenterOwner};
            var title=Label(Path.GetFileName(path),17,accent,true);
            title.MaxHeight=48;
            var text=new TextBox{IsReadOnly=true,Text="…",AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,
                Background=bg,Foreground=ink,FontSize=14,Padding=new Thickness(12)};
            ScrollViewer.SetVerticalScrollBarVisibility(text,Avalonia.Controls.Primitives.ScrollBarVisibility.Auto);
            var close=new Button{Content=T("ApkClose"),IsCancel=true,HorizontalAlignment=HorizontalAlignment.Right};
            close.Click+=(s,e)=>dlg.Close();
            var grid=new Grid{RowDefinitions=new RowDefinitions("Auto,*,Auto"),RowSpacing=12};
            Put(grid,title,0);Put(grid,text,1);Put(grid,close,2);
            dlg.Content=Card(grid);
            dlg.Opened+=async(s,e)=>{
                try{
                    var info=await Task.Run(()=>ApkLabel.Inspect(path));
                    title.Text=info.Label;
                    var fit=await CheckPackage(info);
                    text.Text=fit.Report(T)+"\n\n"+info.Report(T);
                }catch(Exception){text.Text=T("ApkInvalid");}
            };
            #if DEBUG
            if(Environment.GetEnvironmentVariable("CHANGAN_INSPECT_SAMPLE")==path){
                var opened=dlg.ShowDialog(this);
                for(int i=0;i<100 && text.Text=="…";i++)await Task.Delay(100);
                dlg.Close();await opened;
                if(!text.Text.Contains("org.localsend.localsend_app")||!text.Text.Contains("SHA-256"))throw new Exception("Inspector dialog");
                return;
            }
#endif
            await dlg.ShowDialog(this);
        }
        Control InstallView(){
            var files=Stack();
            foreach(var path in queue){
                var line=new Grid{ColumnDefinitions=new ColumnDefinitions("*,Auto,Auto")};
                Put(line,Label(Path.GetFileName(path)),0);
                Put(line,Btn(T("Inspect"),()=>InspectFile(path)),0,1);
                Put(line,Click("×",()=>{queue.Remove(path);Draw();}),0,2);files.Children.Add(line);
            }
            var install=Btn(T("InstallBtn"),Install,true);install.IsEnabled=dev.Serial!=null && queue.Count!=0;
            install.HorizontalAlignment=HorizontalAlignment.Stretch;
            var body=Stack(Label(T("Queue")+"  /  "+queue.Count,12,accent,true),
                Row(Btn(T("AddFile"),async()=>{Add(await Pick(true));}),Click(T("ClearFiles"),()=>{queue.Clear();Draw();})),
                queue.Count==0?(Control)new Border{BorderBrush=rule,BorderThickness=new Thickness(1),Padding=new Thickness(14),MinHeight=90,Child=Label(T("DropTitle"),14,muted)}:new ScrollViewer{MaxHeight=115,Content=files},
                Label(T("Method"),12,muted),Select(methods.Select(T).ToArray(),mode,n=>mode=n),
                Row(Tick(T("OptGrantPerms"),grant,v=>grant=v),Tick(T("OptReinstall"),replace,v=>replace=v)),install);
            DragDrop.SetAllowDrop(body,true);
            body.AddHandler(DragDrop.DropEvent,(s,e)=>{if(!busy)Add((e.DataTransfer.TryGetFiles()??Array.Empty<IStorageItem>()).Select(x=>x.TryGetLocalPath()));});
            return body;
        }
        void Add(IEnumerable<string> paths){
            foreach(var path in paths)if(File.Exists(path)&&path.EndsWith(".apk",StringComparison.OrdinalIgnoreCase)&&!queue.Contains(path))queue.Add(path);
            Draw();
        }
        async Task<int> Choose(string question,string[] labels){
            var dlg=new Window{Title=Title,Width=430,SizeToContent=SizeToContent.Height,Background=bg,Foreground=ink,
                RequestedThemeVariant=RequestedThemeVariant,WindowStartupLocation=WindowStartupLocation.CenterOwner};
            var list=Stack(Label(question,15,ink,true));
            for(int i=0;i<labels.Length;i++){
                int j=i+1;var b=new Button{Content=labels[i],HorizontalAlignment=HorizontalAlignment.Stretch};
                b.Click+=(s,e)=>dlg.Close(j);list.Children.Add(b);
            }
            var cancel=new Button{Content=T("Cancel"),IsCancel=true};cancel.Click+=(s,e)=>dlg.Close(0);list.Children.Add(cancel);
            dlg.Content=Card(list);return await dlg.ShowDialog<int>(this);
        }
        async Task Install(){
            if(dev.Serial==null)return;
            int m=mode==0?await Choose(T("PromptQuestion"),methods.Skip(1).Select(T).ToArray()):mode;
            if(m<1||m>4)return;
            int ok=0;
            foreach(var file in queue.ToArray()){
                string tmp=Path.Combine(Path.GetTempPath(),"changan-"+Guid.NewGuid().ToString("N")+".apk");
                try{
                    Log(Path.GetFileName(file)+" · "+T(methods[m]));
                    if(m==1||m==3)await Task.Run(()=>Device.Sign(file,tmp));
                    var candidate=m==1||m==3?tmp:file;
                    ApkInfo info;
                    try{info=await Task.Run(()=>ApkLabel.Inspect(candidate,false));}
                    catch(Exception){Log(T("ApkInvalid"));continue;}
                    var fit=await CheckPackage(info);
                    string details=fit.Report(T);
                    Log(details);
                    if(fit.Blocked || (fit.Warning && await Choose(details+"\n"+T("FitProceed"),new[]{T("Continue")})!=1))continue;
                    await dev.Install(candidate,m>=3,grant,replace);
                    ok++;Log(F("InstalledSuccess",Path.GetFileName(file)));
                }catch(Exception ex){Log(F("InstalledFailed",Path.GetFileName(file),ex.Message));}
                finally{File.Delete(tmp);}
            }
            Log(F("SummaryResult",queue.Count,ok,queue.Count-ok));
        }
        Control Signer(){
            return Stack(Label(T("TabSigner"),17,accent,true),Label(T("SignerDropSubtitle"),13,muted),
                Btn(T("BrowseApk"),async()=>{signFile=(await Pick(false)).FirstOrDefault()??signFile;Draw();}),
                Label(signFile),Label(T("CertSource"),12,muted),Btn(T("SignNowBtn"),async()=>{
                    if(!File.Exists(signFile)){Log(T("BrowseApk"));return;}
                    var path=Path.Combine(Path.GetDirectoryName(signFile),Path.GetFileNameWithoutExtension(signFile)+"_signed.apk");
                    await Task.Run(()=>Device.Sign(signFile,path));Log(F("SignedSuccess",path));
                },true));
        }
        async Task LoadApps(){
            string list=await dev.Shell(system?"pm list packages -f":"pm list packages -3 -f");
            packages=AppCatalog.ParsePmList(list).Where(x=>Regex.IsMatch(x.Package,@"^[a-zA-Z0-9_.]+$")).ToList();
            Filter();
            Log(F("AppsFound",packages.Count));
            ResolveLabels(++catalogVersion,dev.Serial,packages);
        }
        async void ResolveLabels(int stamp,string target,List<InstalledApp> snapshot){
            var reader=new Device{Adb=dev.Adb,Serial=target,T=T,Log=Log};
            foreach(var entry in snapshot){
                if(stamp!=catalogVersion||!IsVisible||tab!=2||busy && entry!=snapshot.FirstOrDefault())break;
                if(entry.IsSystem||string.IsNullOrEmpty(entry.ApkPath)||!entry.ApkPath.StartsWith("/"))continue;
                string key=target+"|"+entry.ApkPath;
                string name;
                if(!labels.TryGetValue(key,out name)){
                    try{
                        var dir=Directory.CreateTempSubdirectory("changan735-label-");
                        string tmp=Path.Combine(dir.FullName,"base.apk");
                        try{
                            await reader.Run(new[]{"pull",entry.ApkPath,tmp},true,false,90);
                            name=await Task.Run(()=>ApkLabel.TryRead(tmp));
                        }finally{File.Delete(tmp);dir.Delete();}
                        if(stamp!=catalogVersion || tab!=2 || target!=dev.Serial)break;
                        if(labels.Count>=512)labels.Remove(labels.Keys.First());
                        labels[key]=name;
                    }catch{continue;}
                }
                if(!string.IsNullOrWhiteSpace(name))entry.Name=name;
            }
            if(stamp==catalogVersion && tab==2 && IsVisible)Filter();
        }
        void Filter(){
            var found=packages.Where(a=>string.IsNullOrEmpty(query)||a.Package.Contains(query,StringComparison.OrdinalIgnoreCase)||(a.Name??"").Contains(query,StringComparison.OrdinalIgnoreCase));
            var entries=found.OrderBy(a=>sort==2&&a.IsSystem).ThenBy(a=>sort==1?a.Package:a.Name).ToArray();
            var old=appList.Tag as InstalledApp[];
            var selected=old==null?null:old.ElementAtOrDefault(appList.SelectedIndex);
            appList.Tag=entries;appList.ItemsSource=entries.Select(x=>x.Name+"   ·   "+x.Package).ToArray();
            if(selected!=null)appList.SelectedIndex=Array.IndexOf(entries,selected);
        }
        async Task AppAction(int n){
            if(appList.SelectedIndex<0){Log(T("AppsHint"));return;}
            var item=((InstalledApp[])appList.Tag)[appList.SelectedIndex];
            string id=item.Package;
            if(n==4){await Clipboard.SetTextAsync(id);Log(F("AppPackageCopied",id));return;}
            if(n==5){
                if(string.IsNullOrEmpty(item.ApkPath)){Log(T("AppExportNoPath"));return;}
                var file=await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions{SuggestedFileName=id+".apk"});
                if(file==null)return;
                string path=file.TryGetLocalPath();if(path==null)throw new IOException(T("AppExportNoPath"));
                await dev.Run(new[]{"pull",item.ApkPath,path},true,false,240);Log(path);return;
            }
            if(n==2 && await Choose(F("ConfirmClearDataMsg",item.Name),new[]{T("AppClearData")})!=1)return;
            string[] commands={"monkey -p "+id+" -c android.intent.category.LAUNCHER 1","am force-stop "+id,"pm clear "+id,
                "am start -a android.settings.APPLICATION_DETAILS_SETTINGS -d package:"+id};
            Log(id+" "+await dev.Shell(commands[n]));
        }
        Control Apps(){
            var body=new Grid{RowDefinitions=new RowDefinitions("Auto,*,Auto")};
            var search=new TextBox{Watermark=T("AppsSearch"),Text=query};
            search.TextChanged+=(s,e)=>{query=search.Text??"";Filter();};
            var order=Select(new[]{T("AppsSortName"),T("AppsSortPackage"),T("AppsSortSystem")},sort,i=>{sort=i;Filter();});
            var sys=Tick(T("AppsShowSystem"),system,v=>system=v);
            sys.Click+=async(s,e)=>await Execute(LoadApps);
            appList=new ListBox{Background=bg,MinHeight=62};
            Filter();Put(body,Stack(Row(Btn(T("RefreshDevices"),LoadApps,true),sys),search,order),0);
            Put(body,appList,1);
            var actions=new WrapPanel{Margin=new Thickness(0,8,0,0)};
            var keys=new[]{"AppLaunch","AppForceStop","AppClearData","AppInfo","AppCopyPackage","AppExport"};
            for(int j=0;j<keys.Length;j++){
                int n=j;var action=Btn(T(keys[j]),()=>AppAction(n));action.Margin=new Thickness(0,0,4,4);actions.Children.Add(action);
            }
            Put(body,actions,2);return body;
        }
        async Task Screenshot(){
            var file=await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions{SuggestedFileName="Changan-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png"});
            if(file==null)return;
            using(var memory=new MemoryStream()){
                await dev.Run(new[]{"exec-out","screencap","-p"},true,false,30,null,memory);
                if(memory.Length<8||memory.GetBuffer()[0]!=137)throw new IOException(T("ScreenshotFailed"));
                using(var dest=await file.OpenWriteAsync()){dest.SetLength(0);memory.Position=0;await memory.CopyToAsync(dest);}
                Log(F("ScreenshotSaved",file.Name));
            }
        }
        async Task Reboot(bool recovery){
            if(await Choose(T(recovery?"ConfirmRecoveryMsg":"ConfirmRebootMsg"),new[]{T("Continue")})!=1)return;
            await dev.Run(recovery?new[]{"reboot","recovery"}:new[]{"reboot"});Disconnect();Draw();Log(T("RebootSent"));
        }
        Control Tools(){
            return Stack(Label(T("ToolsScreenHeader"),13,accent,true),
                Btn(T("ScreenshotTitle"),Screenshot),Btn(T("AndroidSettingsTitle"),async()=>{await dev.Shell("am start -a android.settings.SETTINGS");Log(T("SettingsOpened"));}),
                Label(T("ToolsSystemHeader"),13,accent,true),Row(Btn(T("RebootHeadunit"),()=>Reboot(false)),Btn(T("RebootRecovery"),()=>Reboot(true))),
                Btn(T("ClearCaches"),async()=>{await dev.Shell("pm trim-caches 1000M");Log(T("CachesTrimmed"));}),
                Btn(T("RestartAdb"),async()=>{await dev.Run(new[]{"kill-server"},false);await dev.Run(new[]{"start-server"},false);await Refresh();}));
        }
        async Task Diagnostics(){
            var file=await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions{SuggestedFileName="Changan-diagnostics.txt"});
            if(file==null)return;
            string report=Title+"\n"+Environment.OSVersion+"\ncert.jks: "+File.Exists(Device.Cert)+"\n";
            try{
                report+=await dev.Run(new[]{"version"},false)+"\n"+await dev.Run(new[]{"devices","-l"},false);
                if(dev.Serial!=null)report+="\n"+model+" / Android "+version;
            }catch(Exception ex){report+=ex.Message;}
            report+="\n"+journal;
            if(!string.IsNullOrEmpty(dev.Password))report=report.Replace(dev.Password,"***");
            using(var dest=await file.OpenWriteAsync())using(var writer=new StreamWriter(dest)){dest.SetLength(0);await writer.WriteAsync(report);}
            Log(file.Name);
        }
        Control Settings(){
            string[] languages={"az","ru","en"};int lang=Math.Max(0,Array.IndexOf(languages,config.Lang));
            int color=Math.Max(0,Array.IndexOf(colors,config.Accent)),car=Array.IndexOf(Models,config.Vehicle)+1;
            bool light=config.Light,intro=config.Intro;
            int preferred=config.Mode;
            var password=new TextBox{PasswordChar='●',Text=config.Password};
            var grid=new Grid{ColumnDefinitions=new ColumnDefinitions("*,*")};
            var left=Stack(Label(T("SettingsGeneralHeader"),13,accent,true),Label(T("LanguageLabel")),
                Select(new[]{"Azərbaycan","Русский","English"},lang,v=>lang=v),Label(T("Method")),
                Select(methods.Select(T).ToArray(),preferred,v=>preferred=v),Label(T("AdbPasswordLabel")),password,
                Row(Btn(T("DiagSaveBtn"),Diagnostics),Click(T("ClearLogsBtn"),()=>{journal="";console.Text="";})));
            left.Children.Add(UpdateControls());
            left.Margin=new Thickness(0,0,22,0);Put(grid,left,0);
            var right=Stack(Label(T("Themes"),13,accent,true),Label(T("AccentColor")),Select(colors.Select(T).ToArray(),color,v=>color=v),
                Select(new[]{T("ThemeDark"),T("ThemeLight")},light?1:0,v=>light=v==1),Label(T("CarArt")),
                Select(new[]{T("AutoModel")}.Concat(Models).ToArray(),car,v=>car=v),Tick(T("StartupAnimation"),intro,v=>intro=v),
                Click(T("SaveSettingsBtn"),()=>{
                    config.Lang=languages[lang];config.Vehicle=car==0?"":Models[car-1];config.Light=light;config.Accent=colors[color];
                    dev.Password=config.Password=password.Text??"";config.Mode=mode=preferred;config.Intro=intro;config.Save();Draw();Log(T("SettingsSaved"));
                },true));
            Put(grid,right,0,1);return grid;
        }
        Task Intro(){
            var done=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var car=new Image{Source=Picture("assets/A05.png"),Width=640,HorizontalAlignment=HorizontalAlignment.Right};
            var mark=Label("735",105,accent,true);mark.Margin=new Thickness(56,0,0,110);
            var board=new Grid{Background=bg,ClipToBounds=true,Children={car,mark}};
            var host=new Grid();Content=null;host.Children.Add(layout);host.Children.Add(board);Content=host;
            mark.Opacity=0;car.RenderTransform=new TranslateTransform(480,0);
            var clock=System.Diagnostics.Stopwatch.StartNew();
            var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(16)};
            Action close=()=>{timer.Stop();host.Children.Remove(board);done.TrySetResult(true);};
            board.PointerPressed+=(s,e)=>close();
            board.Focusable=true;board.Focus();
            board.KeyDown+=(s,e)=>{if(e.Key==Key.Escape)close();};
            timer.Tick+=(s,e)=>{
                double t=Math.Min(1,clock.Elapsed.TotalSeconds/1.9);
                car.RenderTransform=new TranslateTransform(480*Math.Pow(1-t,3),25*t);
                mark.Opacity=Math.Min(1,t*3);
                board.Opacity=Math.Min(1,5*(1-t));
                if(t>=1)close();
            };
            timer.Start();return done.Task;
        }
        public async Task Smoke(){
            await Intro();
#if DEBUG
            string sample=Environment.GetEnvironmentVariable("CHANGAN_INSPECT_SAMPLE");
            if(!string.IsNullOrEmpty(sample)){Add(new[]{sample});await InspectFile(sample);}
#endif
            foreach(var language in new[]{"az","ru","en"}){
                config.Lang=language;
                for(tab=0;tab<5;tab++){Draw();await Task.Delay(90);layout.UpdateLayout();
#if DEBUG
                if(language=="az"){using(var bitmap=new RenderTargetBitmap(new PixelSize(990,740))){bitmap.Render(layout);bitmap.Save("preview"+tab+".png");}}
#endif
                }
            }
            tab=0;
            for(int j=0;j<Models.Length;j++){config.Vehicle=Models[j];Draw();layout.UpdateLayout();}
            Console.WriteLine("GUI PASS");
        }
    }
}

