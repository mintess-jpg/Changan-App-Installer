**Changan App Installer** v2.0.0 — Windows and Linux Preview. The application source is now available under GPL-3.0-only.

### Assets

| File | What it is |
|---|---|
| `Changan-App-Installer-v2.0.0.zip` | Portable Windows app with ADB |
| `changan735_2.0.0-1_amd64.deb` | Linux Preview for Debian, Ubuntu, Mint, Kubuntu, Xubuntu and Kali |
| `Changan735-linux-x64.tar.gz` | Portable Linux Preview for Fedora, CachyOS and other glibc desktops |

### What changed

- **New desktop design.** All five tabs share the 735 styling. Mint is the default accent, with Ember, Rose and Gold available in Settings. The Windows window icon follows your accent.
- **Vehicle preview.** The dashboard selects from 35 sketches using the connected model. You can override the selection and turn off the startup animation.
- **USB installation.** Streaming sends only APK bytes to `exec-out`. A failed standard transfer can retry once after checking the selected device. Long-running ADB commands have timeouts.
- **Open source.** Windows and Linux share the APK signer, label reader and translations. Linux includes the .NET runtime and uses system ADB.

### Azərbaycanca — v2.0.0-da nə dəyişdi

- **Yeni görünüş.** Beş bölmə 735 dizaynına keçdi. Əsas rəng nanə yaşılıdır. Ayarlarda daha üç rəng seçə bilərsiniz. Windows pəncərəsinin ikonu seçilən rəngə uyğunlaşır.
- **Avtomobil eskizləri.** Proqram qoşulan modelə uyğun 35 eskizdən birini göstərir. Modeli əl ilə seçmək və açılış animasiyasını söndürmək mümkündür.
- **USB ilə quraşdırma.** `exec-out` yalnız APK baytlarını ötürür. Standart köçürmə zamanı yazma xətası baş verərsə, proqram cihazı yoxlayıb bir dəfə yenidən cəhd edir.
- **Açıq mənbə və Linux.** Hər iki versiyanın kodu GPL-3.0 ilə açıldı. Linux sınaq versiyası DEB və portativ arxiv şəklində təqdim olunur.

### По-русски — что изменилось в v2.0.0

- **Интерфейс.** Все пять вкладок оформлены в стиле 735. По умолчанию выбран мятный цвет. Доступны ещё три варианта. Значок окна Windows меняется вместе с цветом.
- **Автомобиль.** Программа выбирает один из 35 эскизов по модели подключённого автомобиля. Модель можно выбрать вручную, а заставку отключить.
- **Установка по USB.** В поток `exec-out` поступают только байты APK. При ошибке записи в стандартном режиме программа проверяет выбранное устройство и повторяет передачу один раз.
- **Открытый код и Linux.** Исходный код обеих версий опубликован под GPL-3.0. Предварительная версия для Linux доступна в пакете DEB и переносимом архиве.

### Install

1. **Windows** — extract the entire ZIP and run `Changan App Installer.exe`.
2. **Debian family** — run `sudo apt install ./changan735_2.0.0-1_amd64.deb`, then launch `changan735`.
3. **Portable Linux** — install `adb` (Debian family) or `android-tools` (Fedora, Arch and CachyOS). Extract the archive and run `./start.sh` as a regular user.
4. Connect by USB, approve debugging on the head unit, refresh the device list and select your vehicle.

### Requirements

Windows 10/11 x64 with .NET Framework 4.8 or Linux x86-64 with glibc, ICU, X11 or XWayland and ADB. USB data cable required.

**Linux Preview** was cross-built. Native Linux and physical head-unit testing are pending.

### Checksums (SHA-256)

~~~text
031dc8f6345980d7206eb9d779e8bb4c09593407b9398100bfd1d2299880f119  Changan-App-Installer-v2.0.0.zip
37f26abae2c7261470e86ff0b0bc8426126028ed16c7e246bb889645f24c5054  changan735_2.0.0-1_amd64.deb
d05518bb08f83317ed97c386c97091634a6a5fa862c96037bcd0419012a0bbbc  Changan735-linux-x64.tar.gz
~~~
