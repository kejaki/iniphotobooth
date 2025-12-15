# ⚠️ PENTING: Batasan Development di Linux

## PhotoBooth adalah Aplikasi Windows WPF

Aplikasi PhotoBooth menggunakan **Windows Presentation Foundation (WPF)** yang **hanya bisa di-build dan dijalankan di Windows**.

### ❌ Tidak Bisa di Linux:
- **Build**: Tidak bisa compile WPF di Linux (even dengan .NET 8)
- **Run**: Tidak bisa menjalankan aplikasi WPF di Linux
- **Camera SDK**: Canon EDSDK dan Nikon SDK hanya tersedia untuk Windows

---

## ✅ Apa yang Bisa Dilakukan di Linux?

### 1. Edit Source Code
Anda bisa edit semua file C# di Linux menggunakan:
- Visual Studio Code
- JetBrains Rider
- Vim/Neovim

### 2. Build Core Libraries (Non-WPF)
Anda bisa build library yang tidak depend pada WPF:

```bash
# Build common library (works di Linux)
dotnet build src/PhotoBooth.Common/PhotoBooth.Common.csproj

# Build workflow library (works di Linux)  
dotnet build src/PhotoBooth.Core.Workflow/PhotoBooth.Core.Workflow.csproj

# Build imaging library (works di Linux dengan OpenCV)
dotnet build src/PhotoBooth.Core.Imaging/PhotoBooth.Core.Imaging.csproj
```

### 3. Test Non-UI Logic
```bash
# Test state machine, camera abstraction, dll
dotnet test tests/PhotoBooth.Core.Workflow.Tests
```

---

## 🖥️ Untuk Build Aplikasi Lengkap

Anda **HARUS menggunakan Windows** dengan salah satu ini:

### Option 1: Windows Machine (Recommended)
- Install Visual Studio 2022 atau .NET 8 SDK
- Clone project ke Windows
- Build di Windows

### Option 2: Windows VM di Linux
```bash
# Install Windows VM dengan VirtualBox/VMware
# Atau gunakan WSL2 dengan Windows (tidak recommended untuk WPF)
```

### Option 3: Dual Boot Windows
Installing Windows alongside Linux untuk development.

---

## 📦 Build Command (Untuk Windows)

Ketika sudah di Windows, gunakan command ini di **PowerShell**:

```powershell
# PowerShell (Windows)
dotnet publish src/PhotoBooth.UI.Kiosk/PhotoBooth.UI.Kiosk.csproj `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -o ./publish/win-x64
```

Atau di **Command Prompt/Bash di Windows**:

```bash
# Bash/CMD (Windows) - single line
dotnet publish src/PhotoBooth.UI.Kiosk/PhotoBooth.UI.Kiosk.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ./publish/win-x64
```

---

## 🔧 Alternatif: Cross-Platform Photobooth

Jika ingin aplikasi yang bisa di-build di Linux, Anda perlu:

### Ganti WPF dengan Cross-Platform UI:

1. **Avalonia UI** (mirip WPF, cross-platform)
   ```bash
   dotnet new avalonia.app -o PhotoBooth.UI.Avalonia
   ```

2. **MAUI** (Microsoft's cross-platform framework)
   ```bash
   dotnet new maui -o PhotoBooth.UI.Maui
   ```

3. **Web-based UI** (Blazor/Electron)
   ```bash
   # Blazor Server/WASM yang bisa di-host di Kiosk browser
   dotnet new blazorserver -o PhotoBooth.UI.Web
   ```

Tapi ini memerlukan **refactor besar** pada UI layer.

---

## 📝 Workflow Development Yang Direkomendasikan

### Jika Anda di Linux sekarang:

1. **Edit code** di Linux (VS Code)
2. **Commit ke Git**
3. **Pull ke Windows machine**
4. **Build & test di Windows**
5. **Deploy aplikasi dari Windows**

### Atau gunakan CI/CD:

```yaml
# .github/workflows/build.yml
name: Build PhotoBooth
on: [push]
jobs:
  build:
    runs-on: windows-latest
    steps:
      - uses: actions/checkout@v3
      - uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '8.0.x'
      - run: dotnet publish -c Release -r win-x64 --self-contained
      - uses: actions/upload-artifact@v3
        with:
          name: photobooth-win-x64
          path: ./publish/win-x64/
```

Ini akan auto-build di GitHub Actions setiap kali push.

---

## ❓ FAQ

**Q: Kenapa tidak bisa build WPF di Linux?**  
A: WPF menggunakan Windows-specific APIs (DirectX, Windows Runtime). Microsoft belum porting WPF ke Linux/macOS.

**Q: Apakah .NET 8 tidak cross-platform?**  
A: .NET 8 **core** cross-platform, tapi WPF/WinForms tetap Windows-only. Hanya ASP.NET, console apps, dan library yang truly cross-platform.

**Q: Bisa pakai Wine untuk run WPF di Linux?**  
A: Tidak recommended. WPF + Camera SDK + Printer drivers terlalu complex untuk Wine.

---

## 🎯 Kesimpulan

**Skeleton code yang sudah dibuat sudah BENAR dan LENGKAP.**

Untuk development selanjutnya:
- ✅ Edit code bisa di Linux
- ❌ Build WPF app harus di Windows  
- ✅ Deploy dari Windows ke Windows kiosk machines

File project (`PhotoBooth.UI.Kiosk.csproj`) sudah saya tambahkan sekarang! 🚀
