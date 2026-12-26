using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Text.RegularExpressions;

namespace ChanganApp
{
    public sealed partial class MainWindow
    {
        private static readonly string[] Models = {
            "Qiyuan A05","UNI-V","CS55 Plus","Nevo A06","Nevo A07","Nevo Q05",
            "Nevo Q06","Nevo Q07","Nevo E07","UNI-T","UNI-K","UNI-Z",
            "CS35 Plus","CS75 Plus","CS95","Alsvin","Eado Plus","Lamore",
            "Lumin","Hunter","CS85","X5 Plus","X7 Plus","CS15",
            "Deepal G318","Deepal S09","Deepal S07","Deepal S05","CS75 Pro","Eado Max",
            "Deepal L07","Deepal SL03","CS35 Max","F70","UNI-S"
        };
        private static readonly string[] Codes = "A05 UNIV CS55 A06 A07 Q05 Q06 Q07 E07 UNIT UNIK UNIZ CS35 CS75 CS95 ALSVIN EADO LAMORE LUMIN HUNTER CS85 X5 X7 CS15 G318 S09 S07 S05 CS75PRO EADOMAX L07 SL03 CS35MAX F70 UNIS".Split(' ');
        private static int DetectModel(string model)
        {
            string key = Regex.Replace((model ?? "").ToUpperInvariant(), "[^A-Z0-9]", "");
            key = Regex.Replace(key, "^(CHANGAN)?(QIYUAN|NEVO|DEEPAL|OSHAN|OUSHAN)?", "");
            for (int i = Codes.Length - 1; i >= 0; i--)
                if (Regex.IsMatch(key, "^" + Codes[i] + "(PLUS|MAX|PRO|SPORT|EDITION|IDD|PHEV|EV|DM|[0-9]{4})*$")) return i;
            return -1;
        }

        // Identity follows the model table, not the display language or the order of a photo sheet.
        private static BitmapSource VehiclePhoto(int index)
        {
            using (var input=typeof(MainWindow).Assembly.GetManifestResourceStream("vehicle"+index))
            {
                BitmapSource source=BitmapFrame.Create(input,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
                // The Azerbaijani Eado Max launch photo shows two vehicles. Frame the front one.
                if(index==29) source=new CroppedBitmap(source,new Int32Rect(454,423,554,250));
                if(source.PixelWidth>720)
                {
                    double scale=660.0/source.PixelWidth;
                    source=new TransformedBitmap(source,new ScaleTransform(scale,scale));
                }
                return source;
            }
        }

        // Share precomputed alpha masks with Linux and retain only the last tinted sketch.
        private static BitmapSource _lastSketch;
        private static int _lastModel=-1;
        private static Color _lastAccent;
        private static BitmapSource Sketch(int index)
        {
            var accent=BrushHex("Accent");
            if(index==_lastModel && _lastAccent==accent.Color && _lastSketch!=null)return _lastSketch;
            using(var input=typeof(MainWindow).Assembly.GetManifestResourceStream("trace"+index))
            {
                var mask=BitmapFrame.Create(input,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
                var drawing=new DrawingVisual();
                using(var dc=drawing.RenderOpen())
                {
                    dc.PushOpacityMask(new ImageBrush(mask));
                    dc.DrawRectangle(accent,null,new Rect(0,0,mask.PixelWidth,mask.PixelHeight));
                    dc.Pop();
                }
                var result=new RenderTargetBitmap(mask.PixelWidth,mask.PixelHeight,96,96,PixelFormats.Pbgra32);
                result.Render(drawing);
                result.Freeze();
                _lastModel=index; _lastAccent=accent.Color; _lastSketch=result;
                return result;
            }
        }

        private Border _vehicleCard;
        private Grid _installTop;
        private static Grid DeviceLayout(Grid right)
        {
            var layout=new Grid();
            layout.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(316)});
            layout.ColumnDefinitions.Add(new ColumnDefinition());
            Grid.SetColumn(right,1);
            layout.Children.Add(right);
            return layout;
        }

        private void MoveVehicleCard(int tab)
        {
            Grid host=tab==2 ? _appsPanel : tab==3 ? _toolsPanel : _installTop;
            if(_vehicleCard.Parent==host)return;
            ((Grid)_vehicleCard.Parent).Children.Remove(_vehicleCard);
            host.Children.Add(_vehicleCard);
        }

        private StackPanel _connection, _statusStack, _queueRows, _general, _appearance;
        private Image _car, _preview;
        private TextBlock _carName, _vehicleHeader, _queueHeader;
        private string _reportedModel;
        private bool _showThemes;
        private Button _generalButton, _themesButton;
        private ComboBox _modelPicker, _quickMode;
        private TextBlock _methodTitle;
        private InstallSigningMode CurrentMode { get { return (InstallSigningMode)_quickMode.SelectedIndex; } }

