<div align="center">

<img src="assets/logo.png" width="96" alt="Changan App Installer">

# Changan Tətbiq Quraşdırıcısı

**APK Signer &amp; ADB Installer for Changan / Qiyuan head units (Android 9)**

[![Release](https://img.shields.io/badge/release-v1.0.0-F08A3C?style=flat-square)](https://github.com/mintess-jpg/Changan-APK-Installer-Release/releases/latest)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-2C261C?style=flat-square)](#requirements)
[![Build](https://img.shields.io/badge/source-closed%20%C2%B7%20binary%20only-877D6A?style=flat-square)](#license)
[![Telegram](https://img.shields.io/badge/Telegram-changan__club__101-2AABEE?style=flat-square&logo=telegram&logoColor=white)](https://t.me/changan_club_101)

</div>

---

## ▶ Promo — 20 seconds

https://github.com/mintess-jpg/Changan-APK-Installer-Release/releases/download/v1.0.0/promo.mp4

![Changan App Installer — 20 second promo](assets/promo-preview.gif)

---

## What it is

A single-file Windows utility for **Changan / Qiyuan** head units running **Android 9**. It installs
APKs over USB ADB, re-signs them in-app with the Changan vendor certificate so the head unit
accepts them, and gives you a real view of everything already installed on the unit.

No Java, no Android SDK, no `apksigner`, no installer. One executable, the bundled `adb`, and the
vendor certificate — nothing else to set up.

## Features

- **Batch APK installation** — queue several APKs in one go and install them in order, with a live
  terminal log for every step.
- **Changan system certificate signing** — re-signs APKs in-app with `cert.jks` using **APK Signature
  Scheme v2**, implemented in pure C#. No Java runtime required.
- **Wireless or USB ADB connection** — pick the device from the list, connect, and the app handles the
  head unit's ADB password prompt.
- **Automatic permissions (`-g`)** — grant all runtime permissions during install, so apps don't ask
  for them one by one on the unit.
- **Reinstall / update (`-r`)** — update an existing app in place, keeping its data.
- **Light &amp; dark themes** — the full Ember / Ash interface in both, with per-monitor DPI support so
  text stays sharp on 100 % – 200 % displays.
- **Built-in installation terminal** — every `adb` step printed as it happens, with one-click copy.
- **Installed apps browser** — real application names read from each `base.apk`, live search, sorting,
  launch, force stop, clear data and APK export.
- **Maintenance tools** — screenshot, Android settings, reboot and cache trim on the unit.
- **AZ · RU · EN interface** — Azerbaijani, Russian and English.

## Screenshots

| Dark | Light |
|:---:|:---:|
| <img src="assets/screenshot-dark.png" alt="Dark theme"> | <img src="assets/screenshot-light.png" alt="Light theme"> |

## Download &amp; installation

1. Open the **[Releases](https://github.com/mintess-jpg/Changan-APK-Installer-Release/releases/latest)** page.
2. Download **`Changan-Tetbiq-Qurasdiricisi-v1.0.0.zip`**.
3. **Extract the whole archive** — `tools\`, `fonts\`, `cert.jks` and the executable must stay in the
   same folder.
4. Run **`Changan App Installer.exe`**. Nothing is installed system-wide; settings are written to
   `app_settings.json` next to the executable.

## Usage

1. On the head unit: enable **USB debugging** (Settings → About → tap build number 7×, then Developer
   options → USB debugging) and connect the USB data cable.
2. In the app: press **Refresh**, select your unit, then **Connect**. If the unit asks for the ADB
   password, the app sends it automatically.
3. **APK Quraşdır** tab — add one or more APKs, choose the options, press **APK-ları Quraşdır** and
   follow the terminal.
4. **APK İmzala** tab — drop an APK to re-sign it with the vendor certificate. The signed file is
   written next to the original as `<name>_signed.apk`.
5. **Tətbiqlər** tab — browse everything installed on the unit; right-click a row to launch, force
   stop, clear data or export the APK.

> Tip: `Ctrl+1…5` switches tabs, `Enter` starts an install, `Esc` clears the apps search.

## Requirements

- Windows 10 or Windows 11 (x64). .NET Framework 4.8 is built into Windows — no runtime to install.
- A USB **data** cable (charge-only cables are the most common cause of "device not found").
- USB debugging enabled on the head unit.

## What's inside the archive

```
Changan App Installer.exe    the application
tools\                       bundled adb 1.0.41 (required)
fonts\                       Geist / Geist Mono (the app's typography)
cert.jks                     Changan vendor certificate used for re-signing
app.ico, logo.png            branding assets
README.txt                   quick start (EN / AZ / RU)
```

**SHA-256** of `Changan-Tetbiq-Qurasdiricisi-v1.0.0.zip`:

```
d9b1a628e142f1dbef36289d7183ea1873644a93dbb7e6ff40807250b564dd11
```

## Azərbaycanca

**Changan Tətbiq Quraşdırıcısı** — Android 9 ilə işləyən Changan / Qiyuan avtomobil ekranları üçün
Windows proqramıdır. USB (və ya simsiz ADB) vasitəsilə APK quraşdırır, tətbiqləri Changan vendor
sertifikatı ilə yenidən imzalayır (APK Signature Scheme v2, Java tələb etmir), ekranda quraşdırılmış
bütün tətbiqləri real adları ilə göstərir və texniki xidmət alətləri (ekran şəkli, Android
tənzimləmələri, yenidən başlatma, keş təmizləmə) təqdim edir. Proqram quraşdırma tələb etmir — arxivi
açıb `Changan App Installer.exe` faylını işə salmaq kifayətdir. İnterfeys Azərbaycan, Rus və İngilis
dillərindədir; açıq və tünd mövzular mövcuddur.

**Quraşdırma:** [Releases](https://github.com/mintess-jpg/Changan-APK-Installer-Release/releases/latest)
səhifəsindən ZIP faylını endirin → arxivi tam açın → `Changan App Installer.exe`-ni işə salın →
avtomobil ekranında USB debugging-i aktiv edin və USB kabel ilə qoşulun.

## License

**Proprietary — closed source. All rights reserved. Distributed as compiled binary only.**

This repository contains documentation, preview media and compiled release artifacts. No source code
is published or licensed. Redistribution of the unmodified release archive is permitted for personal
use; reverse engineering, decompilation, modification and re-upload of modified builds are not.

<div align="center">
<sub><b>by 735</b> · <a href="https://t.me/changan_club_101">t.me/changan_club_101</a></sub>
</div>
