using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using PhotoBooth.Core.Hardware.Interfaces;
using PhotoBooth.Core.Workflow.Interfaces;
using PhotoBooth.Core.Workflow.Models;

namespace PhotoBooth.UI.Kiosk.ViewModels
{
    /// <summary>
    /// Main ViewModel for photobooth kiosk application.
    /// Implements MVVM pattern with INotifyPropertyChanged for WPF data binding.
    /// 
    /// DEPENDENCIES:
    /// - NuGet: CommunityToolkit.Mvvm (for RelayCommand)
    /// - Or implement your own ICommand helper class
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ICameraDevice _camera;
        private readonly IWorkflowController _workflow;
        
        private byte[] _currentFrameData;
        private WorkflowState _currentState;
        private int _countdownSeconds;
        private string _statusMessage;

        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Current live view frame data for preview display.
        /// Bind to Image control in WPF.
        /// </summary>
        public byte[] CurrentFrameData
        {
            get => _currentFrameData;
            set
            {
                _currentFrameData = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Current workflow state for UI visibility control.
        /// </summary>
        public WorkflowState CurrentState
        {
            get => _currentState;
            set
            {
                _currentState = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsIdle));
                OnPropertyChanged(nameof(IsCountdown));
                OnPropertyChanged(nameof(IsReview));
            }
        }

        /// <summary>
        /// Countdown seconds remaining (3, 2, 1...).
        /// </summary>
        public int CountdownSeconds
        {
            get => _countdownSeconds;
            set
            {
                _countdownSeconds = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Status message for user display.
        /// </summary>
        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        // UI state properties for visibility binding
        public bool IsIdle => CurrentState == WorkflowState.Idle;
        public bool IsCountdown => CurrentState == WorkflowState.Countdown;
        public bool IsReview => CurrentState == WorkflowState.Review;

        // Commands for UI buttons
        public ICommand StartSessionCommand { get; }
        public ICommand RetakeCommand { get; }
        public ICommand AcceptPhotoCommand { get; }
        public ICommand CancelCommand { get; }

        /// <summary>
        /// Initializes MainViewModel with dependency injection.
        /// </summary>
        public MainViewModel(ICameraDevice camera, IWorkflowController workflow)
        {
            _camera = camera ?? throw new ArgumentNullException(nameof(camera));
            _workflow = workflow ?? throw new ArgumentNullException(nameof(workflow));

            // Subscribe to workflow events
            _workflow.OnStateChanged += OnWorkflowStateChanged;
            _workflow.OnCountdownTick += OnCountdownTick;
            _workflow.OnError += OnWorkflowError;

            // Subscribe to camera events
            _camera.OnLiveViewFrame += OnLiveViewFrameReceived;
            _camera.OnImageCaptured += OnImageCaptured;
            _camera.OnError += OnCameraError;

            // Initialize commands (using skeleton implementation)
            // TODO: Replace with CommunityToolkit.Mvvm.Input.RelayCommand
            StartSessionCommand = new RelayCommand(StartSession, () => IsIdle);
            RetakeCommand = new RelayCommand(RetakePhoto, () => IsReview);
            AcceptPhotoCommand = new RelayCommand(AcceptPhoto, () => IsReview);
            CancelCommand = new RelayCommand(CancelSession, () => !IsIdle);

            // Initialize state
            CurrentState = _workflow.CurrentState;
            StatusMessage = "Ready. Touch to start!";
        }

        /// <summary>
        /// Initializes camera and starts live view.
        /// Call this from App startup or Window Loaded event.
        /// </summary>
        public async void Initialize()
        {
            StatusMessage = "Connecting to camera...";
            
            if (await _camera.ConnectAsync())
            {
                await _camera.StartLiveViewAsync();
                StatusMessage = "Ready. Touch to start!";
            }
            else
            {
                StatusMessage = "ERROR: Camera not connected";
            }
        }

        /// <summary>
        /// Starts photobooth session.
        /// </summary>
        private async void StartSession()
        {
            await _workflow.FireTriggerAsync(WorkflowTrigger.Start);
        }

        /// <summary>
        /// Retakes photo (returns to countdown).
        /// </summary>
        private async void RetakePhoto()
        {
            await _workflow.FireTriggerAsync(WorkflowTrigger.UserRetake);
        }

        /// <summary>
        /// Accepts photo and proceeds to filter/output.
        /// </summary>
        private async void AcceptPhoto()
        {
            await _workflow.FireTriggerAsync(WorkflowTrigger.UserAccepted);
        }

        /// <summary>
        /// Cancels current session.
        /// </summary>
        private async void CancelSession()
        {
            await _workflow.FireTriggerAsync(WorkflowTrigger.UserCancel);
        }

        // Event handlers
        private void OnWorkflowStateChanged(object sender, StateChangedEventArgs e)
        {
            CurrentState = e.NewState;
            
            StatusMessage = e.NewState switch
            {
                WorkflowState.Idle => "Ready. Touch to start!",
                WorkflowState.Countdown => "Get ready...",
                WorkflowState.Capture => "Smile!",
                WorkflowState.Processing => "Processing your photo...",
                WorkflowState.Review => "Like your photo?",
                WorkflowState.Output => "Printing...",
                _ => StatusMessage
            };

            // Trigger capture when countdown completes
            if (e.NewState == WorkflowState.Capture)
            {
                CapturePhotoAsync();
            }
        }

        private void OnCountdownTick(object sender, CountdownEventArgs e)
        {
            CountdownSeconds = e.RemainingSeconds;
        }

        private void OnLiveViewFrameReceived(object sender, LiveViewFrameEventArgs e)
        {
            // Update preview with new frame
            CurrentFrameData = e.FrameData;
        }

        private void OnImageCaptured(object sender, ImageCapturedEventArgs e)
        {
            // Display captured image for review
            CurrentFrameData = e.ImageData;
            
            // Transition to processing state
            _workflow.FireTriggerAsync(WorkflowTrigger.CaptureComplete);
        }

        private async void CapturePhotoAsync()
        {
            await _camera.CapturePhotoAsync();
        }

        private void OnWorkflowError(object sender, WorkflowErrorEventArgs e)
        {
            StatusMessage = $"ERROR: {e.Message}";
        }

        private void OnCameraError(object sender, CameraErrorEventArgs e)
        {
            StatusMessage = $"Camera Error: {e.Message}";
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// Simple ICommand implementation for skeleton code.
    /// Replace with CommunityToolkit.Mvvm.Input.RelayCommand in production.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public event EventHandler CanExecuteChanged;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke() ?? true;
        public void Execute(object parameter) => _execute?.Invoke();

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
