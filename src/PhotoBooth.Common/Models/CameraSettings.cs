namespace PhotoBooth.Common.Models
{
    /// <summary>
    /// Represents camera configuration settings for exposure and image quality control.
    /// </summary>
    public class CameraSettings
    {
        /// <summary>
        /// ISO sensitivity (e.g., 100, 200, 400, 800, 1600, 3200, 6400).
        /// Higher values increase light sensitivity but introduce noise.
        /// </summary>
        public int Iso { get; set; } = 400;

        /// <summary>
        /// Aperture value (f-stop). Smaller numbers = wider aperture = shallower depth of field.
        /// Common values: f/1.4, f/2.8, f/5.6, f/8, f/11, f/16
        /// </summary>
        public string Aperture { get; set; } = "f/5.6";

        /// <summary>
        /// Shutter speed in fractional seconds (e.g., "1/125", "1/250").
        /// Faster speeds freeze motion, slower speeds allow motion blur.
        /// </summary>
        public string ShutterSpeed { get; set; } = "1/125";

        /// <summary>
        /// White balance preset (Auto, Daylight, Cloudy, Tungsten, Fluorescent, Flash, Custom).
        /// </summary>
        public string WhiteBalance { get; set; } = "Auto";

        /// <summary>
        /// Image quality preset (RAW, RAW+JPEG, Fine, Normal, Basic).
        /// </summary>
        public string ImageQuality { get; set; } = "Fine";

        /// <summary>
        /// Capture resolution width in pixels.
        /// </summary>
        public int ResolutionWidth { get; set; } = 1920;

        /// <summary>
        /// Capture resolution height in pixels.
        /// </summary>
        public int ResolutionHeight { get; set; } = 1080;

        /// <summary>
        /// Auto-focus mode enabled. If false, manual focus is used.
        /// </summary>
        public bool AutoFocus { get; set; } = true;

        /// <summary>
        /// Flash mode (Off, On, Auto, RedEyeReduction).
        /// </summary>
        public string FlashMode { get; set; } = "Off";

        /// <summary>
        /// Creates a deep copy of the current settings.
        /// </summary>
        public CameraSettings Clone()
        {
            return new CameraSettings
            {
                Iso = this.Iso,
                Aperture = this.Aperture,
                ShutterSpeed = this.ShutterSpeed,
                WhiteBalance = this.WhiteBalance,
                ImageQuality = this.ImageQuality,
                ResolutionWidth = this.ResolutionWidth,
                ResolutionHeight = this.ResolutionHeight,
                AutoFocus = this.AutoFocus,
                FlashMode = this.FlashMode
            };
        }
    }
}
