using System;

namespace PhotoBooth.Core.Workflow.Models
{
    /// <summary>
    /// Configuration settings for workflow behavior and timing.
    /// </summary>
    public class WorkflowConfiguration
    {
        /// <summary>
        /// Countdown duration in seconds before capture (default: 3 seconds).
        /// </summary>
        public int CountdownDurationSeconds { get; set; } = 3;

        /// <summary>
        /// Number of photos to capture in burst mode (default: 1).
        /// Set to 3-4 for photobooth strips.
        /// </summary>
        public int PhotoCount { get; set; } = 1;

        /// <summary>
        /// Delay between burst shots in milliseconds (default: 2000ms = 2 seconds).
        /// </summary>
        public int BurstDelayMs { get; set; } = 2000;

        /// <summary>
        /// Review screen timeout in seconds (default: 30 seconds).
        /// Auto-accepts photo if user doesn't interact.
        /// </summary>
        public int ReviewTimeoutSeconds { get; set; } = 30;

        /// <summary>
        /// Auto-reset timeout in seconds after output complete (default: 10 seconds).
        /// Returns to Idle state automatically.
        /// </summary>
        public int AutoResetDelaySeconds { get; set; } = 10;

        /// <summary>
        /// Enable pre-flash for DSLR cameras (helps with auto-focus).
        /// </summary>
        public bool EnablePreFlash { get; set; } = false;

        /// <summary>
        /// Auto-print after user accepts photo.
        /// </summary>
        public bool AutoPrintEnabled { get; set; } = false;

        /// <summary>
        /// Number of copies to print (default: 1).
        /// </summary>
        public int PrintCopies { get; set; } = 1;

        /// <summary>
        /// Auto-upload to cloud after capture.
        /// </summary>
        public bool AutoUploadEnabled { get; set; } = false;

        /// <summary>
        /// Maximum time allowed for state transition in seconds (timeout guard).
        /// Prevents workflow from getting stuck in a state.
        /// </summary>
        public int StateTransitionTimeoutSeconds { get; set; } = 60;

        /// <summary>
        /// Enable sound effects for countdown and capture.
        /// </summary>
        public bool EnableSoundEffects { get; set; } = true;

        /// <summary>
        /// Validates configuration values and sets defaults for invalid entries.
        /// </summary>
        public void Validate()
        {
            if (CountdownDurationSeconds < 0) CountdownDurationSeconds = 3;
            if (PhotoCount < 1) PhotoCount = 1;
            if (BurstDelayMs < 500) BurstDelayMs = 500;
            if (ReviewTimeoutSeconds < 5) ReviewTimeoutSeconds = 30;
            if (AutoResetDelaySeconds < 0) AutoResetDelaySeconds = 10;
            if (PrintCopies < 1) PrintCopies = 1;
            if (StateTransitionTimeoutSeconds < 10) StateTransitionTimeoutSeconds = 60;
        }
    }
}
