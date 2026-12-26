using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Shell;
using Microsoft.Win32;

using Path = System.IO.Path;
using WpfPath = System.Windows.Shapes.Path;

namespace ChanganApp
{
    public sealed partial class MainWindow : Window
    {
        private const string JksPassword = "123456789";
        private const string AndroidTmp = "/data/local/tmp";

        // Vector icon geometry data
        private const string IconAppLogo = "M12,1 L3,5 v6 c0,5.55 3.84,10.74 9,12 c5.16,-1.26 9,-6.45 9,-12 V5 L12,1 z M12,7 a2.5,2.5 0 0,1 2.5,2.5 c0,1.05 -0.65,1.95 -1.57,2.32 L15,16 h-2 l-1.2,-3.5 h-1.6 V16 H8.5 V7 H12 z";
        private const string IconInstall = "M19,9h-4V3H9v6H5l7,7 7,-7zM5,18v2h14v-2H5z";
        private const string IconSign = "M12.65,10C11.83,7.67 9.61,6 7,6c-3.31,0 -6,2.69 -6,6s2.69,6 6,6c2.61,0 4.83,-1.67 5.65,-4H17v4h4v-4h2v-4H12.65zM7,14c-1.1,0 -2,-0.9 -2,-2s0.9,-2 2,-2 2,0.9 2,2 -0.9,2 -2,2z";
        private const string IconTools = "M22.7,19l-9.1,-9.1c0.9,-2.3 0.4,-5 -1.5,-6.9 -2,-2 -5,-2.4 -7.4,-1.3L9,6 6,9 1.6,4.7C0.5,7.1 0.9,10.1 2.9,12.1c1.9,1.9 4.6,2.4 6.9,1.5l9.1,9.1c0.4,0.4 1,0.4 1.4,0l2.4,-2.4c0.4,-0.4 0.4,-1.1 0,-1.3z";
        private const string IconSettings = "M19.14,12.94c0.04,-0.3 0.06,-0.61 0.06,-0.94 0,-0.32 -0.02,-0.64 -0.07,-0.94l2.03,-1.58c0.18,-0.14 0.23,-0.41 0.12,-0.61l-1.92,-3.32c-0.12,-0.22 -0.37,-0.29 -0.59,-0.22l-2.39,0.96c-0.5,-0.38 -1.03,-0.7 -1.62,-0.94L14.4,2.81c-0.04,-0.24 -0.24,-0.41 -0.48,-0.41h-3.84c-0.24,0 -0.43,0.17 -0.47,0.41L9.25,5.35C8.66,5.59 8.12,5.92 7.63,6.29L5.24,5.33c-0.22,-0.08 -0.47,0 -0.59,0.22L2.74,8.87c-0.12,0.21 -0.08,0.47 0.12,0.61l2.03,1.58C4.84,11.36 4.8,11.69 4.8,12s0.02,0.64 0.07,0.94l-2.03,1.58c-0.18,0.14 -0.23,0.41 -0.12,0.61l1.92,3.32c0.12,0.22 0.37,0.29 0.59,0.22l2.39,-0.96c0.5,0.38 1.03,0.7 1.62,0.94l0.36,2.54c0.05,0.24 0.24,0.41 0.48,0.41h3.84c0.24,0 0.44,-0.17 0.47,-0.41l0.36,-2.54c0.59,-0.24 1.13,-0.56 1.62,-0.94l2.39,0.96c0.22,0.08 0.47,0 0.59,-0.22l1.92,-3.32c0.12,-0.22 0.07,-0.47 -0.12,-0.61l-2.01,-1.58zM12,15.6c-1.98,0 -3.6,-1.62 -3.6,-3.6s1.62,-3.6 3.6,-3.6 3.6,1.62 3.6,3.6 -1.62,3.6 -3.6,3.6z";
        private const string IconRefresh = "M17.65,6.35C16.2,4.9 14.21,4 12,4c-4.42,0 -7.99,3.58 -7.99,8s3.57,8 7.99,8c3.73,0 6.84,-2.55 7.73,-6h-2.08c-0.82,2.33 -3.04,4 -5.65,4 -3.31,0 -6,-2.69 -6,-6s2.69,-6 6,-6c1.66,0 3.14,0.69 4.22,1.78L13,11h7V4l-2.35,2.35z";
        private const string IconLink = "M3.9,12c0,-1.71 1.39,-3.1 3.1,-3.1h4V7H7c-2.76,0 -5,2.24 -5,5s2.24,5 5,5h4v-1.9H7c-1.71,0 -3.1,-1.39 -3.1,-3.1zM8,13h8v-2H8v2zm9,-6h-4v1.9h4c1.71,0 3.1,1.39 3.1,3.1s-1.39,3.1 -3.1,3.1h-4V17h4c2.76,0 5,-2.24 5,-5s-2.24,-5 -5,-5z";
        private const string IconCamera = "M12,12m-3.2,0a3.2,3.2 0 1,0 6.4,0a3.2,3.2 0 1,0 -6.4,0 M9,2L7.17,4H4c-1.1,0 -2,0.9 -2,2v12c0,1.1 0.9,2 2,2h16c1.1,0 2,-0.9 2,-2V6c0,-1.1 -0.9,-2 -2,-2h-3.17L15,2H9zm3,15c-2.76,0 -5,-2.24 -5,-5s2.24,-5 5,-5 5,2.24 5,5 -2.24,5 -5,5z";
        private const string IconSettingsSys = "M19.43,12.98c0.04,-0.32 0.07,-0.64 0.07,-0.98s-0.03,-0.66 -0.07,-0.98l2.11,-1.65c0.19,-0.15 0.24,-0.42 0.12,-0.64l-2,-3.46c-0.12,-0.22 -0.39,-0.3 -0.61,-0.22l-2.49,1c-0.52,-0.4 -1.08,-0.73 -1.69,-0.98l-0.38,-2.65C14.46,2.18 14.25,2 14,2h-4c-0.25,0 -0.46,0.18 -0.49,0.42l-0.38,2.65c-0.61,0.25 -1.17,0.59 -1.69,0.98l-2.49,-1c-0.23,-0.09 -0.49,0 -0.61,0.22l-2,3.46c-0.13,0.22 -0.07,0.49 0.12,0.64l2.11,1.65c-0.04,0.32 -0.07,0.65 -0.07,0.98s0.03,0.66 0.07,0.98l-2.11,1.65c-0.19,0.15 -0.24,0.42 -0.12,0.64l2,3.46c0.12,0.22 0.39,0.3 0.61,0.22l2.49,-1c0.52,0.4 1.08,0.73 1.69,0.98l0.38,2.65c0.03,0.24 0.24,0.42 0.49,0.42h4c0.25,0 0.46,-0.18 0.49,-0.42l0.38,-2.65c0.61,-0.25 1.17,-0.59 1.69,-0.98l2.49,1c0.23,0.09 0.49,0 0.61,-0.22l2,-3.46c0.12,-0.22 0.07,-0.49 -0.12,-0.64l-2.11,-1.65zM12,15.5c-1.93,0 -3.5,-1.57 -3.5,-3.5s1.57,-3.5 3.5,-3.5 3.5,1.57 3.5,3.5 -1.57,3.5 -3.5,3.5z";
        private const string IconReboot = "M13,3h-2v10h2V3zM17.83,5.17l-1.42,1.42C17.99,7.86 19,9.81 19,12c0,3.87 -3.13,7 -7,7s-7,-3.13 -7,-7c0,-2.19 1.01,-4.14 2.58,-5.42L6.17,5.17C4.23,6.82 3,9.26 3,12c0,4.97 4.03,9 9,9s9,-4.03 9,-9c0,-2.74 -1.23,-5.18 -3.17,-6.83z";
        private const string IconCloudUpload = "M19.35,10.04C18.67,6.59 15.64,4 12,4 9.11,4 6.6,5.64 5.35,8.04 2.34,8.36 0,10.91 0,14c0,3.31 2.69,6 6,6h13c2.76,0 5,-2.24 5,-5 0,-2.64 -2.05,-4.78 -4.65,-4.96zM14,13v4h-4v-4H7l5,-5 5,5h-3z";
        private const string IconCopy = "M16 1H4c-1.1 0-2 .9-2 2v14h2V3h12V1zm3 4H8c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h11c1.1 0 2-.9 2-2V7c0-1.1-.9-2-2-2zm0 16H8V7h11v14z";
        private const string IconApps = "M4,4h7v7H4V4zM13,4h7v7h-7V4zM4,13h7v7H4V13zM13,13h7v7h-7V13z";
        // Official Telegram paper plane on a 256 x 256 artboard (same geometry as the
        // brand asset: body, folded tail and the notch under the wing).
        private const string IconTelegramPlane = "M57.94 126.648c37.32-16.256 62.2-26.974 74.64-32.152 35.56-14.786 42.94-17.354 47.76-17.441 1.06-.017 3.42.245 4.96 1.49 1.28 1.05 1.64 2.47 1.82 3.467.16.996.38 3.266.2 5.038-1.92 20.24-10.26 69.356-14.5 92.026-1.78 9.592-5.32 12.808-8.74 13.122-7.44.684-13.08-4.912-20.28-9.63-11.26-7.386-17.62-11.982-28.56-19.188-12.64-8.328-4.44-12.906 2.76-20.386 1.88-1.958 34.64-31.748 35.26-34.45.08-.338.16-1.598-.6-2.262-.74-.666-1.84-.438-2.64-.258-1.14.256-19.12 12.152-54 35.686-5.1 3.508-9.72 5.218-13.88 5.128-4.56-.098-13.36-2.584-19.9-4.708-8-2.606-14.38-3.984-13.82-8.41.28-2.304 3.46-4.662 9.52-7.072Z";
        private const string IconTheme = "M12,2C6.48,2 2,6.48 2,12s4.48,10 10,10 10,-4.48 10,-10S17.52,2 12,2zM12,20V4c4.41,0 8,3.59 8,8s-3.59,8 -8,8z";
        private const string IconMinimize = "M5,11 H19 V13 H5 Z";
        private const string IconClose = "M6.4,5 L12,10.6 L17.6,5 L19,6.4 L13.4,12 L19,17.6 L17.6,19 L12,13.4 L6.4,19 L5,17.6 L10.6,12 L5,6.4 Z";
        private const string TelegramUrl = "https://t.me/changan_club_101";

        private readonly string _baseDir;
        private readonly string _toolsDir;
        private readonly string _adbExe;
        private readonly string _jksPath;
        private readonly string _labelCachePath;

        private AppSettings _settings;
        private string _selectedSerial;
        private DeviceProfile _profile;
        private bool _needsPassword;
        private List<string> _selectedApkPaths = new List<string>();
        private string _selectedSignerApkPath;
        private bool _signing;

        private int _currentTabIndex = 0;

        // Header controls
        private TextBlock _titleText;
        private TextBlock _subtitleText;
        private TextBlock _badgeText;
        private Border _telegramBtn;
        private Button _themeBtn;

        // Appearance
        private ComboBox _themeCombo;
        private TextBlock _themeLabel;
        private TextBlock _themeDesc;

        // Diagnostics export
        private Button _diagSaveBtn;
        private CheckBox _diagLogcatCheck;

        // Device Bar
        private ComboBox _deviceCombo;
        private Button _refreshBtn;
        private Button _connectBtn;
        private Ellipse _statusDot;
        private Ellipse _statusAura;
        private TextBlock _statusText;
        private TextBlock _deviceInfoText;

        // Navigation Tabs (4 sleek pill buttons)
        private Border[] _tabBorders;
        private TextBlock[] _tabTexts;
        private WpfPath[] _tabIcons;

        // Content Panels
        private Border _windowShell;
        private Grid _installPanel;
        private Grid _signerPanel;
        private Grid _appsPanel;
        private Grid _toolsPanel;
        private ScrollViewer _settingsPanel;

        // Apps Tab
        private List<InstalledApp> _appsItems = new List<InstalledApp>();
        private List<InstalledApp> _appsAll = new List<InstalledApp>();
        private TextBlock _appsHeaderText;
        private TextBlock _appsCountText;
        private TextBox _appsSearchBox;
        private CheckBox _appsSystemCheck;
        private Button _appsRefreshBtn;
        private TextBlock _appsStatusText;
        private TextBlock _appsSearchPlaceholder;
        private TextBlock _appsEmptyHint;
        private ListBox _appsList;
        private ComboBox _appsSortCombo;
        private string _appsSortTag = "name";
        private System.Windows.Threading.DispatcherTimer _appsFilterTimer;
        private bool _appsLoading;
        private int _labelJob;
        private Dictionary<string, string> _labelCache = new Dictionary<string, string>(StringComparer.Ordinal);
        private readonly HashSet<string> _labelMisses = new HashSet<string>(StringComparer.Ordinal);
        private bool _labelCacheDirty;

        // Install Tab
        private Border _dropZoneBorder;
        private TextBlock _dropTitleText;
        private TextBlock _dropSubtitleText;
        private Button _browseApkBtn;
        private Border _fileSelectedCard;
        private TextBlock _selectedFileName;
        private TextBlock _selectedFileSize;
        
        private Button _clearFilesBtn;
        private CheckBox _optGrantPerms;
        private CheckBox _optReinstall;
        private Button _installBtn;
        private TextBlock _installOutputHeader;
        private Button _copyInstallLogBtn;
        private ScrollViewer _installScroll;
        private TextBlock _installLog;
        private readonly StringBuilder _installLogBuffer = new StringBuilder();

        // Signer Tab
        private Border _signerDropBorder;
        private TextBlock _signerDropTitle;
        private TextBlock _signerDropSubtitle;
        private Button _signerBrowseBtn;
        private Border _signerFileSelectedCard;
        private TextBlock _signerSelectedFileName;
        private TextBlock _signerSelectedFileSize;
        private Button _signerChangeBtn;
        private TextBlock _certLabelText;
        private TextBlock _certSourceText;
        private TextBlock _targetOutputHintText;
        private Button _signStandaloneBtn;
        private TextBlock _signerOutputHeader;
        private Button _copySignerLogBtn;
        private ScrollViewer _signerScroll;
        private TextBlock _signerLog;

        // Tools Tab
        private TextBlock _toolsScreenHeader;
        private TextBlock _screenshotTitleText;
        private TextBlock _screenshotDescText;
        private TextBlock _androidSettingsTitleText;
        private TextBlock _androidSettingsDescText;
        private TextBlock _toolsSystemHeader;
        private Button _rebootHeadunitBtn;
        private Button _rebootRecoveryBtn;
        private Button _clearCachesBtn;
        private Button _restartAdbBtn;
        private TextBlock _toolsStatusText;

        // Settings Tab
        private TextBlock _settingsGeneralHeader;
        private TextBlock _langLabel;
        private TextBlock _langDesc;
        private ComboBox _langCombo;
        private TextBlock _signModeLabel;
        private TextBlock _signModeDesc;
        private ComboBox _signModeCombo;
        private CheckBox _autoOpenCheck;
        private TextBlock _autoOpenDesc;
        private TextBlock _adbPwdLabel;
        private TextBlock _adbPwdDesc;
        private TextBox _adbPwdBox;
        private TextBlock _shotFolderLabel;
        private TextBlock _shotFolderDesc;
        private TextBox _shotFolderBox;
        private Button _shotBrowseBtn;
        private Button _saveSettingsBtn;
        private Button _resetSettingsBtn;
        private Button _clearLogsBtn;
        private TextBlock _settingsStatusText;
        private TextBlock _diagnosticsHeader;
        private TextBlock _diagAdbText;
        private TextBlock _diagCertText;
        private TextBlock _guideHeader;
        private TextBlock _guideBody;

        private static readonly Dictionary<string, SolidColorBrush> _brushCache = new Dictionary<string, SolidColorBrush>(StringComparer.OrdinalIgnoreCase);

        private static SolidColorBrush BrushHex(string hex)
        {
            string resolved = Theme.Resolve(hex);
            SolidColorBrush b;
            if (!_brushCache.TryGetValue(resolved, out b))
            {
                b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(resolved));
                b.Freeze();
                _brushCache[resolved] = b;
            }
            return b;
        }

        public MainWindow()
        {
            _baseDir = FindBaseDir();
            _toolsDir = Path.Combine(_baseDir, "tools");
            _adbExe = Path.Combine(_toolsDir, "adb.exe");
            _jksPath = Path.Combine(_baseDir, "cert.jks");
            _labelCachePath = Path.Combine(_baseDir, "app_labels.txt");
            _settings = AppSettings.Load(_baseDir);
            _labelCache = AppCatalog.LoadLabelCache(_labelCachePath);

            Title = "Changan App Installer";
            Width = 980;
            Height = 720;
            MinWidth = 880;
            MinHeight = 640;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowStyle = WindowStyle.None;
            FontSize = Theme.Type.Body;
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;
            PreviewKeyDown += OnWindowPreviewKeyDown;

            Theme.InitFonts(_baseDir);
            // Must follow InitFonts: the inherited body face has to be the bundled Geist.
            FontFamily = new FontFamily(Theme.BodyFont);
            Theme.Apply(_settings.Theme, _settings.Accent);
            Background = BrushHex("Bg");

            // A real (opaque) HWND keeps ClearType and per-monitor DPI scaling intact;
            // WindowChrome restores resize edges without a native caption bar.
            WindowChrome.SetWindowChrome(this, new WindowChrome
            {
                CaptionHeight = 0,
                ResizeBorderThickness = new Thickness(6),
                GlassFrameThickness = new Thickness(0),
                CornerRadius = new CornerRadius(0),
                UseAeroCaptionButtons = false
            });
            StateChanged += (s, e) => UpdateMaximizedInset();

            TextOptions.SetTextRenderingMode(this, TextRenderingMode.ClearType);
            RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.HighQuality);
            ApplyTextRendering();
            SizeChanged += (s, e) => ApplyTextRendering();

            string icoPath = Path.Combine(_baseDir, "app.ico");
            if (File.Exists(icoPath))
            {
                try { Icon = new BitmapImage(new Uri(icoPath, UriKind.Absolute)); } catch {}
            }
            else
            {
                string pngPath = Path.Combine(_baseDir, "logo.png");
                if (File.Exists(pngPath))
                {
                    try { Icon = new BitmapImage(new Uri(pngPath, UriKind.Absolute)); } catch {}
                }
            }

            BuildUi();
            ApplyLocalization();   // already ends with StyleTypography()
            UpdateDiagnostics();