        private void UpdateCar()
        {
            if (_car == null) return;
            int detected = _selectedSerial == null ? -1 : DetectModel(_reportedModel);
            int manual = Array.IndexOf(Models, _settings.Vehicle);
            int i = detected >= 0 ? detected : manual;
            _car.Source = Sketch(i < 0 ? 2 : i);
            _carName.Text = i < 0 ? T("PreviewCar") + "  ·  CS55 Plus" : (detected < 0 ? T("PreviewCar")+"  ·  " : "")+Models[i];
            _car.Opacity = i < 0 ? 0.88 : 1;
            if (_preview != null) _preview.Source = manual < 0 ? _car.Source : Sketch(manual);
        }

        private TextBlock Caption(string key)
        {
            return new TextBlock { Text=T(key), FontFamily=new FontFamily(Theme.MonoFont),
                FontSize=Theme.Type.Small, FontWeight=FontWeights.Bold, Foreground=BrushHex("Accent"),
                VerticalAlignment=VerticalAlignment.Center };
        }

        private Border Surface(UIElement child)
        {
            return new Border { Child=child, Background=BrushHex("Surface"), BorderBrush=BrushHex("Border"),
                BorderThickness=new Thickness(1), CornerRadius=new CornerRadius(Theme.Layout.CardRadius), Padding=new Thickness(16,12,16,12) };
        }

        private void AttachControls()
        {
            _connectBtn.Margin=new Thickness(0);
            _deviceCombo.Margin=new Thickness(0,6,0,7);
            _deviceInfoText.TextWrapping=TextWrapping.Wrap;
            _deviceInfoText.MaxHeight=46;
            _deviceInfoText.TextTrimming=TextTrimming.None;
            _deviceInfoText.SetBinding(ToolTipProperty,new System.Windows.Data.Binding("Text"){Source=_deviceInfoText});
            _statusText.MaxWidth=237;
            _connection.Children.Add(_statusStack);
            _connection.Children.Add(_deviceCombo);
            var buttons=new Grid();
            buttons.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
            buttons.ColumnDefinitions.Add(new ColumnDefinition());
            Grid.SetColumn(_refreshBtn,0); Grid.SetColumn(_connectBtn,1);
            buttons.Children.Add(_refreshBtn); buttons.Children.Add(_connectBtn);
            _connection.Children.Add(buttons);
        }

