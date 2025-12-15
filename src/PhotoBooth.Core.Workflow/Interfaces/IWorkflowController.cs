using System;
using System.Threading.Tasks;
using PhotoBooth.Core.Workflow.Models;

namespace PhotoBooth.Core.Workflow.Interfaces
{
    /// <summary>
    /// Workflow controller interface for managing photobooth session state machine.
    /// </summary>
    public interface IWorkflowController
    {
        /// <summary>
        /// Current workflow state.
        /// </summary>
        WorkflowState CurrentState { get; }

        /// <summary>
        /// Workflow configuration settings.
        /// </summary>
        WorkflowConfiguration Configuration { get; set; }

        /// <summary>
        /// Event fired when workflow state changes.
        /// </summary>
        event EventHandler<StateChangedEventArgs> OnStateChanged;

        /// <summary>
        /// Event fired when countdown updates (3, 2, 1).
        /// </summary>
        event EventHandler<CountdownEventArgs> OnCountdownTick;

        /// <summary>
        /// Event fired when workflow encounters an error.
        /// </summary>
        event EventHandler<WorkflowErrorEventArgs> OnError;

        /// <summary>
        /// Fires a workflow trigger to transition to next state.
        /// </summary>
        /// <param name="trigger">Trigger to fire.</param>
        /// <returns>True if transition was valid and successful.</returns>
        Task<bool> FireTriggerAsync(WorkflowTrigger trigger);

        /// <summary>
        /// Checks if a trigger is valid for the current state.
        /// </summary>
        /// <param name="trigger">Trigger to validate.</param>
        /// <returns>True if trigger can be fired from current state.</returns>
        bool CanFireTrigger(WorkflowTrigger trigger);

        /// <summary>
        /// Resets workflow to Idle state.
        /// </summary>
        Task ResetAsync();

        /// <summary>
        /// Gets permitted triggers for the current state.
        /// </summary>
        /// <returns>Array of valid triggers.</returns>
        WorkflowTrigger[] GetPermittedTriggers();
    }

    /// <summary>
    /// Event arguments for state changes.
    /// </summary>
    public class StateChangedEventArgs : EventArgs
    {
        public WorkflowState PreviousState { get; set; }
        public WorkflowState NewState { get; set; }
        public WorkflowTrigger Trigger { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Event arguments for countdown ticks.
    /// </summary>
    public class CountdownEventArgs : EventArgs
    {
        public int RemainingSeconds { get; set; }
    }

    /// <summary>
    /// Event arguments for workflow errors.
    /// </summary>
    public class WorkflowErrorEventArgs : EventArgs
    {
        public string Message { get; set; }
        public Exception Exception { get; set; }
        public WorkflowState CurrentState { get; set; }
    }
}
