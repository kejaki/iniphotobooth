using System;
using System.Threading.Tasks;

namespace PhotoBooth.Core.Output.Interfaces
{
    /// <summary>
    /// Cloud upload service interface for sharing photos via cloud storage.
    /// Supports Azure Blob Storage, AWS S3, Google Cloud Storage, and FTP.
    /// </summary>
    public interface ICloudUploadService
    {
        /// <summary>
        /// Service name (e.g., "Azure Blob", "AWS S3", "FTP").
        /// </summary>
        string ServiceName { get; }

        /// <summary>
        /// Indicates if service is configured and ready.
        /// </summary>
        bool IsConfigured { get; }

        /// <summary>
        /// Event fired when upload progress changes.
        /// </summary>
        event EventHandler<UploadProgressEventArgs> OnUploadProgress;

        /// <summary>
        /// Event fired when upload completes.
        /// </summary>
        event EventHandler<UploadCompletedEventArgs> OnUploadCompleted;

        /// <summary>
        /// Uploads image to cloud storage.
        /// </summary>
        /// <param name="imageData">Image data to upload.</param>
        /// <param name="fileName">File name (with extension).</param>
        /// <param name="metadata">Optional metadata tags.</param>
        /// <returns>Public URL for accessing uploaded image.</returns>
        Task<string> UploadImageAsync(byte[] imageData, string fileName, UploadMetadata metadata = null);

        /// <summary>
        /// Deletes an uploaded image.
        /// </summary>
        /// <param name="fileName">File name to delete.</param>
        /// <returns>True if deletion successful.</returns>
        Task<bool> DeleteImageAsync(string fileName);

        /// <summary>
        /// Tests connection to cloud service.
        /// </summary>
        /// <returns>True if connection successful.</returns>
        Task<bool> TestConnectionAsync();
    }

    /// <summary>
    /// Upload metadata for tagging images.
    /// </summary>
    public class UploadMetadata
    {
        /// <summary>
        /// Event name or session identifier.
        /// </summary>
        public string EventName { get; set; }

        /// <summary>
        /// Capture timestamp.
        /// </summary>
        public DateTime CaptureDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Custom tags (e.g., "wedding", "birthday", "corporate").
        /// </summary>
        public string[] Tags { get; set; }

        /// <summary>
        /// Expiration date for auto-deletion (null = never expire).
        /// </summary>
        public DateTime? ExpirationDate { get; set; }
    }

    /// <summary>
    /// Upload progress event arguments.
    /// </summary>
    public class UploadProgressEventArgs : EventArgs
    {
        /// <summary>
        /// File name being uploaded.
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Upload progress (0-100%).
        /// </summary>
        public int ProgressPercent { get; set; }

        /// <summary>
        /// Bytes uploaded so far.
        /// </summary>
        public long BytesUploaded { get; set; }

        /// <summary>
        /// Total file size in bytes.
        /// </summary>
        public long TotalBytes { get; set; }
    }

    /// <summary>
    /// Upload completed event arguments.
    /// </summary>
    public class UploadCompletedEventArgs : EventArgs
    {
        /// <summary>
        /// File name that was uploaded.
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Public URL for accessing the uploaded image.
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Indicates if upload was successful.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Error message if upload failed.
        /// </summary>
        public string ErrorMessage { get; set; }
    }
}
