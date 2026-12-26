using System;
using System.IO;
using System.Threading.Tasks;
#if NET8_0
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
#else
using System.Windows;
using System.Windows.Controls;
#endif
namespace ChanganApp
{
#if NET8_0
    public sealed partial class MainView
#else
    public sealed partial class MainWindow
#endif
    {
        readonly Updates updates=new Updates();
        bool checking,starting;
        CheckBox autoUpdates,previewUpdates;
        Button updateButton;
        TextBlock updateStatus;
        void UpdateText(){
            if(autoUpdates==null)return;
            autoUpdates.Content=T("UpdateAuto");
            previewUpdates.Content=T("UpdatePreview");
            updateButton.Content=T(checking?"UpdateChecking":"UpdateCheck");
        }
        void SaveUpdates(){
            updates.Auto=autoUpdates.IsChecked==true;
            updates.Preview=previewUpdates.IsChecked==true;
            try{updates.Save();}catch(Exception){UpdateMessage("UpdateDisk");}
        }
        void UpdateMessage(string key){
            if(updateStatus!=null)updateStatus.Text=T(key);
#if NET8_0
            Log(T(key));
#else
            AppendInstallLog("AppTitle",T(key));
#endif
        }
        StackPanel UpdateControls(){
#if NET8_0
            autoUpdates=Tick("",updates.Auto,v=>SaveUpdates());
            previewUpdates=Tick("",updates.Preview,v=>SaveUpdates());
            updateButton=new Button{Foreground=ink,Background=bg,BorderBrush=rule,MinHeight=35};
            updateStatus=Label("");
            var panel=Stack(Label("735   /   "+Updates.Current,13,accent,true),autoUpdates,previewUpdates,updateButton,updateStatus);
#else
            autoUpdates=MakeCheckBox(updates.Auto);
            previewUpdates=MakeCheckBox(updates.Preview);
            autoUpdates.Click+=(s,e)=>SaveUpdates();
            previewUpdates.Click+=(s,e)=>SaveUpdates();
            updateButton=MakeSecondaryButton("",14,7);
            updateStatus=new TextBlock{Foreground=BrushHex("#CBD5E1"),TextWrapping=TextWrapping.Wrap};
            var panel=new StackPanel{Margin=new Thickness(0,6,0,14)};
            panel.Children.Add(new TextBlock{Text="735   /   "+Updates.Current,Foreground=BrushHex("#38BDF8"),FontWeight=FontWeights.Bold});
            foreach(Control c in new Control[]{autoUpdates,previewUpdates,updateButton}){
                c.Margin=new Thickness(0,6,0,6);c.HorizontalAlignment=HorizontalAlignment.Left;panel.Children.Add(c);
            }
            panel.Children.Add(updateStatus);
#endif
            updateButton.Click+=async(s,e)=>await CheckUpdates(true);
            UpdateText();UpdateEnabled();
            return panel;
        }
        void UpdateEnabled(){
            if(autoUpdates==null)return;
            autoUpdates.IsEnabled=previewUpdates.IsEnabled=updateButton.IsEnabled=!checking;
        }
        async Task<int> Offer(){
            string title=updates.Tag+"    /    "+updates.Name+"    /    "+(updates.Size/1048576.0).ToString("0.0")+" MiB";
            string destination=updates.Prepare();
            string notes=(updates.Name.EndsWith(".deb")?T("UpdateDeb"):T("UpdatePortable")+"\n"+destination)+"\n\n"+updates.Notes;
#if NET8_0
            var dlg=new Window{Title=title,Width=660,Height=450,Background=bg,WindowStartupLocation=WindowStartupLocation.CenterOwner};
            var grid=new Grid{RowDefinitions=new RowDefinitions("Auto,*,Auto"),Margin=new Thickness(18)};
            Put(grid,Label(title,14,accent,true),0);
            Put(grid,new ScrollViewer{Content=Label(notes)},1);
            var actions=Row();
            string[] keys={"UpdateLater","UpdateSkip","UpdateInstall"};
            for(int i=0;i<3;i++){
                int n=i;
                var b=new Button{Content=T(keys[i]),Foreground=n==2?onAccent:ink,Background=n==2?accent:paper,MinHeight=36};
                b.Click+=(s,e)=>dlg.Close(n);actions.Children.Add(b);
            }
            Put(grid,actions,2);dlg.Content=grid;return await dlg.ShowDialog<int>(this);
#else
            var dlg=new Window{Title=title,Owner=this,Width=660,Height=450,Background=BrushHex("#131627"),WindowStartupLocation=WindowStartupLocation.CenterOwner};
            var panel=new DockPanel{Margin=new Thickness(18)};
            var actions=new WrapPanel{Margin=new Thickness(0,14,0,0)};
            DockPanel.SetDock(actions,Dock.Bottom);panel.Children.Add(actions);
            int result=0;string[] keys={"UpdateLater","UpdateSkip","UpdateInstall"};
            for(int i=0;i<3;i++){
                int n=i;var b=MakeSecondaryButton(T(keys[i]),14,7);
                b.Margin=new Thickness(0,0,8,0);b.Click+=(s,e)=>{result=n;dlg.Close();};actions.Children.Add(b);
            }
            panel.Children.Add(new ScrollViewer{Content=new TextBlock{Text=notes,TextWrapping=TextWrapping.Wrap,Foreground=BrushHex("#CBD5E1"),FontSize=Theme.Type.Lead}});
            dlg.Content=panel;dlg.ShowDialog();return await Task.FromResult(result);
#endif
        }
        async Task<bool> WaitForIdle(){
            while(IsVisible){
#if NET8_0
                if(!busy&&Updates.Active==0)return true;
#else
                if(!_isInstalling&&!_connecting&&!_appsLoading&&!_signing&&IsEnabled&&Updates.Active==0)return true;
#endif
                await Task.Delay(400);
            }
            return false;
        }
        async Task StartupUpdates(){
            if(System.Reflection.Assembly.GetEntryAssembly()!=typeof(Updates).Assembly)return;
            Updates.Ready();
            await Task.Delay(4500);
            if(IsVisible&&updates.Auto&&Environment.GetCommandLineArgs().Length==1)await CheckUpdates(false);
        }
        async Task CheckUpdates(bool manual){
            if(checking)return;
            checking=true;UpdateEnabled();UpdateText();if(updateStatus!=null)updateStatus.Text="";
            try{
                if(!await Task.Run(()=>updates.Check(manual))){
                    if(manual)UpdateMessage("UpdateNone");
                    return;
                }
                if(!await WaitForIdle())return;
                int action=await Offer();
                if(action==1){updates.Skip=updates.Tag;updates.Save();}
                if(action!=2)return;
                manual=true;
                UpdateMessage("UpdateDownloading");
                string path=await Task.Run(()=>updates.Download());
                if(!await WaitForIdle())return;
                starting=true;IsEnabled=false;
                if(await Task.Run(()=>updates.Start(path))){
                    starting=false;Close();
                }else UpdateMessage("UpdateDeb");
            }catch(Exception e){if(manual&&IsVisible)UpdateMessage(Updates.Error(e));}
            finally{
                if(starting){starting=false;IsEnabled=true;}
                checking=false;UpdateEnabled();UpdateText();
            }
        }
    }
}
