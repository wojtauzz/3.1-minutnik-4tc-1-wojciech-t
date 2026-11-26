    using System;
    using System.Collections.Generic;
    using Avalonia.Controls;
    using Avalonia.Interactivity;
    using Avalonia.Threading;

    namespace minutnik;

    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _timer;
        private int _remainingSeconds;
        private bool _isRunning;
        private bool _isWorkPhase = true;
        private int _completedCycles;
        private readonly List<string> _history = new();

        public MainWindow()
        {
            InitializeComponent();  

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += OnTimerTick;

            _remainingSeconds = GetWorkSeconds();
            UpdateDisplay();
        }

        // ── helpers ──────────────────────────────────────────────

        private int GetWorkSeconds() => (int)(WorkMinutesInput.Value ?? 25) * 60;
        private int GetBreakSeconds() => (int)(BreakMinutesInput.Value ?? 5) * 60;

        private void UpdateDisplay()
        {
            int minutes = _remainingSeconds / 60;
            int seconds = _remainingSeconds % 60;
            TimerDisplay.Text = $"{minutes:D2}:{seconds:D2}";
            CycleCounter.Text = $"Ukończone cykle: {_completedCycles}";
            PhaseLabel.Text = _isWorkPhase ? "Praca" : "Przerwa";
        }

        private void SetInputsEnabled(bool enabled)
        {
            WorkMinutesInput.IsEnabled = enabled;
            BreakMinutesInput.IsEnabled = enabled;
        }

        // ── event handlers ──────────────────────────────────────

        private void OnTimerTick(object? sender, EventArgs e)
        {
            _remainingSeconds--;

            if (_remainingSeconds <= 0)
            {
                if (_isWorkPhase)
                {
                    // Work finished → count cycle, switch to break, auto-start
                    _completedCycles++;
                    _history.Add($"{DateTime.Now:HH:mm} — cykl {_completedCycles}");
                    HistoryList.ItemsSource = _history.ToArray();
                    _isWorkPhase = false;
                    _remainingSeconds = GetBreakSeconds();
                }
                else
                {
                    // Break finished → switch back to work, auto-start
                    _isWorkPhase = true;
                    _remainingSeconds = GetWorkSeconds();
                }
            }

            UpdateDisplay();
        }

        private void OnStartPauseClicked(object? sender, RoutedEventArgs e)
        {
            if (_isRunning)
            {
                // Pause
                _timer.Stop();
                _isRunning = false;
                StartPauseButton.Content = "Start";
                SetInputsEnabled(true);
            }
            else
            {
                // Start / Resume
                _timer.Start();
                _isRunning = true;
                StartPauseButton.Content = "Pauza";
                SetInputsEnabled(false);
            }
        }

        private void OnResetClicked(object? sender, RoutedEventArgs e)
        {
            _timer.Stop();
            _isRunning = false;
            _isWorkPhase = true;
            _completedCycles = 0;
            _remainingSeconds = GetWorkSeconds();

            StartPauseButton.Content = "Start";
            SetInputsEnabled(true);
            UpdateDisplay();
        }

        private void OnSettingChanged(object? sender, NumericUpDownValueChangedEventArgs e)
        {
            // Update display only when timer is not running (inputs are disabled while running)
            if (!_isRunning && _isWorkPhase)
            {
                _remainingSeconds = GetWorkSeconds();
                UpdateDisplay();
            }
            else if (!_isRunning && !_isWorkPhase)
            {
                _remainingSeconds = GetBreakSeconds();
                UpdateDisplay();
            }
        }
    }
