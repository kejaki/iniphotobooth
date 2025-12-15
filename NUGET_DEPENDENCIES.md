# NuGet Package Dependencies

Complete list of required NuGet packages for PhotoBooth application.

## PhotoBooth.Common
No external dependencies.

## PhotoBooth.Core.Hardware

### Camera Integration
- **AForge.Video.DirectShow** (2.2.5)
  - DirectShow webcam captures
  - USB camera enumeration
  
- **System.Management** (8.0.0)
  - WMI for USB device detection
  - Hot-plug event handling

### Canon EDSDK (Manual DLL Reference)
- EDSDK.dll
- Download from: https://developercommunity.canon.com/
  
### Nikon SDK (Manual DLL Reference)
- NikonMd3.dll
- Download from: https://sdk.nikonimaging.com/

## PhotoBooth.Core.Workflow

- **Stateless** (5.16.0)
  - Finite State Machine implementation
  - State transition validation
  - GitHub: https://github.com/dotnet-state-machine/stateless

## PhotoBooth.Core.Imaging

### Image Processing
- **OpenCvSharp4** (4.9.0.20240103)
  - C# wrapper for OpenCV
  - Chroma key, compositing, filters
  
- **OpenCvSharp4.runtime.win** (4.9.0.20240103)
  - Native Windows binaries for OpenCV
  - Required for x64 execution

### AI/ML
- **Microsoft.ML.OnnxRuntime** (1.17.0)
  - ONNX model inference
  - Background removal AI models
  
- **Microsoft.ML.OnnxRuntime.Gpu** (1.17.0) [Optional]
  - GPU acceleration via CUDA
  - Requires NVIDIA GPU

## PhotoBooth.Core.Output

### Cloud Storage
- **Azure.Storage.Blobs** (12.19.1)
  - Azure Blob Storage client
  - Image upload to cloud
  
- **AWSSDK.S3** (3.7.307) [Optional]
  - AWS S3 storage alternative
  - Multi-cloud support

### Utilities
- **QRCoder** (1.6.0)
  - QR code generation for sharing links
  - No external dependencies

## PhotoBooth.UI.Kiosk (WPF)

### MVVM Framework
- **CommunityToolkit.Mvvm** (8.2.2)
  - RelayCommand, ObservableObject helpers
  - Modern MVVM implementation
  
### Dependency Injection
- **Microsoft.Extensions.DependencyInjection** (8.0.0)
  - Service container for DI
  - Lifetime management

### Logging
- **Serilog** (3.1.1)
  - Structured logging framework
  
- **Serilog.Sinks.File** (5.0.0)
  - File-based log output
  
### Configuration
- **Microsoft.Extensions.Configuration** (8.0.0)
  - appsettings.json support
  
- **Microsoft.Extensions.Configuration.Json** (8.0.0)
  - JSON configuration provider

## Installation Command

Run in Package Manager Console:

```powershell
# Core.Hardware
Install-Package AForge.Video.DirectShow -Version 2.2.5 -ProjectName PhotoBooth.Core.Hardware
Install-Package System.Management -Version 8.0.0 -ProjectName PhotoBooth.Core.Hardware

# Core.Workflow
Install-Package Stateless -Version 5.16.0 -ProjectName PhotoBooth.Core.Workflow

# Core.Imaging
Install-Package OpenCvSharp4 -Version 4.9.0.20240103 -ProjectName PhotoBooth.Core.Imaging
Install-Package OpenCvSharp4.runtime.win -Version 4.9.0.20240103 -ProjectName PhotoBooth.Core.Imaging
Install-Package Microsoft.ML.OnnxRuntime -Version 1.17.0 -ProjectName PhotoBooth.Core.Imaging
Install-Package Microsoft.ML.OnnxRuntime.Gpu -Version 1.17.0 -ProjectName PhotoBooth.Core.Imaging

# Core.Output
Install-Package Azure.Storage.Blobs -Version 12.19.1 -ProjectName PhotoBooth.Core.Output
Install-Package AWSSDK.S3 -Version 3.7.307 -ProjectName PhotoBooth.Core.Output
Install-Package QRCoder -Version 1.6.0 -ProjectName PhotoBooth.Core.Output

# UI.Kiosk
Install-Package CommunityToolkit.Mvvm -Version 8.2.2 -ProjectName PhotoBooth.UI.Kiosk
Install-Package Microsoft.Extensions.DependencyInjection -Version 8.0.0 -ProjectName PhotoBooth.UI.Kiosk
Install-Package Serilog -Version 3.1.1 -ProjectName PhotoBooth.UI.Kiosk
Install-Package Serilog.Sinks.File -Version 5.0.0 -ProjectName PhotoBooth.UI.Kiosk
Install-Package Microsoft.Extensions.Configuration -Version 8.0.0 -ProjectName PhotoBooth.UI.Kiosk
Install-Package Microsoft.Extensions.Configuration.Json -Version 8.0.0 -ProjectName PhotoBooth.UI.Kiosk
```

Or via .NET CLI:

```bash
# Restore all packages from .csproj files
dotnet restore
```

## Optional Packages

### GPU Acceleration (CUDA required)
```powershell
Install-Package Microsoft.ML.OnnxRuntime.Gpu -Version 1.17.0
```

### AWS S3 Support
```powershell
Install-Package AWSSDK.S3 -Version 3.7.307
```

## Manual References (DLLs)

### Canon EDSDK
1. Download from Canon Developer Community
2. Extract EDSDK_64bit DLLs
3. Add to project:
   ```xml
   <Reference Include="EDSDK">
     <HintPath>..\lib\Canon\EDSDK.dll</HintPath>
     <CopyLocal>true</CopyLocal>
   </Reference>
   ```

### Nikon SDK
1. Register at Nikon SDK Portal
2. Download MD3 library
3. Add DLL references similar to Canon EDSDK

## Version Compatibility

- **.NET Version**: 8.0
- **Target Framework**: net8.0-windows
- **Platform**: x64 (required for camera SDKs)
- **Windows**: 10/11 (64-bit)

## License Notes

- **AForge.NET**: LGPL v3
- **OpenCV**: Apache 2.0
- **Stateless**: Apache 2.0
- **QRCoder**: MIT
- **Azure SDK**: MIT
- **Canon EDSDK**: Proprietary (requires license)
- **Nikon SDK**: Proprietary (requires NDA and license)

---

Last Updated: 2024-12-15
