using System;
using System.Threading.Tasks;
using PhotoBooth.Common.Models;

namespace PhotoBooth.Core.Hardware.Interfaces
{
    /// <summary>
    /// Universal camera device abstraction interface.
    /// Provides a consistent API for DSLR, Mirrorless, and Webcam devices.
    /// Implementations must handle hardware-specific protocols (PTP, DirectShow, etc.).
    /// </summary>
    public interface ICameraDevice : IDisposable
    {
        /// <summary>
        /// Camera device unique identifier (serial number or device path).
        /// </summary>
        string DeviceId { get; }

        /// <summary>
        /// Human-readable camera name (e.g., "Canon EOS R5", "Logitech C920").
        /// </summary>
        string DeviceName { get; }

        /// <summary>
        /// Camera manufacturer (Canon, Nikon, Generic Webcam, etc.).
        /// </summary>
        string Manufacturer { get; }

        /// <summary>
        /// Indicates if the camera is currently connected and responsive.
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// Indicates if live view mode is currently active.
        /// </summary>
        bool IsLiveViewActive { get; }

        /// <summary>
        /// Event fired when a new image is captured.
        /// Provides raw image data in JPEG format.
        /// </summary>
        event EventHandler<ImageCapturedEventArgs> OnImageCaptured;

        /// <summary>
        /// Event fired when a new live view frame is available.
        /// Used for real-time preview rendering.
        /// </summary>
        event EventHandler<LiveViewFrameEventArgs> OnLiveViewFrame;

        /// <summary>
        /// Event fired when a camera error occurs (disconnection, hardware failure, etc.).
        /// </summary>
        event EventHandler<CameraErrorEventArgs> OnError;

        /// <summary>
        /// Initializes and connects to the camera device.
        /// Must be called before any other operations.
        /// </summary>
        /// <returns>True if connection successful, false otherwise.</returns>
        Task<bool> ConnectAsync();

        /// <summary>
        /// Disconnects from the camera and releases hardware resources.
        /// </summary>
        Task DisconnectAsync();

        /// <summary>
        /// Starts live view mode for real-time preview.
        /// OnLiveViewFrame events will be fired at regular intervals (typically 30fps).
        /// </summary>
        /// <returns>True if live view started successfully.</returns>
        Task<bool> StartLiveViewAsync();

        /// <summary>
        /// Stops live view mode and releases video stream resources.
        /// </summary>
        Task StopLiveViewAsync();

        /// <summary>
        /// Captures a full-resolution photo.
        /// Triggers OnImageCaptured event when complete.
        /// </summary>
        /// <returns>Raw JPEG image data, or null if capture failed.</returns>
        Task<byte[]> CapturePhotoAsync();

        /// <summary>
        /// Retrieves current camera settings (ISO, aperture, shutter speed, etc.).
        /// </summary>
        /// <returns>CameraSettings object with current configuration.</returns>
        Task<CameraSettings> GetSettingsAsync();

        /// <summary>
        /// Applies new camera settings.
        /// Not all settings may be supported by all camera types.
        /// </summary>
        /// <param name="settings">Settings to apply.</param>
        /// <returns>True if settings applied successfully.</returns>
        Task<bool> SetSettingsAsync(CameraSettings settings);

        /// <summary>
        /// Performs a connection health check.
        /// Used for hot-plug detection and reconnection logic.
        /// </summary>
        /// <returns>True if camera is still connected and responsive.</returns>
        Task<bool> CheckConnectionAsync();
    }

    /// <summary>
    /// Event arguments for image capture completion.
    /// </summary>
    public class ImageCapturedEventArgs : EventArgs
    {
        /// <summary>
        /// Captured image data in JPEG format.
        /// </summary>
        public byte[] ImageData { get; set; }

        /// <summary>
        /// Capture timestamp.
        /// </summary>
        public DateTime CaptureTime { get; set; } = DateTime.Now;

        /// <summary>
        /// Camera settings used for this capture.
        /// </summary>
        public CameraSettings Settings { get; set; }
    }

    /// <summary>
    /// Event arguments for live view frames.
    /// </summary>
    public class LiveViewFrameEventArgs : EventArgs
    {
        /// <summary>
        /// Frame image data (typically MJPEG or raw RGB).
        /// </summary>
        public byte[] FrameData { get; set; }

        /// <summary>
        /// Frame width in pixels.
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// Frame height in pixels.
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// Frame timestamp for latency measurement.
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Event arguments for camera errors.
    /// </summary>
    public class CameraErrorEventArgs : EventArgs
    {
        /// <summary>
        /// Error message.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Exception details if available.
        /// </summary>
        public Exception Exception { get; set; }

        /// <summary>
        /// Error severity level.
        /// </summary>
        public ErrorSeverity Severity { get; set; } = ErrorSeverity.Error;
    }

    /// <summary>
    /// Error severity levels.
    /// </summary>
    public enum ErrorSeverity
    {
        /// <summary>
        /// Informational message (no action required).
        /// </summary>
        Info,

        /// <summary>
        /// Warning (recoverable issue).
        /// </summary>
        Warning,

        /// <summary>
        /// Error (requires user intervention).
        /// </summary>
        Error,

        /// <summary>
        /// Critical error (camera disconnected or hardware failure).
        /// </summary>
        Critical
    }
}
