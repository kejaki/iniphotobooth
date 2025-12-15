# Panduan Deployment PhotoBooth Application

Panduan lengkap untuk deployment aplikasi PhotoBooth ke mesin Windows production.

---

## 📋 Prasyarat

### Development Machine (Untuk Build)
- **Visual Studio 2022** atau **.NET 8 SDK**
- **Windows 10/11** (untuk compile WPF)
- Akses ke source code PhotoBooth

### Target Machine (Production/Kiosk)
- **Windows 10/11** (64-bit)
- **.NET 8 Runtime** (jika framework-dependent) ATAU tidak perlu (jika self-contained)
- **Printer drivers** (jika menggunakan fitur print)
- **Camera drivers/SDKs** (Canon EDSDK/Nikon SDK jika pakai DSLR)

---

## 🚀 Metode 1: Self-Contained Deployment (Recommended untuk Kiosk)

Aplikasi dikemas dengan semua dependency termasuk .NET Runtime. **Tidak perlu install .NET di target machine**.

### Langkah 1: Build Release di Visual Studio

```powershell
# Di folder project PhotoBooth
cd /path/to/iniphotobooth

# Build self-contained untuk Windows 64-bit
dotnet publish src/PhotoBooth.UI.Kiosk/PhotoBooth.UI.Kiosk.csproj `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -o ./publish/win-x64
```

### Langkah 2: Hasil Build

Output ada di folder `publish/win-x64/`:
```
publish/win-x64/
├── PhotoBooth.UI.Kiosk.exe       # 🎯 EXECUTABLE UTAMA
├── appsettings.json               # Konfigurasi
├── *.dll                          # Dependencies
└── runtimes/                      # Native libraries (OpenCV, dll)
```

### Langkah 3: Deploy ke Target Machine

1. **Copy seluruh folder** `publish/win-x64/` ke komputer kiosk (misal: `C:\PhotoBooth\`)
2. **Jalankan** `PhotoBooth.UI.Kiosk.exe`
3. Done! Tidak perlu install .NET Runtime

**Keuntungan**:
✅ Tidak perlu install .NET di target machine  
✅ Portabel - bisa di USB drive  
✅ Versi .NET terisolasi (tidak konflik dengan aplikasi lain)

**Kekurangan**:
❌ Ukuran file besar (~150-200 MB)

---

## 🚀 Metode 2: Framework-Dependent Deployment

Aplikasi bergantung pada **.NET 8 Runtime** yang sudah terinstall di target machine.

### Langkah 1: Build

```powershell
dotnet publish src/PhotoBooth.UI.Kiosk/PhotoBooth.UI.Kiosk.csproj `
    -c Release `
    -r win-x64 `
    --self-contained false `
    -o ./publish/framework-dependent
```

### Langkah 2: Install .NET Runtime di Target Machine

Download dan install:
- **.NET 8 Desktop Runtime** dari https://dotnet.microsoft.com/download/dotnet/8.0

### Langkah 3: Deploy

Copy folder `publish/framework-dependent/` ke target machine dan jalankan EXE.

**Keuntungan**:
✅ Ukuran file kecil (~10-20 MB)  
✅ Update .NET Runtime tidak perlu redeploy aplikasi

**Kekurangan**:
❌ Perlu install .NET Runtime di setiap mesin

---

## 📦 Metode 3: Membuat Installer (Production Grade)

Untuk distribusi profesional, gunakan installer.

### Option A: Inno Setup (Free & Simple)

#### Install Inno Setup
Download dari: https://jrsoftware.org/isdl.php

#### Buat Script Installer

Buat file `photobooth-installer.iss`:

```iss
[Setup]
AppName=PhotoBooth Professional
AppVersion=1.0.0
AppPublisher=Your Company Name
DefaultDirName={autopf}\PhotoBooth
DefaultGroupName=PhotoBooth
OutputDir=installer
OutputBaseFilename=PhotoBooth-Setup-v1.0.0
Compression=lzma2
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=admin

