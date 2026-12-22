using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;

namespace MP4Tools.ViewModels
{
    public class LogViewModel : MP4ViewModelBase
    {
        private string _logText = string.Empty;
        private readonly StringBuilder _logBuffer = new();
        private readonly int _maxLogLines;
        private readonly ConcurrentQueue<string> _logQueue = new();
        private readonly object _batchLock = new();
        private bool _isBatchProcessing;

        private readonly TimeSpan _batchDelay = TimeSpan.FromMilliseconds(50);

        private string _lastFfmpegProgressLine = "";
        private int _ffmpegProgressSkipCount;
        private const int _ffmpegProgressSkipEvery = 20;

        private bool _autoScrollToBottom = true;
        private bool _canGoToSource;
        private string _goToSourceLabel = "Back to source";
        private readonly Action _navigateToSource;

        public RelayCommand ClearLogCommand { get; }
        public RelayCommand GoToSourceCommand { get; }

        /// <summary>Fires on the UI thread after <see cref="LogText"/> was replaced (append batch or clear).</summary>
        public event Action LogContentUpdated;

        public bool AutoScrollToBottom
        {
            get => _autoScrollToBottom;
            set => SetProperty(ref _autoScrollToBottom, value);
        }

        public bool CanGoToSource
        {
            get => _canGoToSource;
            private set
            {
                if (SetProperty(ref _canGoToSource, value))
                    GoToSourceCommand.NotifyCanExecuteChanged();
            }
        }

        public string GoToSourceLabel
        {
            get => _goToSourceLabel;
            private set => SetProperty(ref _goToSourceLabel, value);
        }

        public string LogText
        {
            get => _logText;
            private set => SetProperty(ref _logText, value);
        }

        public LogViewModel(Action navigateToSource)
        {
            _navigateToSource = navigateToSource ?? throw new ArgumentNullException(nameof(navigateToSource));
            _maxLogLines = GetConfiguredLogMaxLines();
            ClearLogCommand = new RelayCommand(ClearLog);
            GoToSourceCommand = new RelayCommand(() => _navigateToSource(), () => CanGoToSource);
            Logger.LogMessageReceived += OnLogMessageReceived;
            LogOperationTracker.Changed += OnLogOperationSourceChanged;
            RefreshGoToSource();
        }

        private void OnLogOperationSourceChanged(object sender, EventArgs e)
        {
            if (Dispatcher.UIThread.CheckAccess())
                RefreshGoToSource();
            else
                Dispatcher.UIThread.Post(RefreshGoToSource);
        }

        private void RefreshGoToSource()
        {
            var source = LogOperationTracker.Current;
            CanGoToSource = source != LogOperationSource.None;
            var name = LogOperationTracker.GetDisplayName(source);
            GoToSourceLabel = CanGoToSource ? $"Back to {name}" : "Back to source";
        }

        private readonly object _progressSkipLock = new();

        private bool ShouldSkipFfmpegProgress(string message)
        {
            lock (_progressSkipLock)
            {
                if (message.Contains("frame=") && message.Contains("fps="))
                {
                    if (message == _lastFfmpegProgressLine)
                    {
                        _ffmpegProgressSkipCount++;
                        if (_ffmpegProgressSkipCount >= _ffmpegProgressSkipEvery)
                        {
                            _ffmpegProgressSkipCount = 0;
                            return false;
                        }

                        return true;
                    }

                    _lastFfmpegProgressLine = message;
                    _ffmpegProgressSkipCount = 0;
                    return false;
                }

                _lastFfmpegProgressLine = "";
                _ffmpegProgressSkipCount = 0;
                return false;
            }
        }

        /// <summary>
        /// ffprobe packet CSV dumps (<c>[stdout] 1234.567,K__</c>) — never paint these in the UI.
        /// </summary>
        internal static bool IsHighVolumeProbeStdoutLine(string message)
        {
            if (string.IsNullOrEmpty(message) || !message.StartsWith("[stdout] ", StringComparison.Ordinal))
                return false;

            var payload = message.AsSpan("[stdout] ".Length).Trim();
            if (payload.IsEmpty || !char.IsDigit(payload[0]))
                return false;

            var comma = payload.IndexOf(',');
            if (comma <= 0 || comma >= payload.Length - 1)
                return false;

            // flags field is typically "K__", "___", or similar short token
            var flags = payload[(comma + 1)..].Trim();
            if (flags.Length is 0 or > 8)
                return false;
            foreach (var c in flags)
            {
                if (c is not ('_' or 'K' or 'D' or 'P' or 'B' or 'I'))
                    return false;
            }

            return true;
        }

        private void OnLogMessageReceived(object sender, string message)
        {
            if (ShouldSkipFfmpegProgress(message) || IsHighVolumeProbeStdoutLine(message))
                return;

            _logQueue.Enqueue($"[{DateTime.Now:HH:mm:ss}] {message}");

            lock (_batchLock)
            {
                if (!_isBatchProcessing)
                {
                    _isBatchProcessing = true;
                    _ = ProcessLogBatchAsync();
                }
            }
        }

        private async Task ProcessLogBatchAsync()
        {
            await Task.Delay(_batchDelay).ConfigureAwait(false);

            var batch = new List<string>();
            while (_logQueue.TryDequeue(out var entry))
                batch.Add(entry);

            try
            {
                if (batch.Count > 0)
                {
                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        foreach (var entry in batch)
                        {
                            if (_logBuffer.Length > 0)
                                _logBuffer.AppendLine();
                            _logBuffer.Append(entry);
                        }

                        TrimExcessLines();
                        LogText = _logBuffer.Length == 0 ? string.Empty : _logBuffer.ToString();
                        LogContentUpdated?.Invoke();
                    }, DispatcherPriority.Background);
                }
            }
            finally
            {
                lock (_batchLock)
                {
                    _isBatchProcessing = false;
                    if (_logQueue.Count > 0)
                        _ = ProcessLogBatchAsync();
                }
            }
        }

        private static int CountLines(StringBuilder sb)
        {
            if (sb.Length == 0)
                return 0;
            var n = 1;
            for (var i = 0; i < sb.Length; i++)
            {
                if (sb[i] == '\n')
                    n++;
            }

            return n;
        }

        private void TrimExcessLines()
        {
            var lines = CountLines(_logBuffer);
            var excess = lines - _maxLogLines;
            if (excess <= 0)
                return;

            var removed = 0;
            var removeThrough = 0;
            for (var i = 0; i < _logBuffer.Length && removed < excess; i++)
            {
                if (_logBuffer[i] != '\n')
                    continue;
                removed++;
                removeThrough = i + 1;
            }

            if (removeThrough > 0)
                _logBuffer.Remove(0, removeThrough);
        }

        public void ClearLog()
        {
            _logBuffer.Clear();
            LogText = string.Empty;
            LogContentUpdated?.Invoke();
        }
    }
}
