using System;
using System.Threading.Tasks;

namespace PhotoBooth.Core.Output.Interfaces
{
    /// <summary>
    /// Print service interface for sending images to photo printers.
    /// Supports dye-sublimation printers (DNP, Epson, HiTi) and standard inkjet/laser printers.
    /// </summary>
    public interface IPrintService
    {
        /// <summary>
        /// Printer name as registered in Windows.
        /// </summary>
        string PrinterName { get; }

        /// <summary>
        /// Indicates if printer is online and ready.
        /// </summary>
        bool IsPrinterReady { get; }

        /// <summary>
        /// Printer type (DyeSub, Inkjet, Laser).
        /// </summary>
        PrinterType Type { get; }

        /// <summary>
        /// Event fired when print job status changes.
        /// </summary>
        event EventHandler<PrintStatusEventArgs> OnPrintStatusChanged;

        /// <summary>
        /// Checks if printer is available and responsive.
        /// </summary>
        /// <returns>True if printer is ready to accept jobs.</returns>
        Task<bool> CheckPrinterStatusAsync();

        /// <summary>
        /// Prints an image with specified settings.
        /// Bypasses print dialog for automated kiosk operation.
        /// </summary>
        /// <param name="imageData">Image data to print (JPEG/PNG).</param>
        /// <param name="settings">Print settings (paper size, copies, quality).</param>
        /// <returns>True if print job submitted successfully.</returns>
        Task<bool> PrintAsync(byte[] imageData, PrintSettings settings);

        /// <summary>
        /// Gets available paper sizes for the printer.
        /// </summary>
        /// <returns>Array of supported paper size names (e.g., "4x6", "2x6 Strip").</returns>
        Task<string[]> GetAvailablePaperSizesAsync();

        /// <summary>
        /// Cancels all pending print jobs.
        /// </summary>
        Task CancelAllJobsAsync();
    }

    /// <summary>
    /// Print settings configuration.
    /// </summary>
    public class PrintSettings
    {
        /// <summary>
        /// Paper size (4x6, 5x7, 2x6 Strip, etc.).
        /// </summary>
        public string PaperSize { get; set; } = "4x6";

        /// <summary>
        /// Number of copies to print.
        /// </summary>
        public int Copies { get; set; } = 1;

        /// <summary>
        /// Print quality (Draft, Normal, High, Photo).
        /// </summary>
        public string Quality { get; set; } = "Photo";

        /// <summary>
        /// Orientation (Portrait, Landscape).
        /// </summary>
        public string Orientation { get; set; } = "Portrait";

        /// <summary>
        /// Color mode (Color, Grayscale).
        /// </summary>
        public string ColorMode { get; set; } = "Color";

        /// <summary>
        /// Bypass Windows print dialog and send directly to spooler.
        /// Required for automated kiosk operation.
        /// </summary>
        public bool BypassPrintDialog { get; set; } = true;
    }

    /// <summary>
    /// Printer types.
    /// </summary>
    public enum PrinterType
    {
        /// <summary>
        /// Dye-sublimation printer (DNP, Epson PictureMate, HiTi).
        /// Professional photo quality with fast print times.
        /// </summary>
        DyeSub,

        /// <summary>
        /// Inkjet printer (standard consumer/prosumer printer).
        /// </summary>
        Inkjet,

        /// <summary>
        /// Laser printer (typically not used for photos).
        /// </summary>
        Laser,

        /// <summary>
        /// Unknown or generic printer type.
        /// </summary>
        Unknown
    }

    /// <summary>
    /// Print job status event arguments.
    /// </summary>
    public class PrintStatusEventArgs : EventArgs
    {
        /// <summary>
        /// Print job ID.
        /// </summary>
        public int JobId { get; set; }

        /// <summary>
        /// Job status (Queued, Printing, Completed, Error).
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Error message if status is Error.
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Print progress (0-100%).
        /// </summary>
        public int ProgressPercent { get; set; }
    }
}