[Languages]
Name: "indonesian"; MessagesFile: "compiler:Languages\Indonesian.isl"

[Tasks]
Name: "desktopicon"; Description: "Buat shortcut di Desktop"; GroupDescription: "Shortcut:"
Name: "autostart"; Description: "Jalankan otomatis saat Windows startup"; GroupDescription: "Startup:"

[Files]
; Copy semua file dari publish folder
Source: "publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\PhotoBooth"; Filename: "{app}\PhotoBooth.UI.Kiosk.exe"
Name: "{autodesktop}\PhotoBooth"; Filename: "{app}\PhotoBooth.UI.Kiosk.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\PhotoBooth.UI.Kiosk.exe"; Description: "Jalankan PhotoBooth"; Flags: nowait postinstall skipifsilent

[Registry]
; Auto-start jika dipilih
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "PhotoBooth"; ValueData: """{app}\PhotoBooth.UI.Kiosk.exe"""; Flags: uninsdeletevalue; Tasks: autostart
```

#### Compile Installer

1. Buka Inno Setup Compiler
2. Load file `photobooth-installer.iss`
3. Build → Compile
4. Installer akan dibuat di folder `installer/PhotoBooth-Setup-v1.0.0.exe`

### Option B: WiX Toolset (Advanced)

Untuk enterprise deployment dengan MSI installer.

```powershell
# Install WiX
dotnet tool install --global wix

# Buat MSI installer (advanced, perlu WiX configuration XML)
```

---

## ⚙️ Konfigurasi Kiosk Mode

Untuk mode kiosk yang otomatis start dan fullscreen:

### 1. Auto-Start dengan Registry

Buat file `setup-autostart.bat`:

```batch
@echo off
echo Mengatur PhotoBooth untuk auto-start...

reg add "HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Run" ^
    /v "PhotoBooth" ^
    /t REG_SZ ^
    /d "C:\PhotoBooth\PhotoBooth.UI.Kiosk.exe" ^
    /f

echo Auto-start berhasil dikonfigurasi!
pause
```

Jalankan sebagai **Administrator**.

### 2. Windows Kiosk Mode (Assigned Access)

Untuk lock mesin ke aplikasi PhotoBooth saja:

```powershell
# Buat kiosk user
net user KioskUser /add /passwordreq:no

# Set aplikasi sebagai Assigned Access (Windows Settings)
# Settings > Accounts > Family & other users > Set up assigned access
```

### 3. Fullscreen & Auto-Hide Taskbar

Edit `appsettings.json`:

```json
{
  "UI": {
    "StartFullscreen": true,
    "HideTaskbar": true,
    "DisableAltF4": true,
    "DisableWindowsKey": true
  }
}
```

---

## 🔧 Deployment Checklist

### Pre-Deployment
- [ ] Build dalam mode **Release** (bukan Debug)
- [ ] Test aplikasi di development machine
- [ ] Pastikan semua NuGet packages ter-restore
- [ ] Verifikasi semua DLL native (OpenCV, Canon EDSDK) ada di output

### Deployment Process
- [ ] Copy build output ke target machine
- [ ] Install printer drivers (jika pakai print)
- [ ] Install camera SDK/drivers (Canon/Nikon)
- [ ] Konfigurasi `appsettings.json` untuk production
- [ ] Test koneksi kamera
- [ ] Test koneksi printer
- [ ] Setup auto-start (optional)

### Post-Deployment
- [ ] Test full workflow (capture → review → print)
- [ ] Verifikasi cloud upload (jika pakai)
- [ ] Check error logs di `logs/` folder
- [ ] Setup monitoring (optional)

---

## 📂 Struktur Folder Production

```
C:\PhotoBooth\                        # Installation folder
├── PhotoBooth.UI.Kiosk.exe          # Main executable
├── appsettings.json                  # Configuration
├── appsettings.Production.json       # Production config (override)
├── *.dll                             # Dependencies
├── runtimes\                         # Native libraries
│   ├── win-x64\
│   └── ...
├── assets\                           # Images, overlays, backgrounds
│   ├── backgrounds\
│   ├── overlays\
│   └── templates\
├── logs\                             # Application logs
└── temp\                             # Temporary captured images
```

---

## 🔐 Security & Hardening (untuk Kiosk)

### 1. Disable Windows Features

```powershell
# Disable Task Manager
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Policies\System" /v DisableTaskMgr /t REG_DWORD /d 1 /f

