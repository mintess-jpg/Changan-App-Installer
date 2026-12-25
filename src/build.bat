@echo off
setlocal
set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "WPF=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"
set "OUT=%~dp0..\Changan App Installer.exe"
set "ICON=%~dp0app.ico"

"%CSC%" /nologo /resource:"%~dp0vehicles\0.png",vehicle0 /resource:"%~dp0vehicles\1.png",vehicle1 /resource:"%~dp0vehicles\2.png",vehicle2 /resource:"%~dp0vehicles\3.png",vehicle3 /resource:"%~dp0vehicles\4.png",vehicle4 /resource:"%~dp0vehicles\5.png",vehicle5 /resource:"%~dp0vehicles\6.jpg",vehicle6 /resource:"%~dp0vehicles\7.png",vehicle7 /resource:"%~dp0vehicles\8.png",vehicle8 /resource:"%~dp0vehicles\9.png",vehicle9 /resource:"%~dp0vehicles\10.png",vehicle10 /resource:"%~dp0vehicles\11.png",vehicle11 /resource:"%~dp0vehicles\12.png",vehicle12 /resource:"%~dp0vehicles\13.png",vehicle13 /resource:"%~dp0vehicles\14.png",vehicle14 /resource:"%~dp0vehicles\15.png",vehicle15 /resource:"%~dp0vehicles\16.png",vehicle16 /resource:"%~dp0vehicles\17.png",vehicle17 /resource:"%~dp0vehicles\18.png",vehicle18 /resource:"%~dp0vehicles\19.png",vehicle19 /resource:"%~dp0vehicles\20.png",vehicle20 /resource:"%~dp0vehicles\21.png",vehicle21 /resource:"%~dp0vehicles\22.png",vehicle22 /resource:"%~dp0vehicles\23.png",vehicle23 /resource:"%~dp0vehicles\24.png",vehicle24 /resource:"%~dp0vehicles\25.png",vehicle25 /resource:"%~dp0vehicles\26.png",vehicle26 /resource:"%~dp0vehicles\27.png",vehicle27 /resource:"%~dp0vehicles\28.png",vehicle28 /resource:"%~dp0vehicles\29.png",vehicle29 /resource:"%~dp0vehicles\30.png",vehicle30 /resource:"%~dp0vehicles\31.png",vehicle31 /resource:"%~dp0vehicles\32.png",vehicle32 /resource:"%~dp0vehicles\33.png",vehicle33 /resource:"%~dp0vehicles\34.png",vehicle34 /target:winexe /optimize+ /win32icon:"%ICON%" /win32manifest:"%~dp0app.manifest" /out:"%OUT%" ^
  /r:"%WPF%\PresentationFramework.dll" ^
  /r:"%WPF%\PresentationCore.dll" ^
  /r:"%WPF%\WindowsBase.dll" ^
  /r:System.Xaml.dll ^
  /r:System.Windows.Forms.dll ^
  /r:System.Drawing.dll ^
  /r:System.Core.dll ^
  "%~dp0DeviceProfile.cs" "%~dp0AssemblyInfo.cs" "%~dp0Program.cs" "%~dp0MainWindow.cs" "%~dp0Dashboard.cs" "%~dp0Intro.cs" "%~dp0SignPromptDialog.cs" "%~dp0InAppApkSigner.cs" "%~dp0ApkLabel.cs" "%~dp0ApkInspector.cs" "%~dp0AppCatalog.cs" "%~dp0FlagIcons.cs" "%~dp0Localization.cs" "%~dp0AppSettings.cs" "%~dp0DarkTheme.cs" "%~dp0Theme.cs"

if %ERRORLEVEL% neq 0 (
    echo Build failed!
    exit /b 1
)
echo Built successfully: %OUT%