            Loaded += (s,e)=>StartIntro();
            Loaded += async (s,e)=>await StartupUpdates();
            Loaded += async (s, e) => await RefreshDevicesAsync();
            // Templates (list rows, combo items) are realised after layout; normalise them too.
            Loaded += (s, e) => StyleTypography();
            Closing += (s, e) =>
            {
                if(starting){e.Cancel=true;return;}
                SaveLabelCacheIfDirty();
                if (_appsFilterTimer != null) _appsFilterTimer.Stop();
            };
        }

        internal static string FindBaseDir()
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            if (File.Exists(Path.Combine(exeDir, "cert.jks")) || Directory.Exists(Path.Combine(exeDir, "tools")))
                return exeDir;
            string cwd = Directory.GetCurrentDirectory();
            if (File.Exists(Path.Combine(cwd, "cert.jks")) || Directory.Exists(Path.Combine(cwd, "tools")))
                return cwd;
            return exeDir;
        }

        private string T(string key)
        {
            return Localization.T(_settings.Language, key);
        }

        // ============================================================ UI BUILD

        private void BuildUi()
        {
            var outer = new Border
            {
                Background = BrushHex("Bg"),
                BorderBrush = BrushHex("WindowBorder"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(0)
            };
            _windowShell = outer;

            var mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(56) });  // 0. Titlebar
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });     // 1. Device bar
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });     // 2. Navigation Tabs
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // 3. Content Area
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });     // 4. Footer

            // 1. Sleek Modern Title Bar
            var titleBar = new Border
            {
                Background = BrushHex("#101220"),
                CornerRadius = new CornerRadius(0),
                Padding = new Thickness(20, 0, 16, 0),
                BorderBrush = BrushHex("#1E2338"),
                BorderThickness = new Thickness(0, 0, 0, 1)
            };
            titleBar.MouseLeftButtonDown += (s, e) => { if (e.LeftButton == MouseButtonState.Pressed) DragMove(); };

            var tbGrid = new Grid();
            tbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var titleLeft = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            var logoPath=Path.Combine(_baseDir,"logo.png");
            if (File.Exists(logoPath))
            {
                try
                {
                    var logo=new Border { Width=30,Height=30, Margin=new Thickness(0,0,12,0),
                        Background=BrushHex("Accent"),OpacityMask=new ImageBrush(new BitmapImage(new Uri(logoPath,UriKind.Absolute))) };
                    var picture = new DrawingVisual();
                    using (var dc = picture.RenderOpen())
                    {
                        dc.PushOpacityMask(logo.OpacityMask);
                        dc.DrawRectangle(BrushHex("Accent"), null, new Rect(0,0,64,64));
                        dc.Pop();
                    }
                    var image = new RenderTargetBitmap(64,64,96,96,PixelFormats.Pbgra32);
                    image.Render(picture);
                    image.Freeze();
                    Icon = image;
                    titleLeft.Children.Add(logo);
                }
                catch (IOException) { }
            }
            var titleTexts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            var titleRow = new StackPanel { Orientation = Orientation.Horizontal };
            _titleText = new TextBlock
            {
                FontSize = Theme.Type.Display,
                FontWeight = FontWeights.Bold,
                Foreground = BrushHex("#F1F5F9"),
                FontFamily = new FontFamily(Theme.DisplayFont)
            };
            _badgeText = new TextBlock
            {
                FontSize = Theme.Type.Micro,
                FontWeight = FontWeights.Bold,
                Foreground = BrushHex("#38BDF8"),
                VerticalAlignment = VerticalAlignment.Center
            };
            var badgeBorder = new Border
            {
                Background = BrushHex("#0E2238"),
                BorderBrush = BrushHex("#0284C7"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2),
                Padding = new Thickness(8, 2, 8, 2),
                Margin = new Thickness(10, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Child = _badgeText
            };
            titleRow.Children.Add(_titleText);
            titleRow.Children.Add(badgeBorder);
            titleRow.Children.Add(new Border { Child=BrandMark(), Margin=new Thickness(18,0,0,0), BorderBrush=BrushHex("BorderStrong"), BorderThickness=new Thickness(1,0,0,0), Padding=new Thickness(16,0,0,0) });
            titleTexts.Children.Add(titleRow);

            _subtitleText = new TextBlock
            {
                FontSize = Theme.Type.Micro,
                Foreground = BrushHex("#7A82A0"),
                Margin = new Thickness(0, 2, 0, 0),
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            titleTexts.Children.Add(_subtitleText);
            titleLeft.Children.Add(titleTexts);
            Grid.SetColumn(titleLeft, 0);
            tbGrid.Children.Add(titleLeft);

            // Chrome Window Buttons
            var winBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            _themeBtn = new Button
            {
                Width = 34,
                Height = 30,
                Margin = new Thickness(3, 0, 3, 0),
                Cursor = Cursors.Hand,
                ToolTip = T("ThemeToggle"),
                Style = DarkTheme.CreateWindowControlButtonStyle("#1E2438", 2),
                Content = MakeVectorPath(IconTheme, BrushHex("#94A3B8"), 15, 15)
            };
            _themeBtn.Click += (s, e) => { if (!_connecting) ToggleTheme(); };
            winBtns.Children.Add(_themeBtn);
            var minBtn = MakeWindowControlBtn(IconMinimize, "#94A3B8", "#1E2438");
            minBtn.Click += (s, e) => WindowState = WindowState.Minimized;
            var closeBtn = MakeWindowControlBtn(IconClose, "#EF4444", "#371B24");
            closeBtn.Click += (s, e) => Close();
            winBtns.Children.Add(minBtn);
            winBtns.Children.Add(closeBtn);
            Grid.SetColumn(winBtns, 1);
            tbGrid.Children.Add(winBtns);

            titleBar.Child = tbGrid;
            Grid.SetRow(titleBar, 0);
            mainGrid.Children.Add(titleBar);

            _deviceCombo = new ComboBox
            {
                MinHeight = Theme.Layout.ControlHeight,
                FontSize = Theme.Type.Body,
                VerticalContentAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            };
            _deviceCombo.SelectionChanged += (s,e) => { if (!_connecting && !_isInstalling && _deviceCombo.SelectedItem != null) { _selectedSerial = null; _profile = null; UpdateCar(); _statusText.Text = T("ConnectHint"); _deviceInfoText.Text = ""; _statusDot.Fill = _statusAura.Fill = BrushHex("#EF4444"); UpdateInstallButton(); } };
            Grid.SetColumn(_deviceCombo, 0);

            _refreshBtn = MakeIconButton(IconRefresh, "", 12, 6);
            _refreshBtn.MinHeight = Theme.Layout.ControlHeight;
            _refreshBtn.Margin = new Thickness(0, 0, 8, 0);
            _refreshBtn.Click += async (s, e) => await RefreshDevicesAsync();
            Grid.SetColumn(_refreshBtn, 1);

            _connectBtn = MakePrimaryIconButton(IconLink, "", 14, 6);
            _connectBtn.MinHeight = Theme.Layout.ControlHeight;
            _connectBtn.Margin = new Thickness(0, 0, 16, 0);
            _connectBtn.Click += async (s, e) => await ConnectSelectedDeviceAsync();
            Grid.SetColumn(_connectBtn, 2);

            var statusStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            var statusTop = new StackPanel { Orientation = Orientation.Horizontal };

            var dotGrid = new Grid { Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
            _statusAura = new Ellipse { Width = 15, Height = 15, Fill = BrushHex("#10B981"), Opacity = 0.25 };
            _statusDot = new Ellipse { Width = 8, Height = 8, Fill = BrushHex("#EF4444") };
            dotGrid.Children.Add(_statusAura);
            dotGrid.Children.Add(_statusDot);
            statusTop.Children.Add(dotGrid);

            _statusText = new TextBlock { FontSize = Theme.Type.Body, FontWeight = FontWeights.SemiBold, Foreground = BrushHex("#F1F5F9"), TextTrimming = TextTrimming.CharacterEllipsis };
            statusTop.Children.Add(_statusText);

            _deviceInfoText = new TextBlock
            {
                FontSize = Theme.Type.Small,
                Foreground = BrushHex("#8892B0"),
                Margin = new Thickness(23, 2, 0, 0),
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            statusStack.Children.Add(statusTop);
            statusStack.Children.Add(_deviceInfoText);
            _statusStack=statusStack;

            // 3. Modern Segmented Tab Bar
            var tabBar = new Border
            {
                Background = BrushHex("#0E101D"),
                Padding = new Thickness(20, 10, 20, 8)
            };
            var tabCapsule = new Border
            {
                Background = BrushHex("#141728"),
                BorderBrush = BrushHex("#222842"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(3),
                Padding = new Thickness(4),
                HorizontalAlignment = HorizontalAlignment.Left
            };
            var tabStack = new StackPanel { Orientation = Orientation.Horizontal };

            _tabBorders = new Border[5];
            _tabTexts = new TextBlock[5];
            _tabIcons = new WpfPath[5];

            string[] tabIconGeoms = { IconInstall, IconSign, IconApps, IconTools, IconSettings };
            for (int i = 0; i < 5; i++)
            {
                int tabIdx = i;
                var pill = new Border
                {
                    Background = Brushes.Transparent,
                    BorderBrush = (i == 0) ? BrushHex("#60A5FA") : Brushes.Transparent,
                    BorderThickness = new Thickness(0,0,0,3),
                    CornerRadius = new CornerRadius(0),
                    Padding = new Thickness(12, 9, 14, 10),
                    Margin = new Thickness(0, 0, 4, 0),
                    Cursor = Cursors.Hand,
                    Focusable = true,
                    FocusVisualStyle = MakeFocusRingStyle(),
                    ToolTip = "Ctrl+" + (i + 1)
                };
                var pillStack = new StackPanel { Orientation = Orientation.Horizontal };
                var icon = MakeVectorPath(tabIconGeoms[i], (i == 0) ? BrushHex("Accent") : BrushHex("#94A3B8"), 14, 14);
                icon.Margin = new Thickness(0, 0, 8, 0);
                var text = new TextBlock
                {
                    FontSize = Theme.Type.Body,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = (i == 0) ? BrushHex("Accent") : BrushHex("#94A3B8")
                };
                pillStack.Children.Add(icon);
                pillStack.Children.Add(text);
                pill.Child = pillStack;

                pill.MouseEnter += (s, e) =>
                {
                    if (_currentTabIndex != tabIdx)
                    {
                        pill.Background = BrushHex("#1E233C");
                        pill.BorderBrush = BrushHex("#2D3658");
                    }
                };
                pill.MouseLeave += (s, e) =>
                {
                    if (_currentTabIndex != tabIdx)
                    {
                        pill.Background = Brushes.Transparent;
                        pill.BorderBrush = Brushes.Transparent;
                    }
                };
                pill.MouseLeftButtonUp += (s, e) => SwitchTab(tabIdx);
                pill.PreviewKeyDown += (s, e) =>
                {
                    if (e.Key == Key.Enter || e.Key == Key.Space)
                    {
                        SwitchTab(tabIdx);
                        e.Handled = true;
                    }
                };

                _tabBorders[i] = pill;
                _tabTexts[i] = text;
                _tabIcons[i] = icon;
                tabStack.Children.Add(pill);
            }
            tabCapsule.Child = tabStack;
            tabCapsule.Background=BrushHex("Sunken"); tabCapsule.BorderThickness=new Thickness(0); tabCapsule.Padding=new Thickness(0);
            tabBar.Child = tabCapsule;
            Grid.SetRow(tabBar, 2);
            mainGrid.Children.Add(tabBar);

            // 4. Content Area
            var contentHost = new Grid { Margin = new Thickness(20, 8, 20, 8) };
            _installPanel = BuildInstallPanel();
            _signerPanel = BuildSignerPanel();
            _appsPanel = DeviceLayout(BuildAppsPanel());
            _toolsPanel = DeviceLayout(BuildToolsPanel());
            _settingsPanel = BuildSettingsPanel();

            _signerPanel.Visibility = Visibility.Collapsed;
            _appsPanel.Visibility = Visibility.Collapsed;
            _toolsPanel.Visibility = Visibility.Collapsed;
            _settingsPanel.Visibility = Visibility.Collapsed;

            contentHost.Children.Add(_installPanel);
            contentHost.Children.Add(_signerPanel);
            contentHost.Children.Add(_appsPanel);
            contentHost.Children.Add(_toolsPanel);
            contentHost.Children.Add(_settingsPanel);
            Grid.SetRow(contentHost, 3);
            mainGrid.Children.Add(contentHost);

            // 5. Footer: Telegram channel link (bottom left)
            var footer = new Border
            {
                Padding = new Thickness(20, 0, 20, 10),
                Background = Brushes.Transparent
            };
            Brush tgBadge = MakeTelegramBadgeBrush(false);
            Brush tgBadgeHover = MakeTelegramBadgeBrush(true);
            _telegramBtn = new Border
            {
                Width = 26,
                Height = 26,
                CornerRadius = new CornerRadius(13),
                Background = tgBadge,
                Cursor = Cursors.Hand,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                ToolTip = T("TelegramChannel"),
                Child = MakeTelegramGlyph(26)
            };
            _telegramBtn.MouseEnter += (s, e) => _telegramBtn.Background = tgBadgeHover;
            _telegramBtn.MouseLeave += (s, e) => _telegramBtn.Background = tgBadge;
            _telegramBtn.MouseLeftButtonUp += (s, e) => OpenTelegramChannel();

            var footerGrid = new Grid();
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            footerGrid.Children.Add(_telegramBtn);
            var signature = new TextBlock { Text="735", FontFamily=new FontFamily(Theme.MonoFont), FontSize=Theme.Type.Eyebrow, Foreground=BrushHex("TextSecondary"), VerticalAlignment=VerticalAlignment.Center };
            Grid.SetColumn(signature, 1);
            footerGrid.Children.Add(signature);
            footer.Child = footerGrid;
            Grid.SetRow(footer, 4);
            mainGrid.Children.Add(footer);

            outer.Child = mainGrid;
            Content = outer;
            UpdateMaximizedInset();
        }

        private Grid BuildSignerPanel()
        {
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            _signerDropBorder = new Border
            {
                Background = BrushHex("#131626"),
                BorderBrush = BrushHex("#272E4C"),
                BorderThickness = new Thickness(Theme.Layout.Hairline),
                CornerRadius = new CornerRadius(Theme.Layout.CardRadius),
                Padding = new Thickness(Theme.Layout.CardPadX, 16, Theme.Layout.CardPadX, 16),
                AllowDrop = true
            };
            _signerDropBorder.DragOver += (s, e) =>
            {
                e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
                _signerDropBorder.BorderBrush = BrushHex("#38BDF8");
                e.Handled = true;
            };
            _signerDropBorder.DragLeave += (s, e) => { _signerDropBorder.BorderBrush = BrushHex("#272E4C"); };
            _signerDropBorder.Drop += OnSignerApkDrop;

            var dzGrid = new Grid();
            dzGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            dzGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var dzStack = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
            var signIcon = MakeVectorPath(IconSign, BrushHex("#38BDF8"), 40, 40);
            signIcon.HorizontalAlignment = HorizontalAlignment.Center;
            signIcon.Margin = new Thickness(0, 0, 0, 10);
            _signerDropTitle = new TextBlock
            {
                FontSize = Theme.Type.CardTitle,
                FontWeight = FontWeights.Bold,
                Foreground = BrushHex("#F1F5F9"),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };
            _signerDropSubtitle = new TextBlock
            {
                FontSize = Theme.Type.Small,
                Foreground = BrushHex("#8892B0"),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = Theme.Type.LineSmall,
                Margin = new Thickness(0, 4, 0, 14)
            };
            _signerBrowseBtn = MakePrimaryIconButton(IconSign, "", 18, 8);
            _signerBrowseBtn.HorizontalAlignment = HorizontalAlignment.Center;
            _signerBrowseBtn.Click += (s, e) => BrowseSignerApk();

            dzStack.Children.Add(signIcon);
            dzStack.Children.Add(_signerDropTitle);
            dzStack.Children.Add(_signerDropSubtitle);
            dzStack.Children.Add(_signerBrowseBtn);

            _signerFileSelectedCard = new Border
            {
                Visibility = Visibility.Collapsed,
                Background = BrushHex("#171B30"),
                BorderBrush = BrushHex("#2D3658"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(3),
                Padding = new Thickness(16, 12, 16, 12),
                Margin = new Thickness(0, 16, 0, 0)
            };
            var selGrid = new Grid();
            selGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            selGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var selStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            _signerSelectedFileName = new TextBlock
            {
                FontSize = Theme.Type.Lead,
                FontWeight = FontWeights.SemiBold,
                Foreground = BrushHex("#4ADE80"),
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            _signerSelectedFileSize = new TextBlock { FontSize = Theme.Type.Small, Foreground = BrushHex("#8892B0"), Margin = new Thickness(0, 3, 0, 0) };
            selStack.Children.Add(_signerSelectedFileName);
            selStack.Children.Add(_signerSelectedFileSize);
            Grid.SetColumn(selStack, 0);

            _signerChangeBtn = MakeSecondaryButton("", 14, 7);
            _signerChangeBtn.Click += (s, e) => BrowseSignerApk();
            Grid.SetColumn(_signerChangeBtn, 1);

            selGrid.Children.Add(selStack);
            selGrid.Children.Add(_signerChangeBtn);
            _signerFileSelectedCard.Child = selGrid;

            Grid.SetRow(dzStack, 0);
            dzGrid.Children.Add(dzStack);
            Grid.SetRow(_signerFileSelectedCard, 1);
            dzGrid.Children.Add(_signerFileSelectedCard);
            _signerDropBorder.Child = dzGrid;
            Grid.SetRow(_signerDropBorder, 0);
            grid.Children.Add(_signerDropBorder);

            // Certificate Info + Action Button
            var infoCard = new Border
            {
                Background = BrushHex("#131627"),
                BorderBrush = BrushHex("#20253E"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(3),
                Padding = new Thickness(16, 12, 16, 12),
                Margin = new Thickness(0, 12, 0, 12)
            };
            var infoGrid = new Grid();
            infoGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            infoGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var certStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            var certTop = new StackPanel { Orientation = Orientation.Horizontal };
            _certLabelText = new TextBlock { FontSize = Theme.Type.Eyebrow, FontWeight = FontWeights.Bold, Foreground = BrushHex("#8892B0"), Margin = new Thickness(0, 0, 6, 0) };
            _certSourceText = new TextBlock { FontSize = Theme.Type.Small, FontWeight = FontWeights.SemiBold, Foreground = BrushHex("#4ADE80") };
            certTop.Children.Add(_certLabelText);
            certTop.Children.Add(_certSourceText);
            _targetOutputHintText = new TextBlock
            {
                FontSize = Theme.Type.Small,
                Foreground = BrushHex("#7A82A0"),
                Margin = new Thickness(0, 3, 0, 0),
                TextWrapping = TextWrapping.Wrap,
                LineHeight = Theme.Type.LineSmall
            };
            certStack.Children.Add(certTop);
            certStack.Children.Add(_targetOutputHintText);
            Grid.SetColumn(certStack, 0);

            _signStandaloneBtn = MakePrimaryIconButton(IconSign, "", 22, 10);
            _signStandaloneBtn.IsEnabled = false;
            _signStandaloneBtn.Click += async (s, e) => await OnSignStandaloneApkAsync();
            Grid.SetColumn(_signStandaloneBtn, 1);

            infoGrid.Children.Add(certStack);
            infoGrid.Children.Add(_signStandaloneBtn);
            infoCard.Child = infoGrid;
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(316) });
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.RowDefinitions[0].Height=new GridLength(2,GridUnitType.Star);
            grid.RowDefinitions[0].MinHeight=300;
            Grid.SetColumn(_signerDropBorder,1);
            _signerDropBorder.Margin=new Thickness(0,0,0,12);
            dzGrid.VerticalAlignment=VerticalAlignment.Center;
            infoCard.Margin=new Thickness(0,0,12,12);
            infoGrid.ColumnDefinitions.Clear();
            infoGrid.RowDefinitions.Add(new RowDefinition());
            infoGrid.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
            infoGrid.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
            var stamp=new StackPanel {VerticalAlignment=VerticalAlignment.Center};
            var glyph=MakeVectorPath(IconSign,BrushHex("Accent"),54,54);
            glyph.HorizontalAlignment=HorizontalAlignment.Center;
            stamp.Children.Add(glyph);
            stamp.Children.Add(new TextBlock{Text="APK · v2", FontFamily=new FontFamily(Theme.MonoFont),
                Foreground=BrushHex("TextSecondary"),HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,10,0,0)});
            infoGrid.Children.Add(stamp);
            certTop.Orientation=Orientation.Horizontal;
            certTop.VerticalAlignment=VerticalAlignment.Center;
            _certLabelText.VerticalAlignment=VerticalAlignment.Center;
            _certSourceText.VerticalAlignment=VerticalAlignment.Center;
            _certSourceText.Margin=new Thickness(4,0,0,0);
            certStack.Children.Insert(1,new TextBlock { Text="Changan Automobile · WTCL SCM",
                FontSize=Theme.Type.Small,Foreground=BrushHex("TextSecondary"), Margin=new Thickness(0,4,0,8), TextWrapping=TextWrapping.Wrap });
            _certSourceText.TextWrapping=TextWrapping.Wrap;
            certStack.Margin=new Thickness(0,8,0,14);
            Grid.SetRow(certStack,1);Grid.SetColumn(_signStandaloneBtn,0);Grid.SetRow(_signStandaloneBtn,2);
            _signStandaloneBtn.HorizontalAlignment=HorizontalAlignment.Stretch;
            Grid.SetRow(infoCard,0);
            grid.Children.Add(infoCard);

            var logBox = MakeTerminalBox(out _signerOutputHeader, out _copySignerLogBtn, out _signerScroll, out _signerLog);
            _copySignerLogBtn.Click += (s, e) => CopyToClipboard(_signerLog.Text, _copySignerLogBtn);
            Grid.SetRow(logBox, 2); Grid.SetColumnSpan(logBox,2);
            grid.Children.Add(logBox);

            return grid;
        }

        private const string AppRowTemplateXaml = @"
<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
    <!-- The row itself is transparent: the ListBoxItem frame underneath paints the card,
         so hover and selected fills stay visible instead of being covered. -->
    <Border Background='Transparent' Padding='12,9,14,9'>
        <Grid>
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width='Auto'/>
                <ColumnDefinition Width='*'/>
                <ColumnDefinition Width='Auto'/>
            </Grid.ColumnDefinitions>
            <Border Width='30' Height='30' CornerRadius='3' Background='#1B2540' Margin='0,0,12,0'
                    VerticalAlignment='Center'>
                <Path Data='M4,4h7v7H4V4zM13,4h7v7h-7V4zM4,13h7v7H4V13zM13,13h7v7h-7V13z'
                      Fill='#38BDF8' Stretch='Uniform' Width='14' Height='14'
                      HorizontalAlignment='Center' VerticalAlignment='Center'/>
            </Border>
            <StackPanel Grid.Column='1' VerticalAlignment='Center' Margin='0,0,8,0'>
                <TextBlock Text='{Binding Name}' FontSize='13' FontWeight='SemiBold' Foreground='#F1F5F9'
                           TextTrimming='CharacterEllipsis'/>
                <TextBlock Text='{Binding Package}'                 FontFamily='{MONO}' FontSize='12'
                           Foreground='#7A82A0' Margin='0,2,0,0' TextTrimming='CharacterEllipsis'/>
            </StackPanel>
            <Border Grid.Column='2' Background='#1B2138' BorderBrush='#2A3250' BorderThickness='1'
                    CornerRadius='2' Padding='6,2' VerticalAlignment='Center'
                    Visibility='{Binding BadgeVisibility}'>
                <TextBlock Text='{Binding Badge}' FontSize='10' FontWeight='Bold' Foreground='#94A3B8'/>
            </Border>
        </Grid>
    </Border>
</DataTemplate>";

        private const string AppRowStyleXaml = @"
<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='ListBoxItem'>
    <Setter Property='HorizontalContentAlignment' Value='Stretch'/>
    <Setter Property='Padding' Value='0'/>
    <Setter Property='Margin' Value='0,0,8,6'/>
    <Setter Property='Background' Value='Transparent'/>
    <Setter Property='FocusVisualStyle'>
        <Setter.Value>
            <Style TargetType='Control'>
                <Setter Property='Control.Template'>
                    <Setter.Value>
                        <ControlTemplate>
                            <Rectangle Margin='-2' Stroke='#38BDF8' StrokeThickness='1' StrokeDashArray='2 2' RadiusX='3' RadiusY='3' SnapsToDevicePixels='True'/>
                        </ControlTemplate>
                    </Setter.Value>
                </Setter>
            </Style>
        </Setter.Value>
    </Setter>
    <Setter Property='Template'>
        <Setter.Value>
            <ControlTemplate TargetType='ListBoxItem'>
                <Border x:Name='bd' Background='#141728' BorderBrush='#232A45'
                        BorderThickness='1' CornerRadius='3' SnapsToDevicePixels='True'>
                    <ContentPresenter/>
                </Border>
                <ControlTemplate.Triggers>
                    <Trigger Property='IsMouseOver' Value='True'>
                        <Setter TargetName='bd' Property='Background' Value='#1B2238'/>
                        <Setter TargetName='bd' Property='BorderBrush' Value='#2D3658'/>
                    </Trigger>
                    <Trigger Property='IsSelected' Value='True'>
                        <Setter TargetName='bd' Property='Background' Value='#1E2A4A'/>
                        <Setter TargetName='bd' Property='BorderBrush' Value='#38BDF8'/>
                    </Trigger>
                    <MultiTrigger>
                        <MultiTrigger.Conditions>
                            <Condition Property='IsSelected' Value='True'/>
                            <Condition Property='IsMouseOver' Value='True'/>
                        </MultiTrigger.Conditions>
                        <Setter TargetName='bd' Property='Background' Value='#1E2A4A'/>
                        <Setter TargetName='bd' Property='BorderBrush' Value='#38BDF8'/>
                    </MultiTrigger>
                </ControlTemplate.Triggers>
            </ControlTemplate>
        </Setter.Value>
    </Setter>
</Style>";

        private Grid BuildAppsPanel()
        {
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var toolbar = new Border
            {
                Background = BrushHex("#131627"),
                BorderBrush = BrushHex("#20253E"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(18, 12, 18, 12),
                Margin = new Thickness(0, 0, 0, 12)
            };
            var tbGrid = new Grid();
            tbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            tbGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            tbGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var titles = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            _appsHeaderText = new TextBlock { FontSize = Theme.Type.Eyebrow, FontWeight = FontWeights.Bold, Foreground = BrushHex("#38BDF8") };
            _appsCountText = new TextBlock { FontSize = Theme.Type.Micro, Foreground = BrushHex("#7A82A0"), Margin = new Thickness(0, 3, 0, 0) };
            titles.Children.Add(_appsHeaderText);
            titles.Children.Add(_appsCountText);
            Grid.SetColumn(titles, 0);

            _appsRefreshBtn = MakeSecondaryIconButton(IconRefresh, "", 14, 7);
            _appsRefreshBtn.Click += async (s, e) => await LoadAppsAsync();
            _appsRefreshBtn.HorizontalAlignment = HorizontalAlignment.Right;
            _appsRefreshBtn.VerticalAlignment = VerticalAlignment.Top;
            Grid.SetColumn(_appsRefreshBtn, 1);

            // Filters live on their own row: the old single-row toolbar clipped in Russian
            // and at the 880px minimum width.
            var filterRow = new Grid { Margin = new Thickness(0, 10, 0, 0) };
            filterRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            filterRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            filterRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var searchHost = new Grid { MinHeight = 32, Margin = new Thickness(0, 0, 10, 0) };
            _appsSearchBox = new TextBox { FontSize = Theme.Type.Body, VerticalContentAlignment = VerticalAlignment.Center };
            _appsSearchBox.TextChanged += (s, e) =>
            {
                _appsSearchPlaceholder.Visibility = string.IsNullOrEmpty(_appsSearchBox.Text) ? Visibility.Visible : Visibility.Collapsed;
                ScheduleAppsFilter();
            };
            _appsSearchPlaceholder = new TextBlock
            {
                Text = "",
                FontSize = Theme.Type.Body,
                Foreground = BrushHex("#5B6483"),
                // 1 px border + 10 px text-box padding: typed text starts at 11 DIPs.
                Margin = new Thickness(11, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false
            };
            searchHost.Children.Add(_appsSearchBox);
            searchHost.Children.Add(_appsSearchPlaceholder);
            Grid.SetColumn(searchHost, 0);

            _appsSortCombo = new ComboBox
            {
                MinWidth = 176,
                MinHeight = 32,
                FontSize = Theme.Type.Body,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 14, 0),
                ToolTip = T("AppsSortLabel")
            };
            string[] sortTags = { "name", "package", "system" };
            foreach (string tag in sortTags)
            {
                var sortItem = new ComboBoxItem { Tag = tag, Content = AppsSortLabel(tag) };
                if (tag == _appsSortTag) sortItem.IsSelected = true;
                _appsSortCombo.Items.Add(sortItem);
            }
            _appsSortCombo.SelectionChanged += (s, e) =>
            {
                var selected = _appsSortCombo.SelectedItem as ComboBoxItem;
                if (selected != null && selected.Tag is string) _appsSortTag = (string)selected.Tag;
                ApplyAppsFilter();
            };
            Grid.SetColumn(_appsSortCombo, 1);

            _appsSystemCheck = new CheckBox
            {
                IsChecked = false,
                VerticalAlignment = VerticalAlignment.Center
            };
            _appsSystemCheck.Checked += async (s, e) => { if (!_appsLoading) await LoadAppsAsync(); };
            _appsSystemCheck.Unchecked += async (s, e) => { if (!_appsLoading) await LoadAppsAsync(); };
            Grid.SetColumn(_appsSystemCheck, 2);

            filterRow.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
            filterRow.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
            Grid.SetColumnSpan(searchHost,3);
            searchHost.Margin=new Thickness(0,0,0,8);
            Grid.SetRow(_appsSortCombo,1); Grid.SetColumn(_appsSortCombo,0);
            _appsSortCombo.HorizontalAlignment=HorizontalAlignment.Left;
            Grid.SetRow(_appsSystemCheck,1);
            filterRow.Children.Add(searchHost);
            filterRow.Children.Add(_appsSortCombo);
            filterRow.Children.Add(_appsSystemCheck);

            tbGrid.Children.Add(titles);
            tbGrid.Children.Add(_appsRefreshBtn);
            Grid.SetRow(filterRow, 1);
            Grid.SetColumnSpan(filterRow, 2);
            tbGrid.Children.Add(filterRow);
            toolbar.Child = tbGrid;
            Grid.SetRow(toolbar, 0);
            grid.Children.Add(toolbar);

            _appsList = new ListBox
            {
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(0),
                ItemsSource = _appsItems,
                ItemContainerStyle = (Style)LoadXamlObject(AppRowStyleXaml),
                ItemTemplate = (DataTemplate)LoadXamlObject(AppRowTemplateXaml.Replace("{MONO}", Theme.MonoFont))
            };
            _appsList.ContextMenu = BuildAppsContextMenu();
            _appsList.PreviewMouseRightButtonDown += (s, e) =>
            {
                var row = ItemsControl.ContainerFromElement(_appsList, e.OriginalSource as DependencyObject) as ListBoxItem;
                if (row != null) row.IsSelected = true;
                else _appsList.SelectedItem = null;
            };
            _appsList.MouseDoubleClick += async (s, e) => await LaunchSelectedAppAsync();
            ScrollViewer.SetHorizontalScrollBarVisibility(_appsList, ScrollBarVisibility.Disabled);
            VirtualizingStackPanel.SetIsVirtualizing(_appsList, true);
            VirtualizingStackPanel.SetVirtualizationMode(_appsList, VirtualizationMode.Recycling);
            ScrollViewer.SetCanContentScroll(_appsList, true);
            Grid.SetRow(_appsList, 1);
            var appFrame=Surface(_appsList); appFrame.Padding=new Thickness(5);
            Grid.SetRow(appFrame,1);grid.Children.Add(appFrame);

            _appsEmptyHint = new TextBlock
            {
                FontSize = Theme.Type.Small,
                Foreground = BrushHex("#5B6483"),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                MaxWidth = 420,
                LineHeight = Theme.Type.LineSmall,
                Visibility = Visibility.Collapsed
            };
            Grid.SetRow(_appsEmptyHint, 1);
            grid.Children.Add(_appsEmptyHint);

            _appsStatusText = new TextBlock
            {
                FontSize = Theme.Type.Small,
                Foreground = BrushHex("#7A82A0"),
                Margin = new Thickness(2, 8, 0, 0),
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            Grid.SetRow(_appsStatusText, 2);
            grid.Children.Add(_appsStatusText);

            return grid;
        }

        private static object LoadXamlObject(string xaml)
        {
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(Theme.ApplyXaml(xaml))))
            {
                return XamlReader.Load(stream);
            }
        }

        private Grid BuildToolsPanel()
        {
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // Screen & Display Cards
            var screenCard = new Border
            {
                Background = BrushHex("#131627"),
                BorderBrush = BrushHex("#20253E"),
                BorderThickness = new Thickness(Theme.Layout.Hairline),
                CornerRadius = new CornerRadius(Theme.Layout.CardRadius),
                Padding = new Thickness(Theme.Layout.CardPadX, Theme.Layout.CardPadY, Theme.Layout.CardPadX, 16),
                Margin = new Thickness(0, 0, 0, 12)
            };
            var screenStack = new StackPanel();
            _toolsScreenHeader = new TextBlock { FontSize = Theme.Type.Eyebrow, FontWeight = FontWeights.Bold, Foreground = BrushHex("#38BDF8"), Margin = new Thickness(0, 0, 0, 12) };
            screenStack.Children.Add(_toolsScreenHeader);

            var actionGrid = new Grid();
            actionGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            actionGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            actionGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var c1 = MakeInteractiveToolCard(IconCamera, out _screenshotTitleText, out _screenshotDescText, async () => await OnTakeScreenshotAsync());
            Grid.SetColumn(c1, 0);
            var c2 = MakeInteractiveToolCard(IconSettingsSys, out _androidSettingsTitleText, out _androidSettingsDescText, async () => await OnOpenAndroidSettingsAsync());
            Grid.SetColumn(c2, 2);

            actionGrid.Children.Add(c1);
            actionGrid.Children.Add(c2);
            screenStack.Children.Add(actionGrid);
            screenCard.Child = screenStack;
            Grid.SetRow(screenCard, 0);
            grid.Children.Add(screenCard);

            // System Operations
            var sysCard = new Border
            {
                Background = BrushHex("#131627"),
                BorderBrush = BrushHex("#20253E"),
                BorderThickness = new Thickness(Theme.Layout.Hairline),
                CornerRadius = new CornerRadius(Theme.Layout.CardRadius),
                Padding = new Thickness(Theme.Layout.CardPadX, Theme.Layout.CardPadY, Theme.Layout.CardPadX, 16),
                Margin = new Thickness(0, 0, 0, 12)
            };
            var sysStack = new StackPanel();
            _toolsSystemHeader = new TextBlock { FontSize = Theme.Type.Eyebrow, FontWeight = FontWeights.Bold, Foreground = BrushHex("#38BDF8"), Margin = new Thickness(0, 0, 0, 12) };
            sysStack.Children.Add(_toolsSystemHeader);

            var sysWrap = new System.Windows.Controls.Primitives.UniformGrid {Columns=2};
            _rebootHeadunitBtn = MakeSecondaryIconButton(IconReboot, "", 16, 9);
            _rebootHeadunitBtn.Margin = new Thickness(0, 0, 10, 8);
            _rebootHeadunitBtn.Click += async (s, e) => await OnRebootHeadunitAsync();

            _rebootRecoveryBtn = MakeSecondaryIconButton(IconTools, "", 16, 9);
            _rebootRecoveryBtn.Margin = new Thickness(0, 0, 10, 8);
            _rebootRecoveryBtn.Click += async (s, e) => await OnRebootRecoveryAsync();

            _clearCachesBtn = MakeSecondaryIconButton(IconSettings, "", 16, 9);
            _clearCachesBtn.Margin = new Thickness(0, 0, 10, 8);
            _clearCachesBtn.Click += async (s, e) => await OnClearCachesAsync();

            _restartAdbBtn = MakeSecondaryIconButton(IconRefresh, "", 16, 9);
            _restartAdbBtn.Margin = new Thickness(0, 0, 10, 8);
            _restartAdbBtn.Click += async (s, e) => await OnRestartAdbAsync();

            sysWrap.Children.Add(_rebootHeadunitBtn);
            sysWrap.Children.Add(_rebootRecoveryBtn);
            sysWrap.Children.Add(_clearCachesBtn);
            sysWrap.Children.Add(_restartAdbBtn);
            foreach(Button action in sysWrap.Children)
            {
                action.MinHeight=48;
                action.Padding=new Thickness(4,6,4,6);
                action.HorizontalAlignment=HorizontalAlignment.Stretch;
                action.Margin=new Thickness(0,0,6,6);
            }
            sysStack.Children.Add(sysWrap);
            sysCard.Child = sysStack;
            Grid.SetRow(sysCard, 1);
            grid.Children.Add(sysCard);

            // Status message card
            var statusCard = new Border
            {
                Background = BrushHex("#0E101D"),
                BorderBrush = BrushHex("#20253E"),
                BorderThickness = new Thickness(Theme.Layout.Hairline),
                CornerRadius = new CornerRadius(Theme.Layout.ControlRadius),
                Padding = new Thickness(16, Theme.Layout.CardPadY, 16, Theme.Layout.CardPadY),
                VerticalAlignment = VerticalAlignment.Top
            };
            _toolsStatusText = new TextBlock
            {
                FontSize = Theme.Type.Body,
                Foreground = BrushHex("#94A3B8"),
                TextWrapping = TextWrapping.Wrap,
                LineHeight = Theme.Type.LineBody
            };
            statusCard.Background=BrushHex("TerminalBg"); statusCard.VerticalAlignment=VerticalAlignment.Stretch;
            _toolsStatusText.FontFamily=new FontFamily(Theme.MonoFont);
            _toolsStatusText.Foreground=BrushHex("TerminalText");
            statusCard.Child = new ScrollViewer {Content=_toolsStatusText, VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
            Grid.SetRow(statusCard, 2);
            grid.Children.Add(statusCard);

            return grid;
        }

        private ScrollViewer BuildSettingsPanel()
        {
            var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            var stack = new StackPanel();

            // General Settings Card
            var genCard = new Border
            {
                Background = BrushHex("#131627"),
                BorderBrush = BrushHex("#20253E"),
                BorderThickness = new Thickness(Theme.Layout.Hairline),
                CornerRadius = new CornerRadius(Theme.Layout.CardRadius),
                Padding = new Thickness(Theme.Layout.CardPadX, 16, Theme.Layout.CardPadX, 16),
                Margin = new Thickness(0, 0, 0, 12)
            };
            var genStack = new StackPanel();
            _settingsGeneralHeader = new TextBlock { FontSize = Theme.Type.Eyebrow, FontWeight = FontWeights.Bold, Foreground = BrushHex("#38BDF8"), Margin = new Thickness(0, 0, 0, 14) };
            genStack.Children.Add(_settingsGeneralHeader);

            // Language Selector
            _langCombo = new ComboBox
            {
                Width = 258,
                MinHeight = Theme.Layout.ControlHeight,
                FontSize = Theme.Type.Body,
                VerticalContentAlignment = VerticalAlignment.Center
            };
            _langCombo.Items.Add(MakeLanguageItem("az", "Azərbaycan dili (AZ)"));
            _langCombo.Items.Add(MakeLanguageItem("ru", "Русский язык (RU)"));
            _langCombo.Items.Add(MakeLanguageItem("en", "English (EN)"));
            SelectComboByTag(_langCombo, _settings.Language);
            _langCombo.SelectionChanged += (s, e) =>
            {
                var item = _langCombo.SelectedItem as ComboBoxItem;
                if (item != null)
                {
                    string lang = item.Tag as string;
                    if (!string.IsNullOrEmpty(lang) && lang != _settings.Language)
                    {
                        _settings.Language = lang;
                        _settings.Save(_baseDir);
                        ApplyThemeChange();
                        UpdateDiagnostics();
                    }
                }
            };
            genStack.Children.Add(MakeSettingRow(out _langLabel, out _langDesc, _langCombo));

            // Appearance (system / light / dark)
            _themeCombo = new ComboBox
            {
                Width = 258,
                MinHeight = Theme.Layout.ControlHeight,
                FontSize = Theme.Type.Body,
                VerticalContentAlignment = VerticalAlignment.Center
            };
            _themeCombo.Items.Add(new ComboBoxItem { Tag = Theme.ModeSystem });
            _themeCombo.Items.Add(new ComboBoxItem { Tag = Theme.ModeLight });
            _themeCombo.Items.Add(new ComboBoxItem { Tag = Theme.ModeDark });
            _themeCombo.SelectedIndex = _settings.Theme == Theme.ModeLight ? 1
                : (_settings.Theme == Theme.ModeDark ? 2 : 0);
            _themeCombo.SelectionChanged += (s, e) =>
            {
                var item = _themeCombo.SelectedItem as ComboBoxItem;
                string mode = item == null ? null : item.Tag as string;
                if (!string.IsNullOrEmpty(mode) && mode != _settings.Theme)
                {
                    _settings.Theme = mode;
                    _settings.Save(_baseDir);
                    ApplyThemeChange();
                }
            };
            

            // Default Signing Mode
            _signModeCombo = new ComboBox
            {
                Width = 270,
                MinHeight = Theme.Layout.ControlHeight,
                FontSize = Theme.Type.Body,
                VerticalContentAlignment = VerticalAlignment.Center
            };
            _signModeCombo.Items.Add(new ComboBoxItem { Tag = InstallSigningMode.AskEveryTime });
            _signModeCombo.Items.Add(new ComboBoxItem { Tag = InstallSigningMode.AlwaysSign });
            _signModeCombo.Items.Add(new ComboBoxItem { Tag = InstallSigningMode.AlwaysDirect });
            _signModeCombo.Items.Add(new ComboBoxItem { Tag = InstallSigningMode.AlwaysExecOutSign });
            _signModeCombo.Items.Add(new ComboBoxItem { Tag = InstallSigningMode.AlwaysExecOutDirect });
            _signModeCombo.SelectedIndex = (int)_settings.SigningMode;
            genStack.Children.Add(MakeSettingRow(out _signModeLabel, out _signModeDesc, _signModeCombo));

            // Auto-open Explorer toggle
            _autoOpenCheck = new CheckBox
            {
                IsChecked = _settings.AutoOpenSignedFolder,
                FontSize = Theme.Type.Body,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 4, 0, 0)
            };
            _autoOpenDesc = new TextBlock
            {
                FontSize = Theme.Type.Small,
                Foreground = BrushHex("#8892B0"),
                Margin = new Thickness(26, 2, 0, 12),
                TextWrapping = TextWrapping.Wrap,
                LineHeight = Theme.Type.LineSmall
            };
            genStack.Children.Add(_autoOpenCheck);
            genStack.Children.Add(_autoOpenDesc);

            // ADB Password
            _adbPwdBox = new TextBox
            {
                Width = 240,
                MinHeight = Theme.Layout.ControlHeight,
                FontSize = Theme.Type.Body,
                Text = _settings.AdbPassword
            };
            genStack.Children.Add(MakeSettingRow(out _adbPwdLabel, out _adbPwdDesc, _adbPwdBox));

            // Screenshot Save Directory
            var shotRight = new StackPanel { Orientation = Orientation.Horizontal };
            _shotFolderBox = new TextBox
            {
                Width = 175,
                MinHeight = Theme.Layout.ControlHeight,
                FontSize = Theme.Type.Body,
                Text = _settings.ScreenshotFolder,
                Margin = new Thickness(0, 0, 8, 0)
            };
            _shotBrowseBtn = MakeSecondaryButton("", 14, 6);
            _shotBrowseBtn.MinHeight = Theme.Layout.ControlHeight;
            _shotBrowseBtn.Click += (s, e) => BrowseScreenshotFolder();
            shotRight.Children.Add(_shotFolderBox);
            shotRight.Children.Add(_shotBrowseBtn);
            genStack.Children.Add(MakeSettingRow(out _shotFolderLabel, out _shotFolderDesc, shotRight));

            // Action Buttons. The status message gets its own row: inside a WrapPanel a
            // wrapping TextBlock is measured at infinite width, so a long diagnostics path
            // used to run past the card edge and get clipped.
            var actRow = new Grid { Margin = new Thickness(0, 14, 0, 0) };
            actRow.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            actRow.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var actButtons = new WrapPanel();
            _saveSettingsBtn = MakePrimaryButton("", 18, 8);
            _saveSettingsBtn.Margin = new Thickness(0, 0, 8, 8);
            _saveSettingsBtn.Click += (s, e) => SaveSettingsFromUi();

            _resetSettingsBtn = MakeSecondaryButton("", 14, 8);
            _resetSettingsBtn.Margin = new Thickness(0, 0, 8, 8);
            _resetSettingsBtn.Click += (s, e) => ResetSettings();

            _clearLogsBtn = MakeSecondaryButton("", 14, 8);
            _clearLogsBtn.Margin = new Thickness(0, 0, 8, 8);
            _clearLogsBtn.Click += (s, e) => ClearAllLogs();

            actButtons.Children.Add(_saveSettingsBtn);
            actButtons.Children.Add(_resetSettingsBtn);
            actButtons.Children.Add(_clearLogsBtn);
            Grid.SetRow(actButtons, 0);
            actRow.Children.Add(actButtons);

            _settingsStatusText = new TextBlock
            {
                FontSize = Theme.Type.Small,
                Foreground = BrushHex("#4ADE80"),
                VerticalAlignment = VerticalAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = Theme.Type.LineSmall
            };
            Grid.SetRow(_settingsStatusText, 1);
            actRow.Children.Add(_settingsStatusText);
            genStack.Children.Add(actRow);
            genCard.Child = genStack;
            stack.Children.Add(genCard);

            stack.Children.Add(UpdateControls());
            // Diagnostics Card
            var diagCard = new Border
            {
                Background = BrushHex("#131627"),
                BorderBrush = BrushHex("#20253E"),
                BorderThickness = new Thickness(Theme.Layout.Hairline),
                CornerRadius = new CornerRadius(Theme.Layout.CardRadius),
                Padding = new Thickness(Theme.Layout.CardPadX, Theme.Layout.CardPadY, Theme.Layout.CardPadX, Theme.Layout.CardPadY),
                Margin = new Thickness(0, 0, 0, 12)
            };
            var diagStack = new StackPanel();
            _diagnosticsHeader = new TextBlock { FontSize = Theme.Type.Eyebrow, FontWeight = FontWeights.Bold, Foreground = BrushHex("#38BDF8"), Margin = new Thickness(0, 0, 0, 8) };
            _diagAdbText = new TextBlock
            {
                FontFamily = new FontFamily(Theme.MonoFont),
                FontSize = Theme.Type.Mono,
                Foreground = BrushHex("#CBD5E1"),
                Margin = new Thickness(0, 3, 0, 3),
                TextWrapping = TextWrapping.Wrap
            };
            _diagCertText = new TextBlock
            {
                FontFamily = new FontFamily(Theme.MonoFont),
                FontSize = Theme.Type.Mono,
                Foreground = BrushHex("#CBD5E1"),
                Margin = new Thickness(0, 3, 0, 3),
                TextWrapping = TextWrapping.Wrap
            };
            diagStack.Children.Add(_diagnosticsHeader);
            diagStack.Children.Add(_diagAdbText);
            diagStack.Children.Add(_diagCertText);

            var diagRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 0) };
            _diagLogcatCheck = new CheckBox
            {
                IsChecked = false,
                FontSize = Theme.Type.Small,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 14, 0)
            };
            _diagSaveBtn = MakeSecondaryIconButton(IconCopy, "", 14, 7);
            _diagSaveBtn.Click += async (s, e) => await SaveDiagnosticsAsync();
            diagRow.Children.Add(_diagLogcatCheck);
            diagRow.Children.Add(_diagSaveBtn);
            diagStack.Children.Add(diagRow);

            diagCard.Child = diagStack;
            stack.Children.Add(diagCard);

            // USB Debugging Guide Card
            var guideCard = new Border
            {
                Background = BrushHex("#0E101D"),
                BorderBrush = BrushHex("#20253E"),
                BorderThickness = new Thickness(Theme.Layout.Hairline),
                CornerRadius = new CornerRadius(Theme.Layout.CardRadius),
                Padding = new Thickness(Theme.Layout.CardPadX, Theme.Layout.CardPadY, Theme.Layout.CardPadX, 16)
            };
            var guideStack = new StackPanel();
            _guideHeader = new TextBlock { FontSize = Theme.Type.Eyebrow, FontWeight = FontWeights.Bold, Foreground = BrushHex("#4ADE80"), Margin = new Thickness(0, 0, 0, 8) };
            _guideBody = new TextBlock { FontSize = Theme.Type.Body, Foreground = BrushHex("#94A3B8"), TextWrapping = TextWrapping.Wrap, LineHeight = 22 };
            guideStack.Children.Add(_guideHeader);
            guideStack.Children.Add(_guideBody);
            guideCard.Child = guideStack;
            stack.Children.Add(guideCard);

            // Keep the text clear of the 8 px scrollbar instead of running under it.
            stack.Margin = new Thickness(0, 0, 8, 0);
            BuildThemePage(scroll,stack);
            return scroll;
        }

        // ============================================================ UI CONTROLS HELPERS

        private static readonly Dictionary<string, Geometry> _geometryCache = new Dictionary<string, Geometry>(StringComparer.Ordinal);

        private static WpfPath MakeVectorPath(string pathData, Brush fill, double w, double h)
        {
            Geometry geom;
            if (!_geometryCache.TryGetValue(pathData, out geom))
            {
                geom = Geometry.Parse(pathData);
                geom.Freeze();
                _geometryCache[pathData] = geom;
            }
            return new WpfPath
            {
                Data = geom,
                Fill = fill,
                Width = w,
                Height = h,
                Stretch = Stretch.Uniform
            };
        }

        // Telegram's brand colours are fixed by the logo, not by the app theme, so this is
        // the one place that deliberately bypasses BrushHex/theme tokens.
        private static Brush MakeTelegramBadgeBrush(bool hover)
        {
            var brush = new LinearGradientBrush(
                hover ? Color.FromRgb(0x35, 0xB7, 0xF0) : Color.FromRgb(0x2A, 0xAB, 0xEE),
                hover ? Color.FromRgb(0x2A, 0xA6, 0xDE) : Color.FromRgb(0x22, 0x9E, 0xD9),
                new Point(0.5, 0),
                new Point(0.5, 1));
            brush.Freeze();
            return brush;
        }

        // Absolute artboard coordinates inside a Viewbox: the plane keeps its true size and
        // offset within the badge instead of being stretched to fill its own bounds.
        private static FrameworkElement MakeTelegramGlyph(double size)
        {
            var artboard = new Canvas { Width = 256, Height = 256 };
            var plane = new WpfPath
            {
                Data = Geometry.Parse(IconTelegramPlane),
                Fill = new LinearGradientBrush(
                    Color.FromRgb(0xFF, 0xFF, 0xFF),
                    Color.FromRgb(0xE9, 0xF4, 0xFB),
                    new Point(0, 0),
                    new Point(1, 1)),
                Stretch = Stretch.None
            };
            artboard.Children.Add(plane);
            return new Viewbox
            {
                Width = size,
                Height = size,
                Stretch = Stretch.Uniform,
                Child = artboard
            };
        }

        private Button MakeWindowControlBtn(string iconData, string fgHex, string hoverBgHex)
        {
            var btn = new Button
            {
                Content = MakeVectorPath(iconData, BrushHex(fgHex), 12, 12),
                Width = 34,
                Height = 30,
                Cursor = Cursors.Hand,
                Margin = new Thickness(3, 0, 0, 0),
                Focusable = false,
                ToolTip = null,
                Style = DarkTheme.CreateWindowControlButtonStyle(hoverBgHex, 2)
            };
            return btn;
        }

        private Button MakePrimaryButton(string text, double padX, double padY)
        {
            var btn = new Button
            {
                Content = text,
                Style = DarkTheme.CreateButtonStyle(true, Theme.Layout.ControlRadius),
                Padding = new Thickness(padX, padY, padX, padY),
                FontSize = Theme.Type.Body,
                MinHeight = Theme.Layout.ControlHeightSmall,
                Cursor = Cursors.Hand
            };
            return btn;
        }

        private Button MakePrimaryIconButton(string iconData, string text, double padX, double padY)
        {
            var btn = MakePrimaryButton(text, padX, padY);
            if (!string.IsNullOrEmpty(iconData))
            {
                var sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                var icon = MakeVectorPath(iconData, BrushHex("OnAccent"), 14, 14);
                icon.Margin = new Thickness(0, 0, 7, 0);
                // Follow the button's Foreground, so a disabled button greys its glyph
                // together with the label instead of leaving an OnAccent icon on the fill.
                icon.SetBinding(Shape.FillProperty, new System.Windows.Data.Binding("Foreground")
                {
                    RelativeSource = new System.Windows.Data.RelativeSource(
                        System.Windows.Data.RelativeSourceMode.FindAncestor, typeof(Button), 1)
                });
                var tb = new TextBlock
                {
                    Text = text,
                    FontFamily = new FontFamily(Theme.DisplayFont),
                    FontSize = Theme.Type.Body,
                    FontWeight = FontWeights.Bold,
                    VerticalAlignment = VerticalAlignment.Center
                };
                sp.Children.Add(icon);
                sp.Children.Add(tb);
                btn.Content = sp;
            }
            return btn;
        }

        private Button MakeSecondaryButton(string text, double padX, double padY)
        {
            var btn = new Button
            {
                Content = text,
                Style = DarkTheme.CreateButtonStyle(false, Theme.Layout.ControlRadius),
                Padding = new Thickness(padX, padY, padX, padY),
                FontSize = Theme.Type.Body,
                MinHeight = Theme.Layout.ControlHeightSmall,
                Cursor = Cursors.Hand
            };
            return btn;
        }

        private Button MakeSecondaryIconButton(string iconData, string text, double padX, double padY)
        {
            var btn = MakeSecondaryButton(text, padX, padY);
            if (!string.IsNullOrEmpty(iconData))
            {
                var sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                var icon = MakeVectorPath(iconData, BrushHex("#38BDF8"), 14, 14);
                icon.Margin = new Thickness(0, 0, 7, 0);
                var tb = new TextBlock
                {
                    Text = text,
                    FontFamily = new FontFamily(Theme.DisplayFont),
                    FontSize = Theme.Type.Body,
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center
                };
                sp.Children.Add(icon);
                sp.Children.Add(tb);
                btn.Content = sp;
            }
            return btn;
        }

        private Button MakeIconButton(string iconData, string text, double padX, double padY)
        {
            return MakeSecondaryIconButton(iconData, text, padX, padY);
        }

        // A plain string label cannot wrap, so a long translation is clipped by the option
        // row at narrow widths / high DPI. Binding the content through a wrapping TextBlock
        // lets the label take a second line instead.
        private const string CheckBoxLabelXaml = @"
<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
    <TextBlock Text='{Binding}' TextWrapping='Wrap' MaxWidth='236' VerticalAlignment='Center'/>
</DataTemplate>";

        private CheckBox MakeCheckBox(bool isChecked)
        {
            var cb = new CheckBox
            {
                IsChecked = isChecked,
                Margin = new Thickness(0, 0, 18, 4),
                VerticalAlignment = VerticalAlignment.Center,
                ContentTemplate = (DataTemplate)LoadXamlObject(CheckBoxLabelXaml)
            };
            return cb;
        }

        private Border MakeTerminalBox(out TextBlock header, out Button copyBtn, out ScrollViewer scroll, out TextBlock logText)
        {
            var border = new Border
            {
                Background = BrushHex("#090A12"),
                BorderBrush = BrushHex("#20253E"),
                BorderThickness = new Thickness(Theme.Layout.Hairline),
                CornerRadius = new CornerRadius(Theme.Layout.ControlRadius),
                Padding = new Thickness(14, 10, 14, 12)
            };
            var g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // Terminal Title Bar with Unix/Mac style dots
            var topBar = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            topBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            topBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var dots = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            dots.Children.Add(new Ellipse { Width = 9, Height = 9, Fill = BrushHex("#EF4444"), Margin = new Thickness(0, 0, 5, 0) });
            dots.Children.Add(new Ellipse { Width = 9, Height = 9, Fill = BrushHex("#F59E0B"), Margin = new Thickness(0, 0, 5, 0) });
            dots.Children.Add(new Ellipse { Width = 9, Height = 9, Fill = BrushHex("#10B981") });
            Grid.SetColumn(dots, 0);

            header = new TextBlock
            {
                FontFamily = new FontFamily(Theme.MonoFont),
                FontSize = Theme.Type.Eyebrow,
                FontWeight = FontWeights.Bold,
                Foreground = BrushHex("TerminalText"),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(12, 0, 10, 0),
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            Grid.SetColumn(header, 1);

            copyBtn = MakeSecondaryButton(T("CopyLogs"), 10, 4);
            copyBtn.FontSize = Theme.Type.Small;
            copyBtn.MinHeight = Theme.Layout.ControlHeightSmall;
            Grid.SetColumn(copyBtn, 2);

            topBar.Children.Add(dots);
            topBar.Children.Add(header);
            topBar.Children.Add(copyBtn);
            Grid.SetRow(topBar, 0);

            scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            logText = new TextBlock
            {
                FontFamily = new FontFamily(Theme.MonoFont),
                FontSize = Theme.Type.Mono,
                Foreground = BrushHex("TerminalText"),
                TextWrapping = TextWrapping.Wrap,
                LineHeight = Theme.Type.LineMono
            };
            scroll.Content = logText;
            Grid.SetRow(scroll, 1);

            g.Children.Add(topBar);
            g.Children.Add(scroll);
            border.Child = g;
            return border;
        }

        private Border MakeInteractiveToolCard(string iconData, out TextBlock titleBlock, out TextBlock descBlock, Action onClick)
        {
            var card = new Border
            {
                Background = BrushHex("#171A2E"),
                BorderBrush = BrushHex("#272E4C"),
                BorderThickness = new Thickness(Theme.Layout.Hairline),
                CornerRadius = new CornerRadius(Theme.Layout.ControlRadius),
                Padding = new Thickness(16, 14, 16, 14),
                Cursor = Cursors.Hand,
                Focusable = true
            };
            var stack = new StackPanel();

            var iconRow = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
            var icon = MakeVectorPath(iconData, BrushHex("#38BDF8"), 20, 20);
            icon.Margin = new Thickness(0, 0, 8, 0);
            titleBlock = new TextBlock { FontSize = Theme.Type.Lead, FontWeight = FontWeights.Bold, Foreground = BrushHex("#F1F5F9"), VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
            titleBlock.TextWrapping=TextWrapping.Wrap; iconRow.Children.Add(icon);
            iconRow.Children.Add(titleBlock);

            descBlock = new TextBlock
            {
                FontSize = Theme.Type.Small,
                Foreground = BrushHex("#8892B0"),
                TextWrapping = TextWrapping.Wrap,
                LineHeight = Theme.Type.LineSmall
            };
            stack.Children.Add(iconRow);
            stack.Children.Add(descBlock);
            card.Child = stack;

            card.MouseEnter += (s, e) =>
            {
                card.Background = BrushHex("Hover");
                card.BorderBrush = BrushHex("#38BDF8");
            };
            card.MouseLeave += (s, e) =>
            {
                card.Background = BrushHex("#171A2E");
                card.BorderBrush = card.IsKeyboardFocused ? BrushHex("#38BDF8") : BrushHex("#272E4C");
            };
            card.GotKeyboardFocus += (s, e) => card.BorderBrush = BrushHex("#38BDF8");
            card.LostKeyboardFocus += (s, e) => card.BorderBrush = BrushHex("#272E4C");
            card.MouseLeftButtonDown += (s, e) => card.Focus();
            card.PreviewKeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter || e.Key == Key.Space)
                {
                    onClick();
                    e.Handled = true;
                }
            };
            card.MouseLeftButtonUp += (s, e) => onClick();
            return card;
        }

        private Grid MakeSettingRow(out TextBlock label, out TextBlock desc, UIElement rightControl)
        {
            var row = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var left = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            label = new TextBlock { FontSize = Theme.Type.Label, FontWeight = FontWeights.SemiBold, Foreground = BrushHex("#F1F5F9"), TextTrimming = TextTrimming.CharacterEllipsis };
            desc = new TextBlock { FontSize = Theme.Type.Small, Foreground = BrushHex("#8892B0"), Margin = new Thickness(0, 2, 16, 0), TextWrapping = TextWrapping.Wrap, LineHeight = Theme.Type.LineSmall };
            left.Children.Add(label);
            left.Children.Add(desc);
            Grid.SetColumn(left, 0);

            Grid.SetColumn(rightControl, 1);
            row.Children.Add(left);
            row.Children.Add(rightControl);
            return row;
        }

        private static ComboBoxItem MakeLanguageItem(string lang, string label)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            row.Children.Add(FlagIcons.Create(lang));
            row.Children.Add(new TextBlock
            {
                Text = label,
                // Popup items live in their own visual tree, so NormalizeTypography cannot
                // reach them: keep this size on the integer scale by hand.
                FontSize = Theme.Type.Body,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = BrushHex("#E2E8F0")
            });
            return new ComboBoxItem { Content = row, Tag = lang };
        }

        private static void SelectComboByTag(ComboBox combo, string tag)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                var item = combo.Items[i] as ComboBoxItem;
                if (item != null && Equals(item.Tag, tag))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }

        private async void SwitchTab(int idx)
        {
            MoveVehicleCard(idx);
            _currentTabIndex = idx;
            for (int i = 0; i < 5; i++)
            {
                bool active = (i == idx);
                _tabBorders[i].Background = Brushes.Transparent;
                _tabBorders[i].BorderBrush = active ? BrushHex("#60A5FA") : Brushes.Transparent;
                _tabTexts[i].Foreground = active ? BrushHex("Accent") : BrushHex("#94A3B8");
                _tabIcons[i].Fill = active ? BrushHex("Accent") : BrushHex("#94A3B8");
            }

            UIElement target = null;
            if (idx == 0) target = _installPanel;
            else if (idx == 1) target = _signerPanel;
            else if (idx == 2) target = _appsPanel;
            else if (idx == 3) target = _toolsPanel;
            else if (idx == 4) target = _settingsPanel;

            _installPanel.Visibility = (idx == 0) ? Visibility.Visible : Visibility.Collapsed;
            _signerPanel.Visibility = (idx == 1) ? Visibility.Visible : Visibility.Collapsed;
            _appsPanel.Visibility = (idx == 2) ? Visibility.Visible : Visibility.Collapsed;
            _toolsPanel.Visibility = (idx == 3) ? Visibility.Visible : Visibility.Collapsed;
            _settingsPanel.Visibility = (idx == 4) ? Visibility.Visible : Visibility.Collapsed;

            if (target != null) AnimateTabIn(target);
            if (idx == 4) UpdateDiagnostics();
            if (!_isInstalling && idx == 2 && _appsAll.Count == 0 && !_appsLoading && !string.IsNullOrEmpty(_selectedSerial))
                await LoadAppsAsync();
            else if(idx==2 && !_appsLoading && !_isInstalling && _selectedSerial!=null)
                await ResolveAppNamesAsync(_appsAll);
        }

        private static void AnimateTabIn(UIElement panel)
        {
            panel.Opacity = 0.25;
            var tt = new TranslateTransform(0, 6);
            panel.RenderTransform = tt;

            var daOpacity = new DoubleAnimation(1.0, TimeSpan.FromMilliseconds(150))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            var daTrans = new DoubleAnimation(0.0, TimeSpan.FromMilliseconds(150))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            panel.BeginAnimation(UIElement.OpacityProperty, daOpacity);
            tt.BeginAnimation(TranslateTransform.YProperty, daTrans);
        }

        private static void CopyToClipboard(string text, Button btn)
        {
            try
            {
                Clipboard.SetText(text ?? "");
                object original = btn.Content;
                // Second click while the marker is showing would capture "✓ …" as the
                // original and leave the button stuck; let the pending timer finish instead.
                string current = original as string;
                if (current != null && current.StartsWith("✓", StringComparison.Ordinal)) return;
                btn.Content = "✓ " + Localization.T(null, "LogsCopied");
                var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1.5) };
                timer.Tick += (s, e) =>
                {
                    btn.Content = original;
                    timer.Stop();
                };
                timer.Start();
            }
            catch { }
        }

        // ============================================================ LOCALIZATION

        private void ApplyLocalization()
        {
            Title = T("AppTitle");
            _titleText.Text = T("AppTitle");
            _subtitleText.Text = T("AppSubtitle");
            _badgeText.Text = "v"+typeof(MainWindow).Assembly.GetName().Version.ToString(3)+" β4";

            _tabTexts[0].Text = T("TabInstall");
            _tabTexts[1].Text = T("TabSigner");
            _tabTexts[2].Text = T("TabApps");
            _tabTexts[3].Text = T("TabTools");
            _tabTexts[4].Text = T("TabSettings");

            AppCatalog.SystemBadge = T("AppSystemBadge");
            if (_telegramBtn != null)
                _telegramBtn.ToolTip = T("TelegramChannel");
            _appsHeaderText.Text = T("AppsHeader");
            _appsSearchPlaceholder.Text = T("AppsSearch");
            _appsSystemCheck.Content = T("AppsShowSystem");
            RefreshAppsSortLabels();
            _appsRefreshBtn.Content = MakeButtonContent(IconRefresh, T("RefreshDevices"), BrushHex("#38BDF8"));
            _appsEmptyHint.Text = T("AppsEmpty");
            if (string.IsNullOrWhiteSpace(_appsStatusText.Text))
                _appsStatusText.Text = T("AppsHint");
            _clearFilesBtn.Content = T("ClearFiles");
            _diagSaveBtn.Content = MakeButtonContent(IconCopy, T("DiagSaveBtn"), BrushHex("#38BDF8"));
            _diagLogcatCheck.Content = T("DiagIncludeLogcat");
            ApplyAppsFilter();

            _refreshBtn.Content = MakeButtonContent(IconRefresh, T("RefreshDevices"), BrushHex("#38BDF8"));
            _connectBtn.Content = MakeButtonContent(IconLink, T("Connect"), BrushHex("OnAccent"));
            if (string.IsNullOrEmpty(_selectedSerial))
            {
                _statusText.Text = T("NoDeviceSelected");
                _deviceInfoText.Text = T("ConnectHint");
            }

            _dropTitleText.Text = T("DropTitle");
            _dropSubtitleText.Text = T("DropSubtitle");
            _browseApkBtn.Content = T("AddFile");
            _methodTitle.Text=T("Method");
            string[] methodKeys={"SignModeAsk","SignedStd","Std","SignedAlt","Alt"};
            for(int i=0;i<methodKeys.Length;i++) ((ComboBoxItem)_quickMode.Items[i]).Content=T(methodKeys[i]);
            _queueHeader.Text=T("Queue"); _vehicleHeader.Text=T("Device"); UpdateCar();
            _optGrantPerms.Content = T("OptGrantPerms");
            _optReinstall.Content = T("OptReinstall");
            // Foreground-bound variant: the glyph must track the label in both states.
            _installBtn.Content = MakeButtonContent(IconInstall, T("InstallBtn"));
            _installOutputHeader.Text = T("TerminalHeader");
            _copyInstallLogBtn.Content = T("CopyLogs");

            // Update terminal text if currently showing prompt or empty
            if (string.IsNullOrWhiteSpace(_installLog.Text) || IsInstallPrompt(_installLog.Text))
            {
                _installLog.Text = T("InstallReadyLog");
            }

            if(File.Exists(_selectedSignerApkPath)) SetSignerApk(_selectedSignerApkPath);
            _signerDropBorder.IsEnabled=!_signing;
            if(_signing)_signStandaloneBtn.IsEnabled=false;
            _signerDropTitle.Text = T("SignerDropTitle");
            _signerDropSubtitle.Text = T("SignerDropSubtitle");
            _signerBrowseBtn.Content = MakeButtonContent(IconSign, T("BrowseApk"), BrushHex("OnAccent"));
            _signerChangeBtn.Content = T("ChangeFiles");
            _certLabelText.Text = T("CertificateLabel");
            _certSourceText.Text = "cert.jks";
            _certSourceText.ToolTip=T("CertSource");
            _targetOutputHintText.Text = T("TargetOutputHint");
            _signStandaloneBtn.Content = MakeButtonContent(IconSign, T(_signing ? "SigningBtn" : "SignNowBtn"));
            _signerOutputHeader.Text = T("SignerOutputHeader");
            _copySignerLogBtn.Content = T("CopyLogs");

            if (string.IsNullOrWhiteSpace(_signerLog.Text) || IsSignerPrompt(_signerLog.Text))
            {
                _signerLog.Text = T("SignerReadyLog");
            }

            _toolsScreenHeader.Text = T("ToolsScreenHeader");
            _screenshotTitleText.Text = T("ScreenshotTitle");
            _screenshotDescText.Text = T("ScreenshotDesc");
            _androidSettingsTitleText.Text = T("AndroidSettingsTitle");
            _androidSettingsDescText.Text = T("AndroidSettingsDesc");
            _toolsSystemHeader.Text = T("ToolsSystemHeader");
            _rebootHeadunitBtn.Content = MakeButtonContent(IconReboot, T("RebootHeadunit"), BrushHex("#38BDF8"));
            _rebootRecoveryBtn.Content = MakeButtonContent(IconTools, T("RebootRecovery"), BrushHex("#38BDF8"));
            _clearCachesBtn.Content = MakeButtonContent(IconSettings, T("ClearCaches"), BrushHex("#38BDF8"));
            _restartAdbBtn.Content = MakeButtonContent(IconRefresh, T("RestartAdb"), BrushHex("#38BDF8"));

            if (string.IsNullOrWhiteSpace(_toolsStatusText.Text) || IsToolsPrompt(_toolsStatusText.Text))
            {
                _toolsStatusText.Text = T("ToolsReadyStatus");
            }

            _settingsGeneralHeader.Text = T("SettingsGeneralHeader");
            _langLabel.Text = T("LanguageLabel");
            _langDesc.Text = T("LanguageDesc");
            _themeLabel.Text = T("ThemeLabel");
            _themeDesc.Text = T("ThemeDesc");
            ((ComboBoxItem)_themeCombo.Items[0]).Content = T("ThemeSystem");
            ((ComboBoxItem)_themeCombo.Items[1]).Content = T("ThemeLight");
            ((ComboBoxItem)_themeCombo.Items[2]).Content = T("ThemeDark");
            if (_themeBtn != null) _themeBtn.ToolTip = T("ThemeToggle");
            _signModeLabel.Text = T("Method");
            _signModeDesc.Text = T("MethodHint");
            ((ComboBoxItem)_signModeCombo.Items[0]).Content = T("SignModeAsk");
            ((ComboBoxItem)_signModeCombo.Items[1]).Content = T("SignedStd");
            ((ComboBoxItem)_signModeCombo.Items[2]).Content = T("Std");
            ((ComboBoxItem)_signModeCombo.Items[3]).Content = T("SignedAlt");
            ((ComboBoxItem)_signModeCombo.Items[4]).Content = T("Alt");
            _autoOpenCheck.Content = T("AutoOpenFolderLabel");
            _autoOpenDesc.Text = T("AutoOpenFolderDesc");
            _adbPwdLabel.Text = T("AdbPasswordLabel");
            _adbPwdDesc.Text = T("AdbPasswordDesc");
            _shotFolderLabel.Text = T("ScreenshotFolderLabel");
            _shotFolderDesc.Text = T("ScreenshotFolderDesc");
            _shotBrowseBtn.Content = T("BrowseFolder");
            _saveSettingsBtn.Content = T("SaveSettingsBtn");
            _resetSettingsBtn.Content = T("ResetSettingsBtn");
            _clearLogsBtn.Content = T("ClearLogsBtn");

            UpdateText();
            _diagnosticsHeader.Text = T("DiagnosticsHeader");
            _guideHeader.Text = T("GuideHeader");
            _guideBody.Text = T("GuideBody");

            StyleTypography();
        }

        /// <summary>Swaps the palette, resource dictionary and every brush-bound control in place.</summary>
        private void UpdateMaximizedInset()
        {
            if (_windowShell == null) return;
            _windowShell.Margin = WindowState == WindowState.Maximized ? new Thickness(7) : new Thickness(0);
        }

        private void ApplyThemeChange()
        {
            Theme.Apply(_settings.Theme, _settings.Accent);
            Background = BrushHex("Bg");
            DarkTheme.ResetStyles();
            if (Application.Current != null) DarkTheme.ReapplyTo(Application.Current);

            string installText = _installLog == null ? "" : _installLog.Text;
            string signerText = _signerLog == null ? "" : _signerLog.Text;
            int tab = _currentTabIndex;
            int method = _quickMode.SelectedIndex;
            var devices = _deviceCombo.Items.Cast<string>().ToList();
            int selected = _deviceCombo.SelectedIndex;
            bool grant = _optGrantPerms.IsChecked == true, reinstall = _optReinstall.IsChecked == true;
            string status = _statusText.Text, info = _deviceInfoText.Text;

            BuildUi();
            _connecting = true;
            foreach(string device in devices) _deviceCombo.Items.Add(device);
            _deviceCombo.SelectedIndex=selected;
            _connecting=false;
            _quickMode.SelectedIndex=method;
            _optGrantPerms.IsChecked=grant; _optReinstall.IsChecked=reinstall;
            ApplyLocalization();
            if (_selectedSerial!=null)
            {
                _statusText.Text=status; _deviceInfoText.Text=info;
                _statusDot.Fill=_statusAura.Fill=BrushHex("Success");
            }
            UpdateDiagnostics();
            RefreshSelectedFilesUi();
            if (!string.IsNullOrWhiteSpace(installText) && !IsInstallPrompt(installText)) _installLog.Text = installText;
            if (!string.IsNullOrWhiteSpace(signerText) && !IsSignerPrompt(signerText)) _signerLog.Text = signerText;
            SwitchTab(tab);
            UpdateInstallButton();
        }

        private void ToggleTheme()
        {
            _settings.Theme = Theme.IsDark ? Theme.ModeLight : Theme.ModeDark;
            _settings.Save(_baseDir);
            ApplyThemeChange();
        }

        /// <summary>
        /// Display formatting is only pixel-perfect at 100 %. Because the app is PerMonitorV2
        /// aware the window is now genuinely re-scaled instead of bitmap-stretched, so at
        /// 125–200 % ideal shaping is the sharper choice. Re-evaluated when the window size
        /// (and therefore the monitor DPI) changes.
        /// </summary>
        private void ApplyTextRendering()
        {
            double scale = 1.0;
            PresentationSource source = PresentationSource.FromVisual(this);
            if (source != null && source.CompositionTarget != null)
                scale = source.CompositionTarget.TransformToDevice.M11;
            bool integral = Math.Abs(scale - 1.0) < 0.01;
            TextOptions.SetTextFormattingMode(this, integral ? TextFormattingMode.Display : TextFormattingMode.Ideal);
            TextOptions.SetTextRenderingMode(this, TextRenderingMode.ClearType);
        }

        /// <summary>
        /// Rounds every fractional font size onto the integer scale and relaxes cramped
        /// line heights. Half-pixel sizes are the main reason text looks soft and squeezed
        /// once real per-monitor scaling is active at 125 / 150 / 200 %.
        /// </summary>
        private static void NormalizeTypography(DependencyObject root)
        {
            if (root == null) return;

            var text = root as TextBlock;
            if (text != null)
            {
                double snapped = Theme.SnapFontSize(text.FontSize);
                if (Math.Abs(snapped - text.FontSize) > 0.001) text.FontSize = snapped;

                if (text.TextWrapping == TextWrapping.Wrap)
                {
                    double line = Theme.SnapLineHeight(snapped);
                    if (double.IsNaN(text.LineHeight) || text.LineHeight < line) text.LineHeight = line;
                }
                else if (!double.IsNaN(text.LineHeight))
                {
                    text.LineHeight = double.NaN;
                }
                return;
            }

            var control = root as Control;
            if (control != null)
            {
                double cs = Theme.SnapFontSize(control.FontSize);
                if (Math.Abs(cs - control.FontSize) > 0.001) control.FontSize = cs;
            }

            int count = VisualTreeHelper.GetChildrenCount(root);
            for (int i = 0; i < count; i++)
                NormalizeTypography(VisualTreeHelper.GetChild(root, i));
        }

        /// <summary>Display face for titles, monospace for eyebrows and data, Geist body for the rest.</summary>
        private void StyleTypography()
        {
            var display = new FontFamily(Theme.DisplayFont);
            var mono = new FontFamily(Theme.MonoFont);

            if (_titleText != null) { _titleText.FontFamily = display; _titleText.FontSize = Theme.Type.Display; }
            if (_subtitleText != null) { _subtitleText.FontFamily = mono; _subtitleText.FontSize = Theme.Type.Micro; }
            if (_badgeText != null) { _badgeText.FontFamily = mono; _badgeText.FontSize = Theme.Type.Micro; }
            if (_installLog != null) { _installLog.FontFamily = mono; _installLog.FontSize = Theme.Type.Mono; _installLog.LineHeight = Theme.Type.LineMono; }
            if (_signerLog != null) { _signerLog.FontFamily = mono; _signerLog.FontSize = Theme.Type.Mono; _signerLog.LineHeight = Theme.Type.LineMono; }
            if (_installOutputHeader != null) { _installOutputHeader.FontFamily = mono; }
            if (_signerOutputHeader != null) { _signerOutputHeader.FontFamily = mono; }
            if (_selectedFileSize != null) _selectedFileSize.FontFamily = mono;
            if (_signerSelectedFileSize != null) _signerSelectedFileSize.FontFamily = mono;
            if (_certSourceText != null) { _certSourceText.FontFamily = mono; _certLabelText.FontFamily = mono; _certLabelText.FontSize = Theme.Type.Small; }
            if (_appsStatusText != null) _appsStatusText.FontFamily = mono;

            TextBlock[] eyebrows = { _appsHeaderText, _installOutputHeader, _signerOutputHeader,
                                     _toolsScreenHeader, _toolsSystemHeader, _settingsGeneralHeader,
                                     _guideHeader, _diagnosticsHeader };
            for (int i = 0; i < eyebrows.Length; i++)
            {
                if (eyebrows[i] == null) continue;
                eyebrows[i].FontFamily = mono;
                eyebrows[i].FontSize = Theme.Type.Eyebrow;
                eyebrows[i].FontWeight = FontWeights.Bold;
                eyebrows[i].Text = (eyebrows[i].Text ?? "").ToUpperInvariant();
            }

            // Navigation labels carry the display face; counts stay in the mono face.
            for (int i = 0; i < _tabTexts.Length; i++)
            {
                if (_tabTexts[i] == null) continue;
                _tabTexts[i].FontFamily = display;
                _tabTexts[i].FontSize = Theme.Type.Body;
            }
            if (_appsCountText != null)
            {
                _appsCountText.FontFamily = mono;
                _appsCountText.FontSize = Theme.Type.Micro;
            }

            TextBlock[] cardTitles = { _dropTitleText, _signerDropTitle,
                                       _screenshotTitleText, _androidSettingsTitleText };
            for (int i = 0; i < cardTitles.Length; i++)
            {
                if (cardTitles[i] == null) continue;
                cardTitles[i].FontFamily = display;
                cardTitles[i].FontSize = Theme.Type.CardTitle;
            }

            // Enforce the integer scale on every surface built so far (whole tree walk).
            NormalizeTypography(_windowShell);
        }

        /// <summary>
        /// Primary button content. The icon binds to the button's Foreground instead of a
        /// hard OnAccent brush, so a disabled button greys its icon together with the label
        /// instead of leaving a white glyph on a pale disabled fill.
        /// </summary>
        private static object MakeButtonContent(string iconData, string text)
        {
            var sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            if (!string.IsNullOrEmpty(iconData))
            {
                var icon = MakeVectorPath(iconData, BrushHex("OnAccent"), 14, 14);
                icon.Margin = new Thickness(0, 0, 7, 0);
                icon.SetBinding(Shape.FillProperty, new System.Windows.Data.Binding("Foreground")
                {
                    RelativeSource = new System.Windows.Data.RelativeSource(
                        System.Windows.Data.RelativeSourceMode.FindAncestor, typeof(Button), 1)
                });
                sp.Children.Add(icon);
            }
            sp.Children.Add(new TextBlock { Text = text, FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center });
            return sp;
        }

        private static object MakeButtonContent(string iconData, string text, Brush iconBrush)
        {
            var sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            if (!string.IsNullOrEmpty(iconData))
            {
                var icon = MakeVectorPath(iconData, iconBrush ?? BrushHex("OnAccent"), 14, 14);
                icon.Margin = new Thickness(0, 0, 7, 0);
                sp.Children.Add(icon);
            }
            sp.Children.Add(new TextBlock { Text = text, FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center });
            return sp;
        }

        private static bool IsInstallPrompt(string text)
        {
            text = (text ?? "").Trim();
            return text == Localization.T("az", "InstallReadyLog") ||
                   text == Localization.T("ru", "InstallReadyLog") ||
                   text == Localization.T("en", "InstallReadyLog");
        }

        private static bool IsSignerPrompt(string text)
        {
            text = (text ?? "").Trim();
            return text == Localization.T("az", "SignerReadyLog") ||
                   text == Localization.T("ru", "SignerReadyLog") ||
                   text == Localization.T("en", "SignerReadyLog");
        }

        private static bool IsToolsPrompt(string text)
        {
            text = (text ?? "").Trim();
            return text == Localization.T("az", "ToolsReadyStatus") ||
                   text == Localization.T("ru", "ToolsReadyStatus") ||
                   text == Localization.T("en", "ToolsReadyStatus");
        }

        // ============================================================ ADB & PROCESS

        private static async Task<string> ReadProbeAsync(StreamReader reader, Action answer)
        {
            if (answer == null) return await reader.ReadToEndAsync();
            var text = new StringBuilder();
            var buffer = new char[512];
            int count;
            while ((count = await reader.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                int start = Math.Max(0, text.Length - 32);
                text.Append(buffer, 0, count);
                if (text.ToString(start, text.Length - start).IndexOf("verify password", StringComparison.OrdinalIgnoreCase) >= 0)
                    answer();
            }
            return text.ToString();
        }

        private Tuple<int, string, string> RunProcess(string exe, string args, string stdinText,
            int timeout = 15000, Stream apk = null, Stream capture = null, Action prompted = null)
        {
            var psi = new ProcessStartInfo(exe, args) {
                UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
            };
            try
            {
                using (var p = Process.Start(psi))
                {
                    int sent = 0;
                    Action answer = null;
                    if (prompted != null) answer = () => {
                        if (System.Threading.Interlocked.Exchange(ref sent, 1) != 0) return;
                        prompted();
                        var bytes = Encoding.UTF8.GetBytes(stdinText);
                        try { using (var pipe = p.StandardInput.BaseStream) pipe.Write(bytes, 0, bytes.Length); }
                        catch (IOException) { }
                    };
                    var err = ReadProbeAsync(p.StandardError, answer);
                    var output = capture == null ? ReadProbeAsync(p.StandardOutput, answer) : null;
                    Task drain = capture == null ? (Task)output : p.StandardOutput.BaseStream.CopyToAsync(capture);
                    var input = prompted != null ? (Task)Task.FromResult(0) : Task.Run(() => {
                        using (var pipe = p.StandardInput.BaseStream)
                        {
                            if (apk != null) apk.CopyTo(pipe);
                            else if (stdinText != null)
                            {
                                byte[] bytes = Encoding.UTF8.GetBytes(stdinText);
                                try { pipe.Write(bytes, 0, bytes.Length); } catch (IOException) { }
                            }
                        }
                    });
                    var io = Task.WhenAll(input, drain, err);
                    try
                    {
                        if (!p.WaitForExit(timeout) || !io.Wait(3000))
                            return Tuple.Create(-2, "", T("Timeout"));
                        return Tuple.Create(p.ExitCode, output == null ? "" : output.Result.Trim(), err.Result.Trim());
                    }
                    finally
                    {
                        if (!p.HasExited) { try { p.Kill(); p.WaitForExit(1500); } catch { } }
                        if (!io.IsCompleted) { try { io.Wait(1000); } catch { } }
                    }
                }
            }
            catch (Exception ex) { return Tuple.Create(-1, "", ex.GetBaseException().Message); }
        }

        private Tuple<int, string, string> RunAdb(string args, bool withSerial, bool sendPasswordIfNeeded,
            string target = null, int timeout = 0, Stream apk = null, Stream capture = null, Action prompted = null)
        {
            string serial = target ?? _selectedSerial;
            if (withSerial && (string.IsNullOrWhiteSpace(serial) || serial.Contains("\"")))
                return Tuple.Create(-1, "", T("Timeout"));
            if (timeout == 0)
                timeout = args.StartsWith("devices") ? 10000 :
                    args.StartsWith("pull ") || args.Contains("pm install") ? 180000 : 15000;
            string full = withSerial ? "-s \"" + serial + "\" " + args : args;
            string password = sendPasswordIfNeeded ? (_settings.AdbPassword ?? "adb36987") + "\n" : null;
            System.Threading.Interlocked.Increment(ref Updates.Active);
            try{return RunProcess(_adbExe, full, password, timeout, apk, capture, prompted);}
            finally{System.Threading.Interlocked.Decrement(ref Updates.Active);}
        }

        private bool _isInstalling;
        private bool _connecting;

        private void SetInstalling(bool busy)
        {
            _isInstalling = busy;
            foreach (UIElement element in new UIElement[] { _dropZoneBorder, _fileSelectedCard,
                _optGrantPerms, _optReinstall, _deviceCombo, _refreshBtn, _connectBtn,
                _toolsPanel, _settingsPanel, _themeBtn, _appsPanel })
                element.IsEnabled = !busy;
            _installBtn.Content = MakeButtonContent(IconInstall, T(busy ? "InstallingBtn" : "InstallBtn"));
            UpdateInstallButton();
        }

        private async Task<Tuple<int, string, string>> TransferAsync(string file, string remote, string serial, string flags)
        {
            long length = new FileInfo(file).Length;
            int limit = (int)Math.Min(3600000L, 180000L + length / 512);
            if (remote == null)
            {
                return await Task.Run(() => {
                    using (var stream = File.OpenRead(file))
                        return RunAdb("exec-out pm install " + flags + " -S " + stream.Length,
                            true, false, serial, limit, stream);
                });
            }
            string push = "push \"" + file + "\" \"" + remote + "\"";
            var result = await Task.Run(() => RunAdb(push, true, false, serial, limit));
            string error = (result.Item3 + " " + result.Item2).Trim();
            if (result.Item1 == 0 || error.IndexOf("write failed", StringComparison.OrdinalIgnoreCase) < 0)
                return result;
            AppendInstallLog(T("TagError"), error);
            AppendInstallLog(T("TagInfo"), T("Retry"));
            await Task.Delay(1500);
            var ready = await Task.Run(() => RunAdb("wait-for-device", true, false, serial, 15000));
            if (ready.Item1 != 0) return ready;
            return await Task.Run(() => RunAdb(push, true, false, serial, limit));
        }

        private async Task RefreshDevicesAsync()
        {
            if (_connecting || _isInstalling) return;
            SetConnecting(true);
            try { await RefreshCoreAsync(); }
            finally { SetConnecting(false); }
        }

        private void SetConnecting(bool busy)
        {
            if (!busy) UpdateCar();
            _connecting = busy;
            _deviceCombo.IsEnabled = _refreshBtn.IsEnabled = _connectBtn.IsEnabled = _themeBtn.IsEnabled = _settingsPanel.IsEnabled = !busy;
            UpdateInstallButton();
        }

        private async Task RefreshCoreAsync()
        {
            string previous = _selectedSerial;
            _selectedSerial = null; _profile = null;
            UpdateCar();
            _deviceCombo.Items.Clear();
            if (!File.Exists(_adbExe))
            {
                _statusDot.Fill = BrushHex("#EF4444");
                _statusAura.Fill = BrushHex("#EF4444");
                _statusText.Text = T("MissingToolTitle");
                _deviceInfoText.Text = _adbExe;
                return;
            }

            var res = await Task.Run(() => RunAdb("devices", false, false));
            var lines = res.Item2.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var devices = new List<string>();
            var pending = new List<Tuple<string, string>>();
            foreach (string raw in lines.Skip(1))
            {
                var parts = raw.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2 && parts[1] == "device")
                    devices.Add(parts[0]);
                else if (parts.Length >= 2)
                    pending.Add(Tuple.Create(parts[0], parts[1]));
            }

            foreach (var d in devices) _deviceCombo.Items.Add(d);

            if (devices.Count > 0)
            {
                _deviceCombo.SelectedIndex = Math.Max(0, devices.IndexOf(previous));
                await ConnectCoreAsync();
            }
            else
            {
                _selectedSerial = null; _profile = null;
                _statusDot.Fill = BrushHex("#EF4444");
                _statusAura.Fill = BrushHex("#EF4444");
                if (pending.Count > 0)
                {
                    string hint = ExplainAdbError(pending[0].Item2);
                    _statusText.Text = string.IsNullOrEmpty(hint) ? T("NoDevicesDetected") : hint;
                    _deviceInfoText.Text = pending[0].Item1 + "  ·  " + pending[0].Item2;
                }
                else
                {
                    _statusText.Text = T("NoDevicesDetected");
                    _deviceInfoText.Text = T("ConnectHint");
                }
                UpdateInstallButton();
            }
        }

        private async Task ConnectSelectedDeviceAsync()
        {
            if (_connecting || _isInstalling) return;
            SetConnecting(true);
            try { await ConnectCoreAsync(); }
            finally { SetConnecting(false); }
        }

        private async Task ConnectCoreAsync()
        {
            string serial = _deviceCombo.SelectedItem as string;
            if (string.IsNullOrEmpty(serial))
            {
                _selectedSerial = null; _profile = null;
                _statusDot.Fill = BrushHex("#EF4444");
                _statusAura.Fill = BrushHex("#EF4444");
                _statusText.Text = T("NoDeviceSelected");
                _deviceInfoText.Text = T("ConnectHint");
                UpdateInstallButton();
                return;
            }

            _connectBtn.IsEnabled = false;
            _connectBtn.Content = MakeButtonContent(IconLink, T("Connecting"), BrushHex("OnAccent"));
            _selectedSerial = serial;
            _reportedModel = null;
            _profile = null;
            string profileOutput = null;

            string model = null;
            string ver = null;
            string probeError = null;
            _needsPassword = false;
            var probe = await Task.Run(() => RunAdb(
                "shell \"echo; echo probe; getprop ro.product.model; getprop ro.build.version.release\"",
                true, true, serial, prompted: () => _needsPassword = true));
            var lines = probe.Item2.Replace("\r", "").Split('\n');
            int marker = Array.FindIndex(lines, line => line.Trim() == "probe");
            if (probe.Item1 != 0 || marker < 0)
                probeError = _needsPassword ? T("ErrPassword") :
                    (string.IsNullOrWhiteSpace(probe.Item3) ? T("EmptyResponse") : probe.Item3);
            else
            {
                SplitPropLines(string.Join("\n", lines.Skip(marker + 1)), out model, out ver);
                var info = await Task.Run(() => RunAdb("shell \"" + DeviceProfile.Query + "\"",
                    true, _needsPassword, serial, 5000));
                if (info.Item1 == 0) profileOutput = info.Item2;
            }

            if (probeError != null)
            {
                _selectedSerial = null; _profile = null;
                _statusDot.Fill = _statusAura.Fill = BrushHex("#EF4444");
                _statusText.Text = T("ConnectHint");
                _deviceInfoText.Text = probeError;
                AppendInstallLog(T("TagError"), probeError);
                _connectBtn.Content = MakeButtonContent(IconLink, T("Connect"), BrushHex("OnAccent"));
                return;
            }
            model = string.IsNullOrWhiteSpace(model) ? T("CarHeadUnit") : model.Trim();
            ver = string.IsNullOrWhiteSpace(ver) ? "?" : ver.Trim();
            _profile = DeviceProfile.Parse(profileOutput);
            AppendInstallLog(T("TagInfo"), _profile.Describe(T));
            string auth = _needsPassword ? T("CarPasswordAuth") : T("StandardAndroid");

            _statusDot.Fill = BrushHex("#10B981");
            _statusAura.Fill = BrushHex("#10B981");
            _reportedModel = model;
            if (DetectModel(model) < 0)
            {
                var identifiers = await Task.Run(() => RunAdb(
                    "shell \"getprop ro.product.name; getprop ro.product.device; getprop ro.product.marketname; getprop ro.product.vendor.model\"",
                    true, _needsPassword, serial, 5000));
                foreach (var candidate in identifiers.Item2.Split('\n'))
                    if (DetectModel(candidate) >= 0) { _reportedModel=candidate.Trim(); break; }
            }
            UpdateCar();
            _statusText.Text = T("ConnectedPrefix") + serial;
            _deviceInfoText.Text = string.Format("{0}: {1}  ·  {2}: {3}  ·  {4}: {5}", T("ModelLabel"), model, T("AndroidLabel"), ver, T("AuthLabel"), auth);
            _connectBtn.Content = MakeButtonContent(IconLink, T("Connect"), BrushHex("OnAccent"));

            UpdateInstallButton();

            _appsAll = new List<InstalledApp>();
            ApplyAppsFilter();
            if (_currentTabIndex == 2) await LoadAppsAsync();
        }

        private static void SplitPropLines(string text, out string model, out string ver)
        {
            model = null;
            ver = null;
            if (string.IsNullOrEmpty(text)) return;

            string[] lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (line == DeviceProfile.Marker) break;
                if (line.Length == 0 || line == "probe") continue;
                if (model == null) model = line;
                else if (ver == null) { ver = line; break; }
            }
        }

        // ============================================================ INSTALL TAB

        private void BrowseInstallApks()
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Android Package (*.apk)|*.apk",
                Multiselect = true,
                Title = T("AddMoreApks")
            };
            if (dlg.ShowDialog() == true && dlg.FileNames.Length > 0)
                AddSelectedApks(dlg.FileNames);
        }

        private void OnInstallApkDrop(object sender, DragEventArgs e)
        {
            _dropZoneBorder.BorderBrush = BrushHex("#272E4C");
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
            var files = ((string[])e.Data.GetData(DataFormats.FileDrop))
                .Where(f => f.EndsWith(".apk", StringComparison.OrdinalIgnoreCase))
                .ToArray();
            if (files.Length > 0) AddSelectedApks(files);
        }

        private void ClearSelectedApks()
        {
            _selectedApkPaths.Clear();
            RefreshSelectedFilesUi();
        }

        /// <summary>Appends picked files to the current queue instead of replacing it (dedupes by full path).</summary>
        private void AddSelectedApks(string[] files)
        {
            if (files == null) return;
            foreach (string f in files)
            {
                if (string.IsNullOrEmpty(f) || !File.Exists(f)) continue;
                if (!f.EndsWith(".apk", StringComparison.OrdinalIgnoreCase)) continue;

                bool already = false;
                foreach (string existing in _selectedApkPaths)
                {
                    if (string.Equals(existing, f, StringComparison.OrdinalIgnoreCase)) { already = true; break; }
                }
                if (!already) _selectedApkPaths.Add(f);
            }
            RefreshSelectedFilesUi();
        }

        private void RefreshSelectedFilesUi()
        {
            _selectedApkPaths.RemoveAll(f => !File.Exists(f));
            DrawQueue();
            if (_selectedApkPaths.Count == 0)
            {
                _fileSelectedCard.Visibility = Visibility.Collapsed;
                _selectedFileName.ToolTip = null;
            }
            else
            {
                // A queued APK can be deleted or moved after it was picked; dropping it beats
                // throwing out of a UI event handler (FileInfo.Length on a missing file).
                for (int i = _selectedApkPaths.Count - 1; i >= 0; i--)
                {
                    if (!File.Exists(_selectedApkPaths[i])) _selectedApkPaths.RemoveAt(i);
                }
                if (_selectedApkPaths.Count == 0)
                {
                    _fileSelectedCard.Visibility = Visibility.Collapsed;
                    _selectedFileName.ToolTip = null;
                    UpdateInstallButton();
                    return;
                }

                _fileSelectedCard.Visibility = Visibility.Visible;
                long totalBytes = _selectedApkPaths.Sum(f => new FileInfo(f).Length);
                double mb = totalBytes / (1024.0 * 1024.0);
                _selectedFileName.Text = _selectedApkPaths.Count == 1
                    ? Path.GetFileName(_selectedApkPaths[0])
                    : string.Format(T("SelectedFilesCount"), _selectedApkPaths.Count);
                _selectedFileSize.Text = string.Format(T("TotalSizeMb"), mb.ToString("F2"));
                _selectedFileName.ToolTip = string.Join("\n", _selectedApkPaths.Select(Path.GetFileName));
            }
            UpdateInstallButton();
        }

        private void UpdateInstallButton()
        {
            _installBtn.IsEnabled = !_isInstalling && !_connecting && _selectedApkPaths.Count > 0 && !string.IsNullOrEmpty(_selectedSerial);
        }

        private void AppendInstallLog(string tag, string message)
        {
            Dispatcher.Invoke((Action)(() =>
            {
                if (IsInstallPrompt(_installLog.Text))
                {
                    _installLogBuffer.Length = 0;
                    _installLog.Text = "";
                }
                _installLogBuffer.AppendFormat("[{0:HH:mm:ss}] [{1}] {2}\n", DateTime.Now, tag, message);
                if (_installLogBuffer.Length > 120000)
                {
                    int n = _installLogBuffer.Length - 120000;
                    while (n < _installLogBuffer.Length && _installLogBuffer[n] != '\n') n++;
                    _installLogBuffer.Remove(0, n < _installLogBuffer.Length - 1 ? n + 1 : _installLogBuffer.Length - 120000);
                }
                _installLog.Text = _installLogBuffer.ToString();
                _installScroll.ScrollToEnd();
            }));
        }

        private Task<Compatibility> CheckPackage(ApkInfo info,string serial)
        {
            var device=string.IsNullOrEmpty(serial)?null:_profile;
            return Compatibility.Check(info,device,T,
                command=>Task.Run(()=>{
                    var r=RunAdb("shell \""+command+"\"",true,_needsPassword,serial,6000);
                    if(r.Item1!=0)throw new IOException();
                    return r.Item2;
                }),
                (remote,local)=>Task.Run(()=>{
                    if(RunAdb("pull \""+remote+"\" \""+local+"\"",true,false,serial,15000).Item1!=0)
                        throw new IOException();
                }));
        }

        private async Task OnInstallApkAsync()
        {
            if (_isInstalling || _connecting || _selectedApkPaths.Count == 0 || string.IsNullOrEmpty(_selectedSerial)) return;
            string serial = _selectedSerial;
            var queue = _selectedApkPaths.ToList();

            InstallChoice choice;
            if (CurrentMode == InstallSigningMode.AlwaysSign)
                choice = InstallChoice.SignWithCertJks;
            else if (CurrentMode == InstallSigningMode.AlwaysDirect)
                choice = InstallChoice.DirectInstall;
            else if (CurrentMode == InstallSigningMode.AlwaysExecOutSign)
                choice = InstallChoice.ExecOutSign;
            else if (CurrentMode == InstallSigningMode.AlwaysExecOutDirect)
                choice = InstallChoice.ExecOutDirect;
            else
            {
                string display = queue.Count == 1
                    ? Path.GetFileName(queue[0])
                    : string.Format(T("SelectedFilesCount"), queue.Count);
                var dlg = new SignPromptDialog(display, _settings.Language) { Owner = this };
                if (dlg.ShowDialog() != true || dlg.Choice == InstallChoice.Cancel) return;
                choice = dlg.Choice;
            }

            bool stream = choice == InstallChoice.ExecOutSign || choice == InstallChoice.ExecOutDirect;
            if (serial != _selectedSerial || _connecting || _isInstalling) return;
            SetInstalling(true);
            _installLogBuffer.Length = 0;
            _installLog.Text = "";

            bool grantPerms = _optGrantPerms.IsChecked == true;
            bool reinstall = _optReinstall.IsChecked == true;
            var flags = new List<string>();
            if (reinstall) flags.Add("-r");
            if (grantPerms) flags.Add("-g");
            string flagStr = string.Join(" ", flags);

            string tempDir = null;


            int okCount = 0;
            int failCount = 0;

            try
            {
                tempDir = Path.Combine(Path.GetTempPath(), "changan-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(tempDir);
                for (int i = 0; i < queue.Count; i++)
                {
                    string srcApk = queue[i];
                    string name = Path.GetFileName(srcApk);
                    if (!File.Exists(srcApk)) { AppendInstallLog(T("TagError"), name + ": " + T("FileGone")); failCount++; continue; }
                    string apkToPush = srcApk;

                    if (choice == InstallChoice.SignWithCertJks || choice == InstallChoice.ExecOutSign)
                    {
                        AppendInstallLog(T("TagSign"), string.Format(T("SigningWithJks"), i + 1, queue.Count, name));
                        string signedPath = Path.Combine(tempDir, Path.GetFileNameWithoutExtension(name) + "_signed.apk");
                        try
                        {
                            await Task.Run(() => InAppApkSigner.SignWithJks(srcApk, signedPath, _jksPath, JksPassword));
                            apkToPush = signedPath;
                            AppendInstallLog(T("TagSign"), string.Format(T("SignedSuccess"), name));
                        }
                        catch (Exception ex)
                        {
                            AppendInstallLog(T("TagError"), name + ": " + ex.Message);
                            failCount++;
                            continue;
                        }
                    }

                    try
                    {
                        var info=await Task.Run(()=>ApkLabel.Inspect(apkToPush,false));
                        var fit=await CheckPackage(info,serial);
                        if(serial!=_selectedSerial){failCount+=queue.Count-i;break;}
                        string details=fit.Report(T);
                        AppendInstallLog(T(fit.Blocked?"TagError":"TagInfo"),name+" · "+details);
                        if(fit.Blocked || (fit.Warning && MessageBox.Show(this,name+"\n"+details+"\n\n"+T("FitProceed"),
                            T("FitWarn"),MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes))
                        { failCount++; continue; }
                    }
                    catch(Exception ex)
                    {
                        if(ex is OutOfMemoryException)throw;
                        AppendInstallLog(T("TagError"),name+" · "+T("ApkInvalid"));
                        failCount++;continue;
                    }

                    string remoteName = "changan_pkg_" + Guid.NewGuid().ToString("N") + ".apk";
                    string remotePath = stream ? null : AndroidTmp + "/" + remoteName;
                    AppendInstallLog(T("TagPush"), stream
                        ? string.Format(T("ExecOutStreaming"), i + 1, queue.Count, new FileInfo(apkToPush).Length)
                        : string.Format(T("PushingToDevice"), i + 1, queue.Count, remotePath));
                    var result = await TransferAsync(apkToPush, remotePath, serial, flagStr);
                    if (!stream && result.Item1 == 0)
                    {
                        AppendInstallLog(T("TagInstall"), string.Format("pm install {0} {1}", flagStr, remoteName));
                        string cmd = string.Format("shell \"setprop vecentek.model 1; pm install {0} '{1}'; rm -f '{1}'\"", flagStr, remotePath);
                        result = await Task.Run(() => RunAdb(cmd, true, true, serial));
                    }
                    if (!stream && result.Item1 != 0)
                        await Task.Run(() => RunAdb("shell \"rm -f '" + remotePath + "'\"", true, true, serial));
                    string outText = (result.Item2 + "\n" + result.Item3).Trim();
                    if (outText.Length == 0) outText = T("EmptyResponse");
                    if (result.Item1 == 0 && result.Item2.Split('\n').Any(line => line.Trim() == "Success"))
                    {
                        AppendInstallLog(T("TagDone"), string.Format(T("InstalledSuccess"), name));
                        okCount++;
                    }
                    else
                    {
                        AppendInstallLog(T("TagError"), string.Format(T("InstalledFailed"), name, outText.Trim()));
                        string hint = ExplainAdbError(outText);
                        if (!string.IsNullOrEmpty(hint))
                            AppendInstallLog(T("TagInfo"), hint);
                        failCount++;
                    }
                }

                AppendInstallLog(T("TagSummary"), string.Format(T("SummaryResult"), queue.Count, okCount, failCount));
                if (okCount > 0)
                {
                    AppendInstallLog(T("TagInfo"), T("SteeringWheelTip"));
                }
            }
            catch (Exception ex) { AppendInstallLog(T("TagError"), ex.Message); }
            finally
            {
                try { Directory.Delete(tempDir, true); } catch { }
                SetInstalling(false);
            }
        }

        // ============================================================ SIGNER TAB

        private void BrowseSignerApk()
        {
            var dlg = new OpenFileDialog { Filter = "Android Package (*.apk)|*.apk" };
            if (dlg.ShowDialog() == true) SetSignerApk(dlg.FileName);
        }

        private void OnSignerApkDrop(object sender, DragEventArgs e)
        {
            _signerDropBorder.BorderBrush = BrushHex("#272E4C");
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
            var files = ((string[])e.Data.GetData(DataFormats.FileDrop))
                .Where(f => f.EndsWith(".apk", StringComparison.OrdinalIgnoreCase))
                .ToArray();
            if (files.Length > 0) SetSignerApk(files[0]);
        }

        private void SetSignerApk(string file)
        {
            if (!File.Exists(file)) return;
            _selectedSignerApkPath = file;
            _signerFileSelectedCard.Visibility = Visibility.Visible;
            _signerSelectedFileName.Text = Path.GetFileName(file);
            double mb = new FileInfo(file).Length / (1024.0 * 1024.0);
            _signerSelectedFileSize.Text = mb.ToString("F2") + " MB";
            _signStandaloneBtn.IsEnabled = true;
        }

        private async Task OnSignStandaloneApkAsync()
        {
            if (string.IsNullOrEmpty(_selectedSignerApkPath) || !File.Exists(_selectedSignerApkPath)) return;

            if(_signing)return;
            _signing=true; _signerDropBorder.IsEnabled=false;
            _signStandaloneBtn.IsEnabled = false;
            _signStandaloneBtn.Content = MakeButtonContent(IconSign, T("SigningBtn"));

            string dir = Path.GetDirectoryName(_selectedSignerApkPath);
            string baseName = Path.GetFileNameWithoutExtension(_selectedSignerApkPath);
            string outApk = Path.Combine(dir, baseName + "_signed.apk");

            _signerLog.Text = string.Format("Target: {0}\nOutput: {1}\n[1/2] cert.jks -> v2...\n", _selectedSignerApkPath, outApk);
            try
            {
                await Task.Run(() => InAppApkSigner.SignWithJks(_selectedSignerApkPath, outApk, _jksPath, JksPassword));
                _signerLog.Text += string.Format("[2/2] ✓ {0}\n➜ {1}\n", T("TagDone"), outApk);
                if (_settings.AutoOpenSignedFolder)
                    Process.Start("explorer.exe", string.Format("/select,\"{0}\"", outApk));
            }
            catch (Exception ex)
            {
                _signerLog.Text += string.Format("❌ [{0}]: {1}\n", T("TagError"), ex.Message);
            }
            finally
            {
                _signing=false; _signerDropBorder.IsEnabled=true;
                _signStandaloneBtn.Content = MakeButtonContent(IconSign, T(_signing ? "SigningBtn" : "SignNowBtn"));
                _signStandaloneBtn.IsEnabled = true;
            }
        }

        // ============================================================ APPS TAB

        private void ScheduleAppsFilter()
        {
            if (_appsFilterTimer == null)
            {
                _appsFilterTimer = new System.Windows.Threading.DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(180)
                };
                _appsFilterTimer.Tick += (s, e) =>
                {
                    _appsFilterTimer.Stop();
                    ApplyAppsFilter();
                };
            }
            _appsFilterTimer.Stop();
            _appsFilterTimer.Start();
        }

        private void OpenTelegramChannel()
        {
            try
            {
                var psi = new ProcessStartInfo(TelegramUrl);
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch
            {
                try { Process.Start(TelegramUrl); } catch { }
            }
        }

        private void ApplyAppsFilter()
        {
            string q = (_appsSearchBox.Text ?? "").Trim();

            var filtered = new List<InstalledApp>();
            foreach (var app in _appsAll)
            {
                if (q.Length > 0
                    && app.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0
                    && app.Package.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                filtered.Add(app);
            }

            string sortTag = _appsSortTag ?? "name";
            filtered.Sort(delegate(InstalledApp a, InstalledApp b)
            {
                if (sortTag == "system" && a.IsSystem != b.IsSystem) return a.IsSystem ? 1 : -1;
                if (sortTag == "package")
                {
                    int byPackage = string.Compare(a.Package, b.Package, StringComparison.OrdinalIgnoreCase);
                    if (byPackage != 0) return byPackage;
                }
                int byName = string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
                if (byName != 0) return byName;
                return string.Compare(a.Package, b.Package, StringComparison.OrdinalIgnoreCase);
            });

            _appsItems = filtered;
            // One ItemsSource swap instead of 2×N collection notifications (300 rows:
            // 15.8 ms vs 19.0 ms; 2000 rows: 22.8 ms vs 38.6 ms — the layout pass is the rest).
            if (_appsList != null) _appsList.ItemsSource = _appsItems;

            if (_appsCountText != null)
                _appsCountText.Text = string.Format(T("AppsCount"), _appsItems.Count, _appsAll.Count);
            if (_appsEmptyHint != null)
            {
                _appsEmptyHint.Text = T("AppsEmpty");
                _appsEmptyHint.Visibility = _appsItems.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private async Task LoadAppsAsync()
        {
            if (_appsLoading) return;
            if (string.IsNullOrEmpty(_selectedSerial))
            {
                _appsStatusText.Text = T("DeviceRequiredMsg");
                return;
            }

            string appsSerial=_selectedSerial;
            _labelJob++;
            _appsLoading = true;
            _appsRefreshBtn.IsEnabled = false;
            _appsStatusText.Text = T("AppsLoading");
            _appsAll = new List<InstalledApp>();
            ApplyAppsFilter();

            bool includeSystem = _appsSystemCheck.IsChecked == true;
            string args = includeSystem ? "shell pm list packages -f" : "shell pm list packages -3 -f";
            Tuple<int, string, string> res;
            try
            {
                res = await Task.Run(() => RunAdb(args, true, true, appsSerial));
                if(appsSerial!=_selectedSerial){_appsLoading=false;_appsRefreshBtn.IsEnabled=true;return;}
            }
            catch (Exception ex)
            {
                // Without this, a failed adb start left _appsLoading true forever and the
                // Apps tab could never refresh again.
                _appsLoading = false;
                _appsRefreshBtn.IsEnabled = true;
                _appsStatusText.Text = string.Format(T("AppActionFailed"), AppsErrorText(ex.Message));
                return;
            }
            var list = AppCatalog.ParsePmList(res.Item2);

            foreach (var app in list)
            {
                string label;
                if (_labelCache.TryGetValue(app.Package, out label) && !string.IsNullOrEmpty(label))
                    app.Name = label;
            }

            _appsAll = list;
            ApplyAppsFilter();
            _appsStatusText.Text = string.Format(T("AppsFound"), list.Count) + "   ·   " + T("AppsActionsHint");
            _appsRefreshBtn.IsEnabled = true;
            _appsLoading = false;

            await ResolveAppNamesAsync(list);
        }

        private async Task ResolveAppNamesAsync(List<InstalledApp> apps)
        {
            var pending = new List<InstalledApp>();
            int job=++_labelJob;
            string targetSerial=_selectedSerial;
            foreach (var app in apps)
            {
                if (string.IsNullOrEmpty(app.ApkPath)) continue;
                if (_labelCache.ContainsKey(app.Package) || _labelMisses.Contains(app.Package)) continue;
                pending.Add(app);
            }
            if (pending.Count == 0) return;

            string tmpDir = Path.Combine(Path.GetTempPath(), "changan-names");
            try { Directory.CreateDirectory(tmpDir); } catch { }
            string localApk = Path.Combine(tmpDir, Guid.NewGuid().ToString("N")+".apk");

            int done = 0;
            foreach (var app in pending)
            {
                if(job!=_labelJob || _currentTabIndex!=2 || _isInstalling || targetSerial!=_selectedSerial){SaveLabelCacheIfDirty();return;}
                done++;
                _appsStatusText.Text = string.Format(T("AppsReadingNames"), done, pending.Count);

                string label = await Task.Run(() =>
                {
                    try
                    {
                        try { File.Delete(localApk); } catch { }
                        var pull = RunAdb(string.Format("pull \"{0}\" \"{1}\"", app.ApkPath, localApk), true, false, targetSerial);
                        if (pull.Item1 != 0 || !File.Exists(localApk)) return null;
                        return ApkLabel.TryRead(localApk);
                    }
                    catch { return null; }
                });

                try { File.Delete(localApk); } catch { }

                if(job!=_labelJob || targetSerial!=_selectedSerial)return;
                if (!string.IsNullOrEmpty(label))
                {
                    app.Name = label;
                    _labelCache[app.Package] = label;
                    _labelCacheDirty = true;
                }
                else
                {
                    // A miss is kept in memory only: persisting it would pin this package to
                    // its prettified name in app_labels.txt after one adb hiccup.
                    _labelMisses.Add(app.Package);
                }
            }

            SaveLabelCacheIfDirty();
            _appsStatusText.Text = string.Format(T("AppsFound"), _appsAll.Count) + "   ·   " + T("AppsActionsHint");
        }

        private void SaveLabelCacheIfDirty()
        {
            if (!_labelCacheDirty) return;
            AppCatalog.SaveLabelCache(_labelCachePath, _labelCache);
            _labelCacheDirty = false;
        }

        // ============================================================ APPS ACTIONS

        private ContextMenu BuildAppsContextMenu()
        {
            var menu = new ContextMenu();
            menu.Items.Add(MakeAppsActionItemAsync(T("AppLaunch"), LaunchSelectedAppAsync));
            menu.Items.Add(MakeAppsActionItemAsync(T("AppForceStop"), ForceStopSelectedAppAsync));
            menu.Items.Add(MakeAppsActionItemAsync(T("AppClearData"), ClearSelectedAppDataAsync));
            menu.Items.Add(new Separator());
            menu.Items.Add(MakeAppsActionItemAsync(T("AppInfo"), ShowSelectedAppInfoAsync));
            menu.Items.Add(MakeAppsActionItem(T("AppCopyPackage"), CopySelectedAppPackage));
            menu.Items.Add(MakeAppsActionItemAsync(T("AppExport"), ExportSelectedAppAsync));
            return menu;
        }

        private static MenuItem MakeAppsActionItemAsync(string header, Func<Task> action)
        {
            var item = new MenuItem { Header = header };
            item.Click += async (s, e) => await action();
            return item;
        }

        private static MenuItem MakeAppsActionItem(string header, Action action)
        {
            var item = new MenuItem { Header = header };
            item.Click += (s, e) => action();
            return item;
        }

        private InstalledApp GetSelectedApp()
        {
            return (_appsList == null) ? null : (_appsList.SelectedItem as InstalledApp);
        }

        /// <summary>Maps raw adb/pm output to a short localized explanation. Never includes the password.</summary>
        private string ExplainAdbError(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string t = raw.ToLowerInvariant();
            if (t.Contains("no_matching_abis") || t.Contains("no matching abis")) return T("ErrNoAbis");
            if (t.Contains("no_certificates") || t.Contains("signatures do not match") ||
                t.Contains("update_incompatible") || t.Contains("certificate")) return T("ErrSignature");
            if (t.Contains("unauthorized")) return T("ErrUnauthorized");
            if (t.Contains("offline")) return T("ErrOffline");
            if (t.Contains("verify password") || t.Contains("password")) return T("ErrPassword");
            return "";
        }

        private string AppsErrorText(string raw)
        {
            string hint = ExplainAdbError(raw);
            if (!string.IsNullOrEmpty(hint)) return hint;
            string oneLine = (raw ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
            if (oneLine.Length > 160) oneLine = oneLine.Substring(0, 160) + "…";
            return oneLine.Length == 0 ? T("AppActionFailedUnknown") : oneLine;
        }

        private async Task LaunchSelectedAppAsync()
        {
            var app = GetSelectedApp();
            if (app == null) return;
            if (string.IsNullOrEmpty(_selectedSerial)) { _appsStatusText.Text = T("DeviceRequiredMsg"); return; }

            _appsStatusText.Text = string.Format(T("AppLaunching"), app.Name);
            string pkg = app.Package;
            var res = await Task.Run(() => RunAdb(string.Format("shell monkey -p {0} -c android.intent.category.LAUNCHER 1", pkg), true, true));
            string outText = (res.Item2 + "\n" + res.Item3).Trim();
            bool ok = res.Item1 == 0
                      && outText.IndexOf("No activities found", StringComparison.OrdinalIgnoreCase) < 0
                      && outText.IndexOf("aborted", StringComparison.OrdinalIgnoreCase) < 0;
            _appsStatusText.Text = ok
                ? string.Format(T("AppLaunched"), app.Name)
                : string.Format(T("AppActionFailed"), AppsErrorText(outText));
        }

        private async Task ForceStopSelectedAppAsync()
        {
            var app = GetSelectedApp();
            if (app == null) return;
            if (string.IsNullOrEmpty(_selectedSerial)) { _appsStatusText.Text = T("DeviceRequiredMsg"); return; }

            string pkg = app.Package;
            var res = await Task.Run(() => RunAdb(string.Format("shell am force-stop {0}", pkg), true, true));
            string outText = (res.Item2 + "\n" + res.Item3).Trim();
            _appsStatusText.Text = res.Item1 == 0
                ? string.Format(T("AppStopped"), app.Name)
                : string.Format(T("AppActionFailed"), AppsErrorText(outText));
        }

        private async Task ClearSelectedAppDataAsync()
        {
            var app = GetSelectedApp();
            if (app == null) return;
            if (string.IsNullOrEmpty(_selectedSerial)) { _appsStatusText.Text = T("DeviceRequiredMsg"); return; }
            if (MessageBox.Show(string.Format(T("ConfirmClearDataMsg"), app.Name), T("ConfirmClearDataTitle"),
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

            string pkg = app.Package;
            var res = await Task.Run(() => RunAdb(string.Format("shell pm clear {0}", pkg), true, true));
            string outText = (res.Item2 + "\n" + res.Item3).Trim();
            _appsStatusText.Text = outText.IndexOf("Success", StringComparison.OrdinalIgnoreCase) >= 0
                ? string.Format(T("AppDataCleared"), app.Name)
                : string.Format(T("AppActionFailed"), AppsErrorText(outText));
        }

        private async Task ExportSelectedAppAsync()
        {
            var app = GetSelectedApp();
            if (app == null) return;
            if (string.IsNullOrEmpty(_selectedSerial)) { _appsStatusText.Text = T("DeviceRequiredMsg"); return; }
            if (string.IsNullOrEmpty(app.ApkPath)) { _appsStatusText.Text = T("AppExportNoPath"); return; }

            string suggested = app.Name;
            foreach (char bad in Path.GetInvalidFileNameChars()) suggested = suggested.Replace(bad, '_');

            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                Title = T("AppExport"),
                FileName = suggested + ".apk",
                DefaultExt = ".apk",
                AddExtension = true,
                Filter = "APK (*.apk)|*.apk"
            };
            if (dlg.ShowDialog(this) != true) return;

            _appsStatusText.Text = string.Format(T("AppExporting"), app.Name);
            string remotePath = app.ApkPath;
            string localPath = dlg.FileName;
            var res = await Task.Run(() => RunAdb(string.Format("pull \"{0}\" \"{1}\"", remotePath, localPath), true, false));

            if (res.Item1 == 0 && File.Exists(localPath))
            {
                long sizeKb = new FileInfo(localPath).Length / 1024;
                _appsStatusText.Text = string.Format(T("AppExportDone"), Path.GetFileName(localPath), sizeKb);
            }
            else
            {
                string outText = (res.Item2 + "\n" + res.Item3).Trim();
                _appsStatusText.Text = string.Format(T("AppActionFailed"), AppsErrorText(outText));
            }
        }

        private async Task ShowSelectedAppInfoAsync()
        {
            var app = GetSelectedApp();
            if (app == null) return;
            if (string.IsNullOrEmpty(_selectedSerial)) { _appsStatusText.Text = T("DeviceRequiredMsg"); return; }

            string pkg = app.Package;
            var res = await Task.Run(() => RunAdb(string.Format("shell am start -a android.settings.APPLICATION_DETAILS_SETTINGS -d package:{0}", pkg), true, true));
            string outText = (res.Item2 + "\n" + res.Item3).Trim();
            bool ok = res.Item1 == 0 && outText.IndexOf("Error", StringComparison.OrdinalIgnoreCase) < 0;
            _appsStatusText.Text = ok
                ? string.Format(T("AppInfoOpened"), app.Name)
                : string.Format(T("AppActionFailed"), AppsErrorText(outText));
        }

        private void CopySelectedAppPackage()
        {
            var app = GetSelectedApp();
            if (app == null) return;
            try
            {
                Clipboard.SetText(app.Package);
                _appsStatusText.Text = string.Format(T("AppPackageCopied"), app.Package);
            }
            catch (Exception ex)
            {
                _appsStatusText.Text = string.Format(T("AppActionFailed"), ex.Message);
            }
        }

        // ============================================================ TOOLS TAB

        // ============================================================ KEYBOARD

        private void OnWindowPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if(_intro!=null){EndIntro();e.Handled=true;return;}
            bool ctrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;

            if (ctrl && e.Key >= Key.D1 && e.Key <= Key.D5)
            {
                SwitchTab((int)e.Key - (int)Key.D1);
                e.Handled = true;
                return;
            }
            if (ctrl && e.Key >= Key.NumPad1 && e.Key <= Key.NumPad5)
            {
                SwitchTab((int)e.Key - (int)Key.NumPad1);
                e.Handled = true;
                return;
            }

            if (e.Key == Key.Escape)
            {
                if (_appsSearchBox != null && Keyboard.FocusedElement == _appsSearchBox && _appsSearchBox.Text.Length > 0)
                {
                    _appsSearchBox.Text = "";
                    e.Handled = true;
                }
                return;
            }

            if (e.Key == Key.Enter && !ctrl)
            {
                object focused = Keyboard.FocusedElement;
                if (focused is TextBox || focused is ComboBox || focused is Button || focused is CheckBox) return;
                if (_currentTabIndex == 0 && _installBtn != null && _installBtn.IsEnabled)
                {
                    e.Handled = true;
                    InstallFromKeyboard();
                }
            }
        }

        private void InstallFromKeyboard()
        {
            var ignored = OnInstallApkAsync();
        }

        private static Style MakeFocusRingStyle()
        {
            var rect = new FrameworkElementFactory(typeof(Rectangle));
            rect.SetValue(Shape.StrokeProperty, BrushHex("#38BDF8"));
            rect.SetValue(Shape.StrokeThicknessProperty, 1.5);
            rect.SetValue(Shape.StrokeDashArrayProperty, new DoubleCollection(new double[] { 2, 2 }));
            rect.SetValue(Rectangle.RadiusXProperty, 4.0);
            rect.SetValue(Rectangle.RadiusYProperty, 4.0);
            rect.SetValue(FrameworkElement.MarginProperty, new Thickness(-3));

            var template = new ControlTemplate(typeof(Control));
            template.VisualTree = rect;

            var style = new Style(typeof(Control));
            style.Setters.Add(new Setter(Control.TemplateProperty, template));
            return style;
        }

        private string AppsSortLabel(string tag)
        {
            if (tag == "package") return T("AppsSortPackage");
            if (tag == "system") return T("AppsSortSystem");
            return T("AppsSortName");
        }

        private void RefreshAppsSortLabels()
        {
            if (_appsSortCombo == null) return;
            _appsSortCombo.ToolTip = T("AppsSortLabel");
            // A fixed width clipped longer translations; size the box to its widest label
            // instead (+ 12 px left inset, 30 px right inset for the chevron and 2 × border).
            double widest = 0;
            var face = new Typeface(new FontFamily(Theme.DisplayFont), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
            foreach (object entry in _appsSortCombo.Items)
            {
                var item = entry as ComboBoxItem;
                if (item == null) continue;
                string label = AppsSortLabel(item.Tag as string);
                item.Content = label;
                var ft = new FormattedText(label, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                                           face, Theme.Type.Body, Brushes.Black, 1.0);
                if (ft.Width > widest) widest = ft.Width;
            }
            _appsSortCombo.Width = Math.Max(176, Math.Ceiling(widest) + 44);
        }

        private bool RequireDevice()
        {
            if (!string.IsNullOrEmpty(_selectedSerial)) return true;
            MessageBox.Show(T("DeviceRequiredMsg"), T("DeviceRequiredTitle"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        private async Task OnTakeScreenshotAsync()
        {
            if (!RequireDevice()) return;
            string dir = Directory.Exists(_settings.ScreenshotFolder)
                ? _settings.ScreenshotFolder
                : Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string outFile = Path.Combine(dir, string.Format("changan_screenshot_{0:yyyyMMdd_HHmmss}.png", DateTime.Now));
            _toolsStatusText.Text = "...";

            var ok = await Task.Run(() =>
            {
                using (var buffer = new MemoryStream())
                {
                    var shot = RunAdb("exec-out screencap -p", true, false, null, 20000, null, buffer);
                    if (shot.Item1 != 0 || buffer.Length < 8 || buffer.GetBuffer()[0] != 137) return false;
                    try { File.WriteAllBytes(outFile, buffer.ToArray()); return true; } catch { return false; }
                }
            });

            _toolsStatusText.Text = ok ? string.Format(T("ScreenshotSaved"), outFile) : T("ScreenshotFailed");
        }

        private async Task OnOpenAndroidSettingsAsync()
        {
            if (!RequireDevice()) return;
            var res = await Task.Run(() => RunAdb("shell am start -a android.settings.SETTINGS", true, true));
            _toolsStatusText.Text = res.Item1 == 0 ? T("SettingsOpened") : ("Error: " + res.Item3);
        }

        private async Task OnRebootHeadunitAsync()
        {
            if (!RequireDevice()) return;
            if (MessageBox.Show(T("ConfirmRebootMsg"), T("ConfirmRebootTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            await Task.Run(() => RunAdb("reboot", true, false));
            _toolsStatusText.Text = T("RebootSent");
        }

        private async Task OnRebootRecoveryAsync()
        {
            if (!RequireDevice()) return;
            if (MessageBox.Show(T("ConfirmRecoveryMsg"), T("ConfirmRecoveryTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            await Task.Run(() => RunAdb("reboot recovery", true, false));
            _toolsStatusText.Text = T("RecoverySent");
        }

        private async Task OnClearCachesAsync()
        {
            if (!RequireDevice()) return;
            var res = await Task.Run(() => RunAdb("shell pm trim-caches 1000M", true, true));
            _toolsStatusText.Text = res.Item1 == 0 ? T("CachesTrimmed") : ("Error: " + res.Item3);
        }

        private async Task OnRestartAdbAsync()
        {
            await Task.Run(() =>
            {
                RunAdb("kill-server", false, false);
                RunAdb("start-server", false, false);
            });
            _toolsStatusText.Text = T("AdbRestarted");
            await RefreshDevicesAsync();
        }

        // ============================================================ SETTINGS TAB

        private void BrowseScreenshotFolder()
        {
            using (var dlg = new System.Windows.Forms.FolderBrowserDialog())
            {
                dlg.SelectedPath = _shotFolderBox.Text;
                if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    _shotFolderBox.Text = dlg.SelectedPath;
            }
        }

        private void SaveSettingsFromUi()
        {
            var langItem = _langCombo.SelectedItem as ComboBoxItem;
            if (langItem != null)
            {
                string lang = langItem.Tag as string;
                if (!string.IsNullOrEmpty(lang)) _settings.Language = lang;
            }

            var modeItem = _signModeCombo.SelectedItem as ComboBoxItem;
            if (modeItem != null && modeItem.Tag is InstallSigningMode)
                _settings.SigningMode = (InstallSigningMode)modeItem.Tag;

            _settings.AutoOpenSignedFolder = _autoOpenCheck.IsChecked == true;
            if (!string.IsNullOrWhiteSpace(_adbPwdBox.Text)) _settings.AdbPassword = _adbPwdBox.Text.Trim();
            if (Directory.Exists(_shotFolderBox.Text)) _settings.ScreenshotFolder = _shotFolderBox.Text.Trim();

            _settings.Save(_baseDir);
            ApplyLocalization();
            _settingsStatusText.Foreground = BrushHex("#4ADE80");
            _quickMode.SelectedIndex=(int)_settings.SigningMode;
            _settingsStatusText.Text = T("SettingsSaved");
        }

        private void ResetSettings()
        {
            _settings = new AppSettings();
            _quickMode.SelectedIndex=0;
            _settings.Save(_baseDir);
            SelectComboByTag(_langCombo, _settings.Language);
            _signModeCombo.SelectedIndex = (int)_settings.SigningMode;
            _autoOpenCheck.IsChecked = _settings.AutoOpenSignedFolder;
            _adbPwdBox.Text = _settings.AdbPassword;
            _shotFolderBox.Text = _settings.ScreenshotFolder;
            ApplyThemeChange();
            _settingsStatusText.Text = T("SettingsReset");
        }

        private void ClearAllLogs()
        {
            _installLogBuffer.Length = 0;
            _installLog.Text = T("InstallReadyLog");
            _signerLog.Text = T("SignerReadyLog");
            _toolsStatusText.Text = T("ToolsReadyStatus");
            _settingsStatusText.Text = T("LogsCleared");
        }

        // ============================================================ DIAGNOSTICS EXPORT

        private async Task SaveDiagnosticsAsync()
        {
            var dlg = new SaveFileDialog
            {
                Filter = "Text (*.txt)|*.txt",
                FileName = string.Format("changan-diagnostics-{0:yyyyMMdd-HHmmss}.txt", DateTime.Now),
                Title = T("DiagSaveBtn")
            };
            if (dlg.ShowDialog() != true) return;

            bool withLogcat = _diagLogcatCheck.IsChecked == true;
            string installLog = _installLogBuffer.ToString();
            if (string.IsNullOrWhiteSpace(installLog)) installLog = _installLog.Text;

            _diagSaveBtn.IsEnabled = false;
            _settingsStatusText.Foreground = BrushHex("#38BDF8");
            _settingsStatusText.Text = "...";

            try
            {
                string report = await Task.Run(() => BuildDiagnosticsReport(withLogcat, installLog));
                File.WriteAllText(dlg.FileName, report, new UTF8Encoding(false));
                _settingsStatusText.Foreground = BrushHex("#4ADE80");
                _settingsStatusText.Text = string.Format(T("DiagSaved"), dlg.FileName);
            }
            catch (Exception ex)
            {
                _settingsStatusText.Foreground = BrushHex("#EF4444");
                _settingsStatusText.Text = string.Format(T("DiagSaveFailed"), ex.Message);
            }
            finally
            {
                _diagSaveBtn.IsEnabled = true;
            }
        }

        /// <summary>Builds a single shareable text report. The ADB password is never written.</summary>
        private string BuildDiagnosticsReport(bool withLogcat, string installLog)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Changan App Installer - diagnostics");
            sb.AppendLine("Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("Version: " + GetAppVersionText());
            sb.AppendLine("OS: " + Environment.OSVersion.VersionString + " (" + (Environment.Is64BitProcess ? "64-bit" : "32-bit") + ")");
            sb.AppendLine("Base dir: " + _baseDir);
            sb.AppendLine("Language: " + _settings.Language);
            sb.AppendLine("Signing mode: " + _settings.SigningMode);
            sb.AppendLine("ADB password: not included");
            sb.AppendLine("Selected device: " + (string.IsNullOrEmpty(_selectedSerial) ? "(none)" : _selectedSerial));
            sb.AppendLine();

            sb.AppendLine("--- Tools ---");
            sb.AppendLine("adb.exe: " + (File.Exists(_adbExe) ? "found (" + _adbExe + ")" : "MISSING (" + _adbExe + ")"));
            sb.AppendLine("cert.jks: " + (File.Exists(_jksPath) ? "found, SHA-256 " + FileSha256(_jksPath) : "MISSING (" + _jksPath + ")"));
            sb.AppendLine();

            sb.AppendLine("--- adb version ---");
            if (File.Exists(_adbExe)) sb.AppendLine(JoinCommand(RunProcess(_adbExe, "version", null)));
            else sb.AppendLine("adb.exe missing");
            sb.AppendLine();

            sb.AppendLine("--- adb devices -l ---");
            sb.AppendLine(JoinCommand(RunAdb("devices -l", false, false)));
            sb.AppendLine();

            if (!string.IsNullOrEmpty(_selectedSerial))
            {
                sb.AppendLine("--- Device properties (" + _selectedSerial + ") ---");
                sb.AppendLine(JoinCommand(RunAdb("shell \"getprop ro.product.manufacturer; getprop ro.product.model; getprop ro.build.version.release; getprop ro.build.version.sdk; getprop ro.product.cpu.abilist; getprop ro.product.cpu.abilist32; getprop ro.product.cpu.abilist64; getprop ro.zygote\"", true, true)));
                sb.AppendLine();
            }

            sb.AppendLine("--- Last install log ---");
            sb.AppendLine(string.IsNullOrWhiteSpace(installLog) ? "(empty)" : installLog.Trim());
            sb.AppendLine();

            if (withLogcat)
            {
                sb.AppendLine("--- logcat (last 300 lines) ---");
                sb.AppendLine(string.IsNullOrEmpty(_selectedSerial)
                    ? "(skipped: no device connected)"
                    : JoinCommand(RunAdb("logcat -d -t 300", true, true)));
            }

            return sb.ToString();
        }

        private static string JoinCommand(Tuple<int, string, string> res)
        {
            if (res == null) return "(no result)";
            var sb = new StringBuilder();
            sb.AppendLine("exit code: " + res.Item1);
            if (!string.IsNullOrEmpty(res.Item2)) sb.AppendLine(res.Item2);
            if (!string.IsNullOrEmpty(res.Item3)) sb.AppendLine("stderr: " + res.Item3);
            return sb.ToString().TrimEnd();
        }

        private static string GetAppVersionText()
        {
            try
            {
                var asm = System.Reflection.Assembly.GetExecutingAssembly();
                var fi = new FileInfo(asm.Location);
                return string.Format("{0} · built {1:yyyy-MM-dd HH:mm} · {2} bytes",
                    asm.GetName().Version, fi.LastWriteTime, fi.Length);
            }
            catch { return "unknown"; }
        }

        private static string FileSha256(string path)
        {
            try
            {
                using (var sha = System.Security.Cryptography.SHA256.Create())
                using (var fs = File.OpenRead(path))
                {
                    byte[] hash = sha.ComputeHash(fs);
                    var sb = new StringBuilder(hash.Length * 2);
                    foreach (byte b in hash) sb.Append(b.ToString("x2"));
                    return sb.ToString();
                }
            }
            catch (Exception ex) { return "n/a (" + ex.Message + ")"; }
        }

        private void UpdateDiagnostics()
        {
            bool adbOk = File.Exists(_adbExe);
            bool certOk = File.Exists(_jksPath);

            _diagAdbText.Text = string.Format("• adb.exe: {0} ({1})", adbOk ? T("Found") : T("Missing"), _adbExe);
            _diagAdbText.Foreground = BrushHex(adbOk ? "#4ADE80" : "#EF4444");

            _diagCertText.Text = string.Format("• cert.jks: {0} ({1})", certOk ? T("Ready") : T("NotReady"), _jksPath);
            _diagCertText.Foreground = BrushHex(certOk ? "#4ADE80" : "#EF4444");
        }
    }
}