# Disable Registry Editor
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Policies\System" /v DisableRegistryTools /t REG_DWORD /d 1 /f
```

### 2. Auto-Restart on Crash

Buat `watchdog.bat`:

```batch
@echo off
:start
echo Starting PhotoBooth...
"C:\PhotoBooth\PhotoBooth.UI.Kiosk.exe"
echo PhotoBooth crashed, restarting in 5 seconds...
timeout /t 5
goto start
```

Set watchdog.bat sebagai startup program.

---

## 🐛 Troubleshooting Deployment

### Error: "The application requires .NET 8"
**Solusi**: Install .NET 8 Desktop Runtime dari Microsoft

### Error: Camera tidak terdeteksi
**Solusi**: 
- Install Canon EDSDK atau Nikon SDK
- Pastikan camera dalam mode PTP/PC (bukan Movie mode)
- Check USB cable

### Error: DLL not found (OpenCV, dll)
**Solusi**: 
- Pastikan publish dengan `--self-contained true`
- Copy manual native DLL ke folder executable

### Error: Print gagal
**Solusi**:
- Install driver printer
- Test print dari Windows Print Test Page
- Check appsettings.json untuk printer name

---

## 📊 Performance Optimization

### 1. Pre-compile Images (Ahead of Time)

```powershell
# .NET Native Image Generator untuk startup lebih cepat
cd C:\PhotoBooth
ngen install PhotoBooth.UI.Kiosk.exe
```

### 2. Disable Windows Effects

Untuk performance maksimal di kiosk:
- Disable Windows Aero/transparency
- Set visual effects ke "Best Performance"
- Disable Windows Defender real-time scanning untuk folder PhotoBooth

---

## 🔄 Update & Maintenance

### Update Aplikasi (Over-the-Air)

Buat simple update script `update.bat`:

```batch
@echo off
echo Downloading update...
powershell -Command "Invoke-WebRequest -Uri 'https://yourserver.com/photobooth-latest.zip' -OutFile 'update.zip'"

echo Stopping PhotoBooth...
taskkill /F /IM PhotoBooth.UI.Kiosk.exe

echo Installing update...
powershell -Command "Expand-Archive -Path 'update.zip' -DestinationPath 'C:\PhotoBooth\' -Force"

echo Starting PhotoBooth...
start "" "C:\PhotoBooth\PhotoBooth.UI.Kiosk.exe"

echo Update complete!
del update.zip
```

---

## 📞 Support & Monitoring

### Remote Monitoring Setup

Install **TeamViewer** atau **AnyDesk** untuk remote support:
- Setup unattended access
- Save connection ID untuk support

### Log Monitoring

Logs disimpan di `C:\PhotoBooth\logs\photobooth-{date}.log`

Setup Windows Task Scheduler untuk auto-email logs setiap hari.

---

## ✅ Quick Deployment Commands

### One-liner untuk build dan zip:

```powershell
# Build self-contained dan compress ke ZIP
dotnet publish -c Release -r win-x64 --self-contained true -o ./publish/win-x64 && `
Compress-Archive -Path ./publish/win-x64/* -DestinationPath ./photobooth-v1.0.0.zip -Force

# Upload ke server (optional)
# scp photobooth-v1.0.0.zip user@server:/downloads/
```

### Deploy via USB:

1. Copy `photobooth-v1.0.0.zip` ke USB drive
2. Extract di target machine ke `C:\PhotoBooth\`
3. Jalankan `PhotoBooth.UI.Kiosk.exe`

---

**Deployment siap! 🚀**
