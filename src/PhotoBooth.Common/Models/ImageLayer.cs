using System;

namespace PhotoBooth.Common.Models
{
    /// <summary>
    /// Represents a compositing layer with image data, position, and blend mode.
    /// Used in the multi-layer compositing pipeline.
    /// </summary>
    public class ImageLayer
    {
        /// <summary>
        /// Layer unique identifier.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Layer name for debugging and identification.
        /// </summary>
        public string Name { get; set; } = "Untitled Layer";

        /// <summary>
        /// Image data in byte array format (JPEG, PNG, or raw bytes).
        /// </summary>
        public byte[] ImageData { get; set; }

        /// <summary>
        /// Z-Index for layer ordering. Higher values render on top.
        /// Typical order: Background (0) → Subject (10) → Overlay (20) → Signature (30)
        /// </summary>
        public int ZIndex { get; set; } = 0;

        /// <summary>
        /// Horizontal offset in pixels from top-left corner.
        /// </summary>
        public int OffsetX { get; set; } = 0;

        /// <summary>
        /// Vertical offset in pixels from top-left corner.
        /// </summary>
        public int OffsetY { get; set; } = 0;

        /// <summary>
        /// Layer opacity (0.0 = fully transparent, 1.0 = fully opaque).
        /// </summary>
        public double Opacity { get; set; } = 1.0;

        /// <summary>
        /// Blend mode for compositing (Normal, Multiply, Screen, Overlay, SoftLight).
        /// Default is Normal (alpha blending).
        /// </summary>
        public BlendMode BlendMode { get; set; } = BlendMode.Normal;

        /// <summary>
        /// Rotation angle in degrees (0-360). Rotates around layer center.
        /// </summary>
        public double RotationAngle { get; set; } = 0.0;

        /// <summary>
        /// Scale factor (1.0 = original size, 0.5 = half size, 2.0 = double size).
        /// </summary>
        public double Scale { get; set; } = 1.0;

        /// <summary>
        /// Layer visibility. If false, layer is excluded from compositing.
        /// </summary>
        public bool IsVisible { get; set; } = true;
    }

    /// <summary>
    /// Blend modes for layer compositing operations.
    /// </summary>
    public enum BlendMode
    {
        /// <summary>
        /// Standard alpha blending (default).
        /// </summary>
        Normal,

        /// <summary>
        /// Multiply blend (darkens image based on layer color).
        /// </summary>
        Multiply,

        /// <summary>
        /// Screen blend (lightens image, opposite of multiply).
        /// </summary>
        Screen,

        /// <summary>
        /// Overlay blend (combination of multiply and screen).
        /// </summary>
        Overlay,

        /// <summary>
        /// Soft light blend (subtle lighting effect).
        /// </summary>
        SoftLight,

        /// <summary>
        /// Additive blend (adds RGB values).
        /// </summary>
        Additive
    }
}
