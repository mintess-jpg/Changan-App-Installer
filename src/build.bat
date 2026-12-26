@echo off
setlocal
set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "WPF=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"
set "OUT=%~dp0..\Changan App Installer.exe"
set "ICON=%~dp0app.ico"

"%CSC%" /nologo /resource:"%~dp0vehicles\0.png",vehicle0 /resource:"%~dp0..\linux\assets\trace0.png",trace0 /resource:"%~dp0..\linux\assets\trace1.png",trace1 /resource:"%~dp0..\linux\assets\trace2.png",trace2 /resource:"%~dp0..\linux\assets\trace3.png",trace3 /resource:"%~dp0..\linux\assets\trace4.png",trace4 /resource:"%~dp0..\linux\assets\trace5.png",trace5 /resource:"%~dp0..\linux\assets\trace6.png",trace6 /resource:"%~dp0..\linux\assets\trace7.png",trace7 /resource:"%~dp0..\linux\assets\trace8.png",trace8 /resource:"%~dp0..\linux\assets\trace9.png",trace9 /resource:"%~dp0..\linux\assets\trace10.png",trace10 /resource:"%~dp0..\linux\assets\trace11.png",trace11 /resource:"%~dp0..\linux\assets\trace12.png",trace12 /resource:"%~dp0..\linux\assets\trace13.png",trace13 /resource:"%~dp0..\linux\assets\trace14.png",trace14 /resource:"%~dp0..\linux\assets\trace15.png",trace15 /resource:"%~dp0..\linux\assets\trace16.png",trace16 /resource:"%~dp0..\linux\assets\trace17.png",trace17 /resource:"%~dp0..\linux\assets\trace18.png",trace18 /resource:"%~dp0..\linux\assets\trace19.png",trace19 /resource:"%~dp0..\linux\assets\trace20.png",trace20 /resource:"%~dp0..\linux\assets\trace21.png",trace21 /resource:"%~dp0..\linux\assets\trace22.png",trace22 /resource:"%~dp0..\linux\assets\trace23.png",trace23 /resource:"%~dp0..\linux\assets\trace24.png",trace24 /resource:"%~dp0..\linux\assets\trace25.png",trace25 /resource:"%~dp0..\linux\assets\trace26.png",trace26 /resource:"%~dp0..\linux\assets\trace27.png",trace27 /resource:"%~dp0..\linux\assets\trace28.png",trace28 /resource:"%~dp0..\linux\assets\trace29.png",trace29 /resource:"%~dp0..\linux\assets\trace30.png",trace30 /resource:"%~dp0..\linux\assets\trace31.png",trace31 /resource:"%~dp0..\linux\assets\trace32.png",trace32 /resource:"%~dp0..\linux\assets\trace33.png",trace33 /resource:"%~dp0..\linux\assets\trace34.png",trace34 /target:winexe /optimize+ /win32icon:"%ICON%" /win32manifest:"%~dp0app.manifest" /out:"%OUT%" ^
  /r:"%WPF%\PresentationFramework.dll" ^
  /r:"%WPF%\PresentationCore.dll" ^
  /r:"%WPF%\WindowsBase.dll" ^
  /r:System.Xaml.dll ^
  /r:System.Windows.Forms.dll ^
  /r:System.Drawing.dll ^
  /r:System.Core.dll ^
  /r:System.Net.Http.dll /r:System.Runtime.Serialization.dll /r:System.IO.Compression.FileSystem.dll "%~dp0Updates.cs" "%~dp0UpdatePanel.cs" "%~dp0DeviceProfile.cs" "%~dp0AssemblyInfo.cs" "%~dp0Program.cs" "%~dp0MainWindow.cs" "%~dp0Dashboard.cs" "%~dp0Intro.cs" "%~dp0SignPromptDialog.cs" "%~dp0InAppApkSigner.cs" "%~dp0Compatibility.cs" "%~dp0ApkLabel.cs" "%~dp0ApkInspector.cs" "%~dp0AppCatalog.cs" "%~dp0FlagIcons.cs" "%~dp0Localization.cs" "%~dp0AppSettings.cs" "%~dp0DarkTheme.cs" "%~dp0Theme.cs"

if %ERRORLEVEL% neq 0 (
    echo Build failed!
    exit /b 1
)
echo Built successfully: %OUT%
