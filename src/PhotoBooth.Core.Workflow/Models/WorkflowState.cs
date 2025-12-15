namespace PhotoBooth.Core.Workflow.Models
{
    /// <summary>
    /// Finite State Machine states for photobooth session workflow.
    /// Prevents race conditions and ensures controlled flow.
    /// </summary>
    public enum WorkflowState
    {
        /// <summary>
        /// Initial state - waiting for user to start session.
        /// Camera is in live view mode.
        /// </summary>
        Idle,

        /// <summary>
        /// Countdown timer active (3, 2, 1...).
        /// User prepares for photo capture.
        /// </summary>
        Countdown,

        /// <summary>
        /// Pre-flash/focus confirmation before actual capture.
        /// Optional state for DSLR cameras.
        /// </summary>
        PreFlash,

        /// <summary>
        /// Triggering camera shutter and waiting for image transfer.
        /// </summary>
        Capture,

        /// <summary>
        /// Post-processing image (green screen, filters, compositing).
        /// Prevents user interaction during processing.
        /// </summary>
        Processing,

        /// <summary>
        /// Displaying captured image to user for review.
        /// User can accept, retake, or cancel.
        /// </summary>
        Review,

        /// <summary>
        /// User selecting filters or effects to apply.
        /// </summary>
        Filter,

        /// <summary>
        /// Outputting to printer, cloud, or sharing service.
        /// </summary>
        Output,

        /// <summary>
        /// Resetting session and returning to Idle state.
        /// Cleanup of temporary files.
        /// </summary>
        Reset,

        /// <summary>
        /// Error state - requires manual intervention or automatic retry.
        /// </summary>
        Error
    }

    /// <summary>
    /// Workflow state transition triggers.
    /// </summary>
    public enum WorkflowTrigger
    {
        Start,              // Idle → Countdown
        CountdownComplete,  // Countdown → PreFlash/Capture
        PreFlashComplete,   // PreFlash → Capture
        CaptureComplete,    // Capture → Processing
        ProcessingComplete, // Processing → Review
        UserAccepted,       // Review → Filter
        FilterSelected,     // Filter → Output
        UserRetake,         // Review → Reset
        UserCancel,         // Any → Reset
        OutputComplete,     // Output → Reset
        ResetComplete,      // Reset → Idle
        ErrorOccurred,      // Any → Error
        ErrorRecovered      // Error → Idle
    }
}
