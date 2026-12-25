735   /   Changan App Installer   /   Linux x86-64   /   2.1.0 Beta 2

AZ  APK əlavə edin və faylın yanındakı Yoxla düyməsinə basın.
EN  Add an APK and click Inspect next to the file.
RU  Добавьте APK и нажмите Проверить рядом с файлом.

AZ  Arxivi açın və ./start.sh faylını işə salın. USB üçün sistemdə adb olmalıdır.
    Cihaz görünmürsə, USB sazlamasını, icazələri və adb devices nəticəsini yoxlayın.
    Tətbiqi adi istifadəçi kimi başladın. İmzalama üçün cert.jks proqramın yanında qalmalıdır.
EN  Extract, then run ./start.sh as your normal desktop user. Keep all files together.
RU  Распакуйте архив и запустите ./start.sh без sudo. Для USB нужен системный adb.

Linux Mint, Ubuntu, Kubuntu, Xubuntu, Debian, Kali
    sudo apt install adb
    Or install the local package with sudo apt install ./changan735_2.1.0-2_amd64.deb
Fedora
    sudo dnf install android-tools
CachyOS / Arch
    sudo pacman -S android-tools

Run adb devices -l and confirm USB debugging on the head unit. If permission is
denied, install your distribution's Android udev rules, reconnect and check again.
The .deb installs a desktop launcher and the command changan735.
Remove the .deb with sudo apt remove changan735.

Requires a graphical desktop with X11 or XWayland, glibc, libX11, libICE,
libSM, fontconfig, libstdc++, zlib, OpenSSL and ICU. No separate .NET or Java
installation. On KDE or Wayland, check that the desktop file portal is running.
Settings are stored in $XDG_CONFIG_HOME/changan735/settings.json or under ~/.config.
Use --smoke with Changan735 in a graphical session to check the five tabs without ADB.
This is a cross-built preview, pending real Linux and vehicle testing.
