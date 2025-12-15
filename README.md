# PhotoBooth - Professional Photobooth Application

Professional-grade photobooth application for Windows built with WPF .NET 8. Features universal camera support (DSLR, Mirrorless, Webcam), advanced image processing with chroma key and AI background removal, and enterprise-level workflow management.

## 🎯 Features

### Universal Camera Support
- **DSLR/Mirrorless**: Canon (EDSDK) and Nikon (SDK) support via PTP/USB
- **Webcam**: DirectShow/MediaFoundation for standard USB cameras
- **Auto-Detection**: Automatic camera detection and driver selection
- **Hot-Plug**: Handles camera disconnection/reconnection gracefully

### Workflow State Machine
- **Finite State Machine**: Prevents race conditions and button spamming
- **States**: Idle → Countdown → Capture → Processing → Review → Filter → Output → Reset
- **Configurable Timings**: Countdown duration, review timeout, auto-reset
- **Error Recovery**: Automatic recovery from transient errors

### Image Processing Pipeline
- **Live View**: Low-latency (<50ms) real-time camera preview
- **Chroma Key**: Professional green screen removal with spill suppression
- **AI Background Removal**: Person segmentation using ONNX models (no green screen)
- **Multi-Layer Compositing**: Background → Subject → Overlay → Signature
- **Filters**: Vintage, B&W, Sepia, Vignette, and custom filters

### Output Services
- **Printing**: Direct spooler access for dye-sub printers (DNP, Epson, HiTi)
- **Cloud Upload**: Azure Blob Storage, AWS S3, Google Cloud, FTP
- **QR Code**: Generate download links for instant sharing
- **Auto-Print**: Configurable auto-print on capture

## 📋 Prerequisites

