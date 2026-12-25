# Changan App Installer

**735 · v2.0.0** · [Release notes](https://github.com/mintess-jpg/Changan-App-Installer/releases/tag/v2.0.0) · [GPL-3.0](LICENSE) · [Telegram](https://t.me/changan_club_101)

Install APKs on Changan head units over USB, sign them locally, browse installed apps and capture screenshots. The interface supports Azerbaijani, Russian and English.

| Download | Quick start |
|---|---|
| [Windows ZIP](https://github.com/mintess-jpg/Changan-App-Installer/releases/download/v2.0.0/Changan-App-Installer-v2.0.0.zip) | Extract all files and run **Changan App Installer.exe** on Windows 10/11. |
| [Linux DEB · Preview](https://github.com/mintess-jpg/Changan-App-Installer/releases/download/v2.0.0/changan735_2.0.0-1_amd64.deb) | On Mint, Ubuntu, Kubuntu, Xubuntu, Debian or Kali run **sudo apt install ./changan735_2.0.0-1_amd64.deb**. |
| [Linux portable · Preview](https://github.com/mintess-jpg/Changan-App-Installer/releases/download/v2.0.0/Changan735-linux-x64.tar.gz) | Install **android-tools** on Fedora or CachyOS, extract and run **./start.sh**. |

Linux requires x86-64, glibc, ICU, X11 or XWayland and system ADB. Native Linux and vehicle testing are pending. See [Linux setup](linux/README.txt) for USB permissions.

![Windows dashboard](assets/windows-v2.png)

### Connect and install

1. Park the vehicle, enable USB debugging and use a data cable. Approve the computer on the head unit.
2. Refresh, select the device and connect. Check the model on the dashboard.
3. Add trusted APKs and choose standard or streaming installation. Use signing only if required. The bundled compatibility key is publicly distributed and cannot establish publisher identity.
4. Use Apps to launch, inspect or export packages. Clearing app data removes its local settings and files.

**AZ** — Arxivi tam açın. USB sazlamasına icazə verin, cihazı seçib qoşulun və APK fayllarını əlavə edin.

**RU** — Распакуйте архив целиком. Разрешите отладку по USB, выберите устройство, подключитесь и добавьте APK.

![Linux preview](assets/linux-v2.png)

### Build from source

**Windows** — run `src\build.bat` with .NET Framework 4.8 installed. For USB support copy the tools directory from the Windows release into the repository root.

**Linux** — with the .NET 8 SDK, run from the repository root

~~~sh
cd linux
dotnet publish -c Release -r linux-x64 --self-contained true -o portable -p:DebugType=None -p:DebugSymbols=false
node package.cjs
~~~

For APK signing and release packaging, copy cert.jks from the official ZIP to the repository root before building. Keep it out of Git. The packaging script requires Node.js 18 or newer.

### License

Copyright 735. The application code is licensed under [GPL-3.0-only](LICENSE), without warranty. Geist fonts use the [OFL](fonts/OFL.txt). Third-party dependencies, vehicle imagery and trademarks retain their respective rights. See [vehicle sources](references/vehicle-sources.txt).
