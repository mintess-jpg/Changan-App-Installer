using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using ChanganApp;
class Smoke {
 static MainWindow w;
 static BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
 static FieldInfo Field(string n){return typeof(MainWindow).GetField(n,flags);}
 static object Call(string n, params object[] a){return typeof(MainWindow).GetMethod(n,flags).Invoke(w,a);}
 [STAThread] static int Main(){
 try{
 var app=new Application(); if(File.Exists("retry.test"))File.WriteAllText("retry.test","0");
 Theme.Apply("dark"); DarkTheme.ApplyTo(app);
 if(app.Resources.MergedDictionaries.Count==0)throw new Exception("styles");
 w=new MainWindow();
 Field("_adbExe").SetValue(w,Path.GetFullPath("Mock.exe"));
 string inspectPath=Environment.GetEnvironmentVariable("CHANGAN_INSPECT_SAMPLE");
 if(!string.IsNullOrEmpty(inspectPath)){
  w.ShowInTaskbar=false;w.Opacity=0;w.Show();
  string result=null;int ticks=0;
  var poll=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(100)};
  poll.Tick+=(s,e)=>{
   if(w.OwnedWindows.Count==0)return;
   var window=w.OwnedWindows[0];
   var body=(DockPanel)window.Content;
   var box=(TextBox)body.Children[2];
   if(box.Text=="…" && ++ticks<100)return;
   result=box.Text;poll.Stop();window.Close();
  };
  poll.Start();Call("ShowInspector",inspectPath);
  if(result==null||!result.Contains("org.localsend.localsend_app")||!result.Contains("SHA-256"))throw new Exception("Inspector dialog");
  return 0;
 }
 foreach(string theme in new[]{"dark","light"}){
 Theme.Apply(theme); DarkTheme.ResetStyles(); DarkTheme.ReapplyTo(app);
 if(app.Resources.MergedDictionaries.Count==0)throw new Exception("styles");
 ((AppSettings)Field("_settings").GetValue(w)).Theme=theme;Call("ApplyThemeChange");
 foreach(string l in new[]{"az","ru","en"}){
 ((AppSettings)Field("_settings").GetValue(w)).Language=l;
 Call("ApplyLocalization");
 var dlg=new SignPromptDialog("sample.apk",l);dlg.Measure(new Size(520,700));dlg.Arrange(new Rect(dlg.DesiredSize)); if(l=="az" && theme=="dark") Render(dlg.Content as FrameworkElement,"dialog.png");
 for(int i=0;i<5;i++){Call("SwitchTab",i);var panel=(FrameworkElement)w.Content; panel.Measure(new Size(880,640));panel.Arrange(new Rect(0,0,880,640));panel.UpdateLayout();if(i<2)Render(panel,"ui-"+theme+"-"+l+i+".png");if(l=="az"&&theme=="dark")Render(panel,"tab"+i+".png");if(l=="az" && i==0) Render(panel,theme+".png"); if(l=="az"&&i==4){Call("SelectSettingsPage",true);Render(panel,theme+"-settings.png");}}
 Console.WriteLine(theme+" "+l+" OK");
 }}
 var prefs=(AppSettings)Field("_settings").GetValue(w);prefs.Language="az";prefs.Theme="dark";Call("ApplyThemeChange");Call("StartIntro");if(Field("_intro").GetValue(w)!=null){var loop=new DispatcherFrame();var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(1500)};timer.Tick+=(s,e)=>{timer.Stop();loop.Continue=false;};timer.Start();Dispatcher.PushFrame(loop); Render((FrameworkElement)w.Content,"intro.png");var finish=new DispatcherFrame();var endTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(1300)};endTimer.Tick+=(s,e)=>{endTimer.Stop();finish.Continue=false;};endTimer.Start();Dispatcher.PushFrame(finish);if(Field("_intro").GetValue(w)!=null)throw new Exception("intro still visible");Console.WriteLine("Intro OK");}
 prefs.Intro=false;Call("StartIntro");
 if(Field("_intro").GetValue(w)!=null)throw new Exception("disabled intro");
 Call("PlayIntro");if(Field("_intro").GetValue(w)==null)throw new Exception("manual intro");Call("EndIntro");
 Console.WriteLine("Manual and disabled intro OK");
 var detect=typeof(MainWindow).GetMethod("DetectModel",BindingFlags.Static|BindingFlags.NonPublic);
 var names=(string[])typeof(MainWindow).GetField("Models",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
 for(int j=0;j<names.Length;j++){
 if((int)detect.Invoke(null,new object[]{names[j]})!=j)throw new Exception("mapping "+names[j]);
 var art=(System.Windows.Media.Imaging.BitmapSource)typeof(MainWindow).GetMethod("Sketch",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{j});var encoder=new System.Windows.Media.Imaging.PngBitmapEncoder();encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(art));using(var dest=File.Create("trace"+j+".png"))encoder.Save(dest);
 }
 Console.WriteLine("All sketches OK");
 var gallery=new System.Windows.Controls.Primitives.UniformGrid{Columns=5,Rows=7,Background=new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(13,12,10))};
 for(int j=0;j<names.Length;j++){
 var tile=new StackPanel {Margin=new Thickness(8)};
 tile.Children.Add(new Image{Source=(System.Windows.Media.Imaging.BitmapSource)typeof(MainWindow).GetMethod("Sketch",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{j}),Height=138});System.Windows.Media.RenderOptions.SetBitmapScalingMode(tile,System.Windows.Media.BitmapScalingMode.HighQuality);
 tile.Children.Add(new TextBlock{Text=names[j],Foreground=System.Windows.Media.Brushes.White,FontSize=16,Margin=new Thickness(0,6,0,0),HorizontalAlignment=HorizontalAlignment.Center});
 gallery.Children.Add(tile);
 }
 gallery.Measure(new Size(1460,1344));gallery.Arrange(new Rect(0,0,1460,1344));gallery.UpdateLayout();
 var page=new System.Windows.Media.Imaging.RenderTargetBitmap(1460,1344,96,96,System.Windows.Media.PixelFormats.Pbgra32);
 page.Render(gallery);var png=new System.Windows.Media.Imaging.PngBitmapEncoder();png.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(page));using(var f=File.Create("models.png"))png.Save(f);
 SynchronizationContextSetup();
 var settings=(AppSettings)Field("_settings").GetValue(w);
 settings.Language="az";settings.Theme="dark";
 Call("SwitchTab",0);
 var queue=(List<string>)Field("_selectedApkPaths").GetValue(w);
 string fixtures=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())).FullName;
 foreach(string name in new[]{"LocalSend.apk","MyGesture.apk"}){
 string file=Path.Combine(fixtures,name);
 using(var sample=File.Open(file,FileMode.CreateNew))sample.SetLength(name=="LocalSend.apk"?2097152:1048576);
 queue.Add(Path.GetFullPath(file));
 }
 foreach(string vehicle in new[]{"Qiyuan A05","UNI-V","CS55"}){
 File.WriteAllText("vehicle.test",vehicle);
 Call("ApplyThemeChange");
 var connect=(Task)Call("RefreshDevicesAsync");
 var pump=new DispatcherFrame();connect.ContinueWith(t=>pump.Continue=false);Dispatcher.PushFrame(pump);connect.Wait();
 var profile=(DeviceProfile)Field("_profile").GetValue(w);
 if(profile==null || profile.Api!=28 || profile.Dpi!=240 || profile.FreeKiB!=4194304 || profile.Resolution!="1920x720" || profile.RamKiB!=2097152 || profile.Abis!="arm64-v8a,armeabi-v7a")throw new Exception("USB profile");
 if(!((TextBlock)Field("_carName").GetValue(w)).Text.Contains(vehicle))throw new Exception("connection "+vehicle);
 Render((FrameworkElement)w.Content,vehicle.Replace(" ","")+".png");
 Console.WriteLine("connected: "+vehicle);
 }
 string savedPassword=settings.AdbPassword;
 try {
 settings.AdbPassword="sample";
 File.WriteAllText("prompt.test","slow");
 var slow=(Task)Call("RefreshDevicesAsync");
 var wait=new DispatcherFrame();slow.ContinueWith(t=>wait.Continue=false);Dispatcher.PushFrame(wait);slow.Wait();
 if((string)Field("_selectedSerial").GetValue(w)!="TEST" || !(bool)Field("_needsPassword").GetValue(w) ||
 ((DeviceProfile)Field("_profile").GetValue(w)).Api!=null)throw new Exception("Slow USB profile disconnected");
 }finally{settings.AdbPassword=savedPassword;File.Delete("prompt.test");}
 foreach(string f in queue)File.Delete(f);Directory.Delete(fixtures);
 foreach(string color in Theme.Accents){settings.Accent=color;Call("ApplyThemeChange");if(Theme.BrandHex!=Theme.Swatch(Array.IndexOf(Theme.Accents,color))||((ComboBox)Field("_deviceCombo").GetValue(w)).SelectedIndex!=0)throw new Exception(color);
 var bitmapIcon=(System.Windows.Media.Imaging.BitmapSource)w.Icon;
 byte[] buffer=new byte[64*64*4];bitmapIcon.CopyPixels(buffer,64*4,0);
 var current=(System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(Theme.BrandHex);
 int count=0;for(int pos=0;pos<buffer.Length;pos+=4)if(buffer[pos+3]==255 && buffer[pos]==current.B && buffer[pos+1]==current.G && buffer[pos+2]==current.R)count++;
 if(count<150)throw new Exception("Icon "+color);Console.WriteLine("Icon "+color+" OK");}
 Console.WriteLine("Accent changes OK");
 queue.Clear();settings.Language="en";Call("ApplyLocalization");
 var timeout=(Tuple<int,string,string>)Call("RunProcess",Path.GetFullPath("Mock.exe"),"slow",null,300,null,null,null);
 if(timeout.Item1!=-2)throw new Exception("timeout");
 Console.WriteLine("timeout OK");
 Field("_selectedSerial").SetValue(w,"TEST");
 ((CheckBox)Field("_optGrantPerms").GetValue(w)).IsChecked=false;
 var bytes=File.ReadAllBytes(Environment.GetEnvironmentVariable("CHANGAN_TRANSFER_SAMPLE"));
 File.WriteAllBytes("sample.test",bytes);
 ((List<string>)Field("_selectedApkPaths").GetValue(w)).Add(Path.GetFullPath("sample.test"));
 SynchronizationContextSetup();
 Field("_jksPath").SetValue(w,Path.GetFullPath("../cert.jks"));
 foreach(int mode in new[]{4,2,3,1}){
 Environment.SetEnvironmentVariable("CHANGAN_TEST_SIGNED",mode==3?"yes":null);
 ((AppSettings)Field("_settings").GetValue(w)).SigningMode=(InstallSigningMode)mode;
 ((ComboBox)Field("_quickMode").GetValue(w)).SelectedIndex=mode;
 var task=(Task)Call("OnInstallApkAsync");
 if(!(bool)Field("_isInstalling").GetValue(w))throw new Exception("lock");
 var frame=new DispatcherFrame();task.ContinueWith(t=>frame.Continue=false);Dispatcher.PushFrame(frame);task.Wait();
 string log=((TextBlock)Field("_installLog").GetValue(w)).Text;
 Console.WriteLine(log);
 if((bool)Field("_isInstalling").GetValue(w)||!log.Contains("Success: 1")||log.Contains("failed:")||!log.Contains("sample.test"))return 7;
 }
 return 0;
 } catch(Exception e){Console.WriteLine(e);return 1;}
 }
 static void Render(FrameworkElement root,string name){
 if(name!="dialog.png"){root.Measure(new Size(980,720));root.Arrange(new Rect(0,0,980,720));foreach(string n in new[]{"_installPanel","_settingsPanel","_signerPanel","_appsPanel","_toolsPanel"}){var p=(FrameworkElement)Field(n).GetValue(w);p.BeginAnimation(UIElement.OpacityProperty,null);p.Opacity=1;p.RenderTransform=null;}}else{root.Measure(new Size(520,670));root.Arrange(new Rect(0,0,520,root.DesiredSize.Height));} root.UpdateLayout(); var bmp=new System.Windows.Media.Imaging.RenderTargetBitmap((int)root.ActualWidth,(int)root.ActualHeight,96,96,System.Windows.Media.PixelFormats.Pbgra32);
 var visual=new System.Windows.Media.DrawingVisual();using(var dc=visual.RenderOpen()){dc.DrawRectangle(new System.Windows.Media.VisualBrush(root),null,new Rect(0,0,root.ActualWidth,root.ActualHeight));}bmp.Render(visual);var enc=new System.Windows.Media.Imaging.PngBitmapEncoder();enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));using(var f=File.Create(name))enc.Save(f);
 }
 static void SynchronizationContextSetup(){System.Threading.SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());}
}