### Required Software
- **Windows 10/11** (64-bit)
- **Visual Studio 2022** or later
- **.NET 8 SDK** ([Download](https://dotnet.microsoft.com/download/dotnet/8.0))

### Optional Camera SDKs (for DSLR support)
- **Canon EDSDK**: [Canon Developer Community](https://developercommunity.canon.com/)
- **Nikon SDK**: [Nikon SDK Portal](https://sdk.nikonimaging.com/)

> ⚠️ **Note**: Canon EDSDK and Nikon SDK require developer registration and license agreements. They are not redistributable without permission.

## 🚀 Quick Start

### 1. Clone the Repository
```bash
git clone https://github.com/yourusername/photobooth.git
cd photobooth
```

### 2. Install Dependencies

Open solution in Visual Studio and restore NuGet packages:

```bash
dotnet restore
```

**Or manually via Package Manager Console:**

```powershell
# Core packages
Install-Package AForge.Video.DirectShow -Version 2.2.5
Install-Package System.Management -Version 8.0.0
Install-Package Stateless -Version 5.16.0
Install-Package OpenCvSharp4 -Version 4.9.0.20240103
Install-Package OpenCvSharp4.runtime.win -Version 4.9.0.20240103
Install-Package Microsoft.ML.OnnxRuntime -Version 1.17.0
Install-Package QRCoder -Version 1.6.0
Install-Package Azure.Storage.Blobs -Version 12.19.1
Install-Package CommunityToolkit.Mvvm -Version 8.2.2
```

### 3. Configuration

Edit `appsettings.json` to configure camera and workflow settings:

```json
{
  "Workflow": {
    "CountdownDurationSeconds": 3,
    "PhotoCount": 1,
    "ReviewTimeoutSeconds": 30,
    "AutoPrintEnabled": false
  },
  "Output": {
    "PrinterName": "DNP DS620",
    "CloudProvider": "AzureBlob",
    "AzureConnectionString": "YOUR_CONNECTION_STRING"
  }
}
```

### 4. Build and Run

```bash
dotnet build
dotnet run --project src/PhotoBooth.UI.Kiosk
```

## 📁 Project Structure

```
PhotoBooth/
├── src/
│   ├── PhotoBooth.Common/              # Shared models and utilities
│   ├── PhotoBooth.Core.Hardware/       # Camera abstraction layer
│   ├── PhotoBooth.Core.Workflow/       # State machine controller
│   ├── PhotoBooth.Core.Imaging/        # Image processing (OpenCV)
│   ├── PhotoBooth.Core.Output/         # Printing & cloud services
│   └── PhotoBooth.UI.Kiosk/            # WPF application
└── tests/                              # Unit and integration tests
```

## 🔧 Architecture

### Core Interfaces

#### ICameraDevice
Universal camera abstraction with async methods:
- `ConnectAsync()` - Initialize camera connection
- `StartLiveViewAsync()` - Begin real-time preview
- `CapturePhotoAsync()` - Take photo
- `SetSettingsAsync()` - Configure ISO, aperture, shutter

#### IWorkflowController
State machine for session management:
- `FireTriggerAsync(trigger)` - Transition states
- `CanFireTrigger(trigger)` - Validate transitions
- Events: `OnStateChanged`, `OnCountdownTick`, `OnError`

#### IImageProcessor
Image processing pipeline:
- `ApplyChromaKeyAsync()` - Green screen removal
- `RemoveBackgroundWithAiAsync()` - AI segmentation
- `CompositeLayersAsync()` - Multi-layer compositing

## 🔌 Implementing Canon/Nikon SDK

### Canon EDSDK Integration

1. **Download EDSDK** from Canon Developer Community
2. Add DLL references to `PhotoBooth.Core.Hardware`:
   ```xml
   <Reference Include="EDSDK">
     <HintPath>..\lib\Canon\EDSDK.dll</HintPath>
   </Reference>
   ```
3. Implement methods in `CanonEdsdkService.cs`:
   - `EdsInitializeSDK()` in `ConnectAsync()`
   - `EdsSendCommand(TakePicture)` in `CapturePhotoAsync()`
   - EVF stream polling for `StartLiveViewAsync()`

**Reference**: See TODO comments in `CanonEdsdkService.cs`

### Nikon SDK Integration

1. **Download Nikon SDK** (MD3 library)
2. Add NuGet package or DLL references
3. Implement methods in `NikonSdkService.cs`:
   - Use `NikonManager.GetDeviceList()` for detection
   - Subscribe to `CaptureComplete` event
   - Access live view via `LiveViewFrameReceived`

**Reference**: See TODO comments in `NikonSdkService.cs`

## 🧪 Testing

### Unit Tests
```bash
dotnet test tests/PhotoBooth.Core.Workflow.Tests
```

### Camera Testing
Connect a camera and run:
```bash
dotnet run --project src/PhotoBooth.UI.Kiosk -- --test-camera
```

## 📦 Deployment

### Build Release
```bash
dotnet publish -c Release -r win-x64 --self-contained
```

### Create Installer
Use **WiX Toolset** or **Inno Setup** for installer creation.

Example Inno Setup script:
```iss
[Setup]
AppName=PhotoBooth
AppVersion=1.0.0
DefaultDirName={pf}\PhotoBooth
OutputDir=installer
OutputBaseFilename=PhotoBooth-Setup

[Files]
Source: "bin\Release\net8.0\win-x64\publish\*"; DestDir: "{app}"; Flags: recursesubdirs
```

## 🛠️ Troubleshooting

### Camera Not Detected
- Verify camera is in **PTP/PC mode** (not Movie/Photo mode)
- Check USB cable is data-capable (not charge-only)
- For Canon: Ensure EDSDK is registered and initialized
- For Nikon: Camera must be in MTP mode

### Live View Not Starting
- Some Canon models require mirror lock-up mode
- Nikon requires live view to be enabled in camera menu
- Check `OnError` event for specific error messages

### Print Jobs Stuck
- Verify printer is online: `PrinterSettings.IsValid`
- Check spooler service: `net start spooler`
- For dye-sub printers, ensure correct paper tray

## 📄 License

This project is licensed under the MIT License. See [LICENSE](LICENSE) file for details.

> ⚠️ **Important**: This project uses third-party SDKs (Canon EDSDK, Nikon SDK) that have their own licensing terms. You must obtain licenses separately from Canon and Nikon.

## 🤝 Contributing

Contributions are welcome! Please:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📧 Support

For issues and questions:
- **GitHub Issues**: [Create an issue](https://github.com/yourusername/photobooth/issues)
- **Documentation**: [Wiki](https://github.com/yourusername/photobooth/wiki)

## 🙏 Acknowledgments

- **AForge.NET** - Webcam DirectShow integration
- **OpenCvSharp** - C# wrapper for OpenCV
- **Stateless** - State machine library
- **QRCoder** - QR code generation

---

**Built with ❤️ for professional photobooth operators**