        private Grid BuildInstallPanel()
        {
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height=new GridLength(2,GridUnitType.Star), MinHeight=306 });
            grid.RowDefinitions.Add(new RowDefinition { Height=new GridLength(1,GridUnitType.Star), MinHeight=112 });
            var top = new Grid { Margin=new Thickness(0,0,0,12) };
            top.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(316) });
            top.ColumnDefinitions.Add(new ColumnDefinition());
            grid.Children.Add(top);
            var left = new DockPanel();
            _vehicleHeader = Caption("Device");
            _carName = Caption("AutoModel");
            _carName.Foreground=BrushHex("TextSecondary");
            var line = new DockPanel();
            DockPanel.SetDock(_carName,Dock.Right);
            line.Children.Add(_carName); line.Children.Add(_vehicleHeader);
            DockPanel.SetDock(line,Dock.Top); left.Children.Add(line);
            _connection = new StackPanel();
            DockPanel.SetDock(_connection,Dock.Bottom); left.Children.Add(_connection);
            _car = new Image { Stretch=Stretch.Uniform, Margin=new Thickness(0,4,0,4) };
            RenderOptions.SetBitmapScalingMode(_car,BitmapScalingMode.HighQuality);
            left.Children.Add(_car);
            var device = Surface(left);
            device.Margin=new Thickness(0,0,12,0); top.Children.Add(device);
            _vehicleCard=device; _installTop=top; AttachControls();

            var right = new DockPanel();
            _dropZoneBorder = Surface(right);
            _dropZoneBorder.AllowDrop=true;
            _dropZoneBorder.DragOver += (s,e)=> { _dropZoneBorder.BorderBrush=BrushHex("Accent"); e.Effects=DragDropEffects.Copy; e.Handled=true; };
            _dropZoneBorder.DragLeave += (s,e)=> _dropZoneBorder.BorderBrush=BrushHex("Border");
            _dropZoneBorder.Drop += OnInstallApkDrop;
            Grid.SetColumn(_dropZoneBorder,1); top.Children.Add(_dropZoneBorder);
            var head = new DockPanel();
            _browseApkBtn=MakeSecondaryButton("",12,5);
            _browseApkBtn.Click+=(s,e)=>BrowseInstallApks();
            DockPanel.SetDock(_browseApkBtn,Dock.Right); head.Children.Add(_browseApkBtn);
            _queueHeader=Caption("Queue"); head.Children.Add(_queueHeader);
            DockPanel.SetDock(head,Dock.Top); right.Children.Add(head);
            _installBtn=MakePrimaryIconButton(IconInstall,"",18,8);
            _installBtn.HorizontalAlignment=HorizontalAlignment.Stretch;
            _installBtn.MinHeight=40;
            _installBtn.IsEnabled=false;
            _installBtn.Click+=async(s,e)=>await OnInstallApkAsync();
            DockPanel.SetDock(_installBtn,Dock.Bottom); right.Children.Add(_installBtn);
            var checks=new WrapPanel { Margin=new Thickness(0,6,0,8) };
            _optGrantPerms=MakeCheckBox(true); _optReinstall=MakeCheckBox(true);
            checks.Children.Add(_optGrantPerms); checks.Children.Add(_optReinstall);
            DockPanel.SetDock(checks,Dock.Bottom); right.Children.Add(checks);
            var method=new DockPanel {Margin=new Thickness(0,5,0,0)};
            _quickMode=new ComboBox { Width=238,MinHeight=Theme.Layout.ControlHeight, VerticalContentAlignment=VerticalAlignment.Center };
            for (int i=0;i<5;i++) _quickMode.Items.Add(new ComboBoxItem());
            _quickMode.SelectedIndex=(int)_settings.SigningMode;
            DockPanel.SetDock(_quickMode,Dock.Right);method.Children.Add(_quickMode);
            _methodTitle=Caption("Method");
            _methodTitle.FontFamily=new FontFamily(Theme.BodyFont);
            _methodTitle.Foreground=BrushHex("TextPrimary"); _methodTitle.TextWrapping=TextWrapping.Wrap;
            method.Children.Add(_methodTitle);
            DockPanel.SetDock(method,Dock.Bottom); right.Children.Add(method);
            var summary=new DockPanel();
            _clearFilesBtn=MakeSecondaryButton("",10,3);
            _clearFilesBtn.Click+=(s,e)=>ClearSelectedApks();
            DockPanel.SetDock(_clearFilesBtn,Dock.Right); summary.Children.Add(_clearFilesBtn);
            _selectedFileSize=Caption("Queue"); _selectedFileSize.Foreground=BrushHex("TextSecondary");
            _selectedFileSize.Margin=new Thickness(10,0,8,0);
            DockPanel.SetDock(_selectedFileSize,Dock.Right); summary.Children.Add(_selectedFileSize);
            _selectedFileName=Caption("Queue"); _selectedFileName.TextTrimming=TextTrimming.CharacterEllipsis;
            summary.Children.Add(_selectedFileName);
            _fileSelectedCard=new Border { Child=summary, Visibility=Visibility.Collapsed };
            DockPanel.SetDock(_fileSelectedCard,Dock.Bottom);right.Children.Add(_fileSelectedCard);
            var area=new Grid { Margin=new Thickness(0,7,0,6) };
            var empty=new StackPanel { VerticalAlignment=VerticalAlignment.Center };
            _dropTitleText=Caption("DropTitle"); _dropSubtitleText=Caption("DropSubtitle");
            foreach(var t in new[]{_dropTitleText,_dropSubtitleText})
            {
                t.TextAlignment=TextAlignment.Center; t.TextWrapping=TextWrapping.Wrap;
                t.FontFamily=new FontFamily(Theme.BodyFont); t.Foreground=BrushHex("TextSecondary");
                empty.Children.Add(t);
            }
            _dropSubtitleText.Margin=new Thickness(0,5,0,0); _dropSubtitleText.FontWeight=FontWeights.Normal;
            area.Children.Add(empty);
            _queueRows=new StackPanel();
            area.Children.Add(new ScrollViewer{Content=_queueRows,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
            right.Children.Add(area);
            var logBox=MakeTerminalBox(out _installOutputHeader,out _copyInstallLogBtn,out _installScroll,out _installLog);
            _copyInstallLogBtn.Click+=(s,e)=>CopyToClipboard(_installLog.Text,_copyInstallLogBtn);
            Grid.SetRow(logBox,1); grid.Children.Add(logBox);
            return grid;
        }

        private void ShowInspector(string file)
        {
            if (_isInstalling) return;
            var dlg = new Window {
                Owner=this, Title=T("Inspector"), Width=580, Height=550, MinWidth=350, MinHeight=250,
                WindowStartupLocation=WindowStartupLocation.CenterOwner, ShowInTaskbar=false,
                Background=BrushHex("#131627"), Foreground=BrushHex("TextPrimary")
            };
            var panel=new DockPanel { Margin=new Thickness(18) };
            var title=new TextBlock { Text=Path.GetFileName(file), FontFamily=new FontFamily(Theme.DisplayFont),
                FontSize=Theme.Type.Display, FontWeight=FontWeights.Bold, Foreground=BrushHex("Accent"),
                TextTrimming=TextTrimming.CharacterEllipsis, Margin=new Thickness(0,0,0,12) };
            DockPanel.SetDock(title,Dock.Top);panel.Children.Add(title);
            var close=MakeSecondaryButton(T("ApkClose"),14,6);
            close.IsCancel=true;
            close.HorizontalAlignment=HorizontalAlignment.Right;
            close.Margin=new Thickness(0,12,0,0);
            DockPanel.SetDock(close,Dock.Bottom);panel.Children.Add(close);
            var text=new TextBox { IsReadOnly=true, Text="…", AcceptsReturn=true, TextWrapping=TextWrapping.Wrap,
                FontFamily=new FontFamily(Theme.MonoFont), FontSize=Theme.Type.Body,
                Background=BrushHex("#131627"), Foreground=BrushHex("TextPrimary"),
                Padding=new Thickness(10), VerticalContentAlignment=VerticalAlignment.Top,
                VerticalScrollBarVisibility=ScrollBarVisibility.Auto };
            panel.Children.Add(text);
            dlg.Content=panel;
            dlg.Loaded+=async (s,e)=>{
                try {
                    var info=await System.Threading.Tasks.Task.Run(()=>ApkLabel.Inspect(file));
                    title.Text=info.Label;
                    text.Text=info.Report(T);
                    if(!dlg.IsVisible)return;
                    var fit=await CheckPackage(info,_selectedSerial);
                    text.Text=fit.Report(T)+"\n\n"+info.Report(T);
                } catch(Exception) { text.Text=T("ApkInvalid"); }
            };
            dlg.ShowDialog();
        }
        private void DrawQueue()
        {
            _queueRows.Children.Clear();
            ((StackPanel)_dropTitleText.Parent).Visibility=_selectedApkPaths.Count==0 ? Visibility.Visible : Visibility.Collapsed;
            foreach (string file in _selectedApkPaths)
            {
                var row=new DockPanel { Margin=new Thickness(0,2,0,2) };
                var remove=MakeSecondaryButton("×",9,2);
                remove.ToolTip=T("RemoveFile");
                remove.Click+=(s,e)=> { if (!_isInstalling) { _selectedApkPaths.Remove(file); RefreshSelectedFilesUi(); } };
                DockPanel.SetDock(remove,Dock.Right); row.Children.Add(remove);
                var inspect=MakeSecondaryButton(T("Inspect"),10,2);
                inspect.ToolTip=T("Inspector");
                inspect.Margin=new Thickness(0,0,6,0);
                inspect.Click+=(s,e)=>ShowInspector(file);
                DockPanel.SetDock(inspect,Dock.Right);row.Children.Add(inspect);
                var size=Caption("Queue"); size.Foreground=BrushHex("TextSecondary");
                size.Margin=new Thickness(10,0,12,0);
                size.Text=(new FileInfo(file).Length/1048576.0).ToString("0.##")+" MB";
                DockPanel.SetDock(size,Dock.Right);row.Children.Add(size);
                row.Children.Add(new TextBlock { Text=Path.GetFileName(file), ToolTip=file, VerticalAlignment=VerticalAlignment.Center,
                    TextTrimming=TextTrimming.CharacterEllipsis, Foreground=BrushHex("TextPrimary"), FontSize=Theme.Type.Body });
                _queueRows.Children.Add(row);
            }
        }

        private void SelectSettingsPage(bool themes)
        {
            _showThemes=themes;
            _general.Visibility=themes ? Visibility.Collapsed : Visibility.Visible;
            _appearance.Visibility=themes ? Visibility.Visible : Visibility.Collapsed;
            _generalButton.Foreground=BrushHex(themes ? "TextSecondary" : "Accent");
            _themesButton.Foreground=BrushHex(themes ? "Accent" : "TextSecondary");
        }

        private void BuildThemePage(ScrollViewer scroll,StackPanel stack)
        {
            _general=stack;
            var pages=new Grid();
            pages.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(190)});
            pages.ColumnDefinitions.Add(new ColumnDefinition());
            var menu=new StackPanel();
            var pageTitle=Caption("TabSettings");pageTitle.Margin=new Thickness(0,0,0,15);menu.Children.Add(pageTitle);
            _generalButton=MakeSecondaryButton(T("BackGeneral"),16,7);
            _themesButton=MakeSecondaryButton(T("Themes"),16,7);
            _themesButton.Margin=new Thickness(0,8,0,0);
            _generalButton.HorizontalAlignment=_themesButton.HorizontalAlignment=HorizontalAlignment.Stretch;
            _generalButton.Click+=(s,e)=>SelectSettingsPage(false);
            _themesButton.Click+=(s,e)=>SelectSettingsPage(true);
            menu.Children.Add(_generalButton);menu.Children.Add(_themesButton);
            var rail=Surface(menu);rail.VerticalAlignment=VerticalAlignment.Top;rail.Margin=new Thickness(0,0,12,0);
            pages.Children.Add(rail);Grid.SetColumn(stack,1);pages.Children.Add(stack);
            _appearance=new StackPanel();
            Grid.SetColumn(_appearance,1);pages.Children.Add(_appearance);
            var body=new StackPanel();
            body.Children.Add(MakeSettingRow(out _themeLabel,out _themeDesc,_themeCombo));
            var title=Caption("AccentColor");title.Margin=new Thickness(0,16,0,10);
            body.Children.Add(title);
            var swatches=new WrapPanel();
            foreach (string key in Theme.Accents)
            {
                int index=Array.IndexOf(Theme.Accents,key);
                var button=MakeSecondaryButton("",14,8);
                var contents=new StackPanel {Orientation=Orientation.Horizontal};
                contents.Children.Add(new Border {Width=15,Height=15,Background=BrushHex(Theme.Swatch(index)),
                    CornerRadius=new CornerRadius(2),Margin=new Thickness(0,0,9,0)});
                contents.Children.Add(new TextBlock{Text=T(key)+(_settings.Accent==key ? "   ✓" : "")});
                button.Content=contents;button.Margin=new Thickness(0,0,10,8);
                button.Click+=(s,e)=>{ _settings.Accent=key;_settings.Save(_baseDir);ApplyThemeChange(); };
                swatches.Children.Add(button);
            }
            body.Children.Add(swatches);
            var intro=MakeCheckBox(_settings.Intro);intro.Content=T("StartupAnimation");
            intro.Margin=new Thickness(0,8,0,18);
            intro.Click+=(s,e)=>{_settings.Intro=intro.IsChecked==true;_settings.Save(_baseDir);};
            var motionRow=new DockPanel {Margin=new Thickness(0,4,0,12)};
            var play=MakeSecondaryButton(T("PlayIntro"),12,6);
            play.Click+=(sender,args)=>PlayIntro();
            DockPanel.SetDock(play,Dock.Right);
            motionRow.Children.Add(play);
            intro.Margin=new Thickness(0,0,6,0);
            motionRow.Children.Add(intro);
            body.Children.Add(motionRow);
            _modelPicker=new ComboBox {Width=258,MinHeight=Theme.Layout.ControlHeight};
            _modelPicker.Items.Add(T("AutoModel"));
            foreach (string model in Models) _modelPicker.Items.Add(model);
            _modelPicker.SelectedIndex=Array.IndexOf(Models,_settings.Vehicle)+1;
            _modelPicker.SelectionChanged+=(s,e)=>{
                _settings.Vehicle=_modelPicker.SelectedIndex<=0 ? "" : Models[_modelPicker.SelectedIndex-1];
                _settings.Save(_baseDir);UpdateCar();
            };
            TextBlock label,desc;
            body.Children.Add(MakeSettingRow(out label,out desc,_modelPicker));
            label.Text=T("CarArt");desc.Text=T("ArtHelp");
            _preview=new Image {Height=124,Margin=new Thickness(0,8,0,4)};
            body.Children.Add(_preview);
            _appearance.Children.Add(Surface(body));
            SelectSettingsPage(_showThemes);
            scroll.Content=pages;
        }

        private UIElement BrandMark()
        {
            var mark=new StackPanel { Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center };
            mark.Children.Add(MakeVectorPath("M4,0 H22 L12,22 H6 L14,5 H3 Z M25,0 H43 L40,10 L37,12 L38,14 L35,22 H17 L19,17 H31 L32,14 H23 L25,9 H34 L35,5 H23 Z M46,0 H64 L62,5 H50 L49,9 H60 L55,22 H38 L40,17 H51 L52,14 H41 Z",BrushHex("Accent"),58,20));
            return mark;
        }
    }
}
