using System.Threading.Tasks;
using PhotoBooth.Common.Models;

namespace PhotoBooth.Core.Imaging.Interfaces
{
    /// <summary>
    /// Image processor interface for applying effects, filters, and compositing.
    /// Implementations should use OpenCV (OpenCvSharp) for high-performance processing.
    /// </summary>
    public interface IImageProcessor
    {
        /// <summary>
        /// Applies chroma key (green screen) background removal.
        /// </summary>
        /// <param name="imageData">Source image data (JPEG/PNG).</param>
        /// <param name="keyColor">RGB color to remove (typically green: 0,177,64).</param>
        /// <param name="tolerance">Color similarity tolerance (0.0-1.0, default: 0.3).</param>
        /// <param name="spillRemoval">Apply spill removal algorithm to reduce color fringing.</param>
        /// <returns>Image with alpha channel (background transparent).</returns>
        Task<byte[]> ApplyChromaKeyAsync(byte[] imageData, ColorRgb keyColor, float tolerance = 0.3f, bool spillRemoval = true);

        /// <summary>
        /// Removes background using AI-powered person segmentation (no green screen required).
        /// </summary>
        /// <param name="imageData">Source image data.</param>
        /// <returns>Image with background removed (alpha channel).</returns>
        Task<byte[]> RemoveBackgroundWithAiAsync(byte[] imageData);

        /// <summary>
        /// Composites multiple image layers into a single output image.
        /// Layers are rendered in Z-Index order with blend modes applied.
        /// </summary>
        /// <param name="layers">Array of image layers to composite.</param>
        /// <param name="outputWidth">Output canvas width in pixels.</param>
        /// <param name="outputHeight">Output canvas height in pixels.</param>
        /// <returns>Composited image data (JPEG).</returns>
        Task<byte[]> CompositeLayersAsync(ImageLayer[] layers, int outputWidth, int outputHeight);

        /// <summary>
        /// Applies a filter/effect to an image (e.g., Vintage, Black & White, Sepia).
        /// </summary>
        /// <param name="imageData">Source image data.</param>
        /// <param name="filterName">Filter name (Vintage, BW, Sepia, Vignette, etc.).</param>
        /// <returns>Filtered image data.</returns>
        Task<byte[]> ApplyFilterAsync(byte[] imageData, string filterName);

        /// <summary>
        /// Resizes image to target dimensions with optional aspect ratio preservation.
        /// </summary>
        /// <param name="imageData">Source image data.</param>
        /// <param name="width">Target width.</param>
        /// <param name="height">Target height.</param>
        /// <param name="preserveAspectRatio">Maintain aspect ratio (adds letterboxing if needed).</param>
        /// <returns>Resized image data.</returns>
        Task<byte[]> ResizeImageAsync(byte[] imageData, int width, int height, bool preserveAspectRatio = true);

        /// <summary>
        /// Adds text overlay to image (e.g., event name, date, watermark).
        /// </summary>
        /// <param name="imageData">Source image data.</param>
        /// <param name="text">Text to overlay.</param>
        /// <param name="x">Horizontal position.</param>
        /// <param name="y">Vertical position.</param>
        /// <param name="fontSize">Font size in points.</param>
        /// <param name="color">Text color (RGB).</param>
        /// <returns>Image with text overlay.</returns>
        Task<byte[]> AddTextOverlayAsync(byte[] imageData, string text, int x, int y, int fontSize, ColorRgb color);
    }

    /// <summary>
    /// RGB color representation for image processing.
    /// </summary>
    public struct ColorRgb
    {
        public byte R { get; set; }
        public byte G { get; set; }
        public byte B { get; set; }

        public ColorRgb(byte r, byte g, byte b)
        {
            R = r;
            G = g;
            B = b;
        }

        /// <summary>
        /// Chroma green (standard green screen color).
        /// </summary>
        public static ColorRgb ChromaGreen => new ColorRgb(0, 177, 64);

        /// <summary>
        /// Chroma blue (alternative to green screen).
        /// </summary>
        public static ColorRgb ChromaBlue => new ColorRgb(0, 71, 187);
    }
}
