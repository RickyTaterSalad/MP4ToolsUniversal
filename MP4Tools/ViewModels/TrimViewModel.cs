using Avalonia.Media.Imaging;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MP4Tools.Services;
using MP4ToolsLib;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace MP4Tools.ViewModels;

internal class ExportTrimState
{
	public List<StartStopRange> StartStopRanges { get; set; } = new List<StartStopRange>();
	public string InputFile { get; set; }
	public string OutputFolderName { get; set; }
}

public partial class TrimViewModel : MP4ViewModelBase
{
	protected override LogOperationSource OperationLogSource => LogOperationSource.Trim;

	public static IReadOnlyList<int> Range { get; } = TimeRange.Range;

	private string _operationStatus = string.Empty;
	public string OperationStatus
	{
		get => _operationStatus;
		set => SetProperty(ref _operationStatus, value);
	}

	private TimeSpan _inputDuration = TimeSpan.Zero;

	private CancellationTokenSource _previewCts;
	private const int PreviewMaxWidth = 960;
	private const int HoverPreviewMaxWidth = 420;
	private const int PreviewDebounceMs = 300;
	private readonly Dictionary<string, (Bitmap Start, Bitmap End)> _rangeHoverPreviewCache = new(StringComparer.Ordinal);
	private readonly object _rangeHoverPreviewCacheLock = new();

	private Bitmap _startPreviewImage;
	public Bitmap StartPreviewImage
	{
		get => _startPreviewImage;
		private set
		{
			var previous = _startPreviewImage;
			if (SetProperty(ref _startPreviewImage, value))
			{
				OnPropertyChanged(nameof(HasStartPreviewImage));
				previous?.Dispose();
			}
		}
	}

	public bool HasStartPreviewImage => _startPreviewImage != null;

	private Bitmap _endPreviewImage;
	public Bitmap EndPreviewImage
	{
		get => _endPreviewImage;
		private set
		{
			var previous = _endPreviewImage;
			if (SetProperty(ref _endPreviewImage, value))
			{
				OnPropertyChanged(nameof(HasEndPreviewImage));
				previous?.Dispose();
			}
		}
	}

	public bool HasEndPreviewImage => _endPreviewImage != null;

	private string _previewStatus = "Previews appear when a video is loaded.";
	public string PreviewStatus
	{
		get => _previewStatus;
		private set => SetProperty(ref _previewStatus, value);
	}

	private void ReportTrimStep(string message)
	{
		var m = message ?? string.Empty;
		if (Dispatcher.UIThread.CheckAccess())
			OperationStatus = m;
		else
			Dispatcher.UIThread.Post(() => OperationStatus = m);
	}

	protected override Task Clear()
	{
		OperationStatus = string.Empty;
		ClearTimeRanges();
		ClearPreviews("Previews appear when a video is loaded.");
		return base.Clear();
	}

	public ObservableCollection<StartStopRange> TrimRanges { get; set; }

	private StartStopRange _selectedStartStopRange;
	public StartStopRange SelectedStartStopRange
	{
		get => _selectedStartStopRange;
		set
		{
			SetProperty(ref _selectedStartStopRange, value);
			OnPropertyChanged(nameof(HasSelectedRange));
			SchedulePreviewRefresh();
		}
	}
	public bool IsHoursRangeEnabled => VideoHourRange.Count > 1;

	private List<int> _videoHourRange;

	public IReadOnlyList<int> VideoHourRange
	{
		get
		{
			if (_videoHourRange == null)
			{
				_videoHourRange = new List<int>(TimeRange.Range);
			}
			return _videoHourRange;
		}
		set
		{
			var list = value == null ? new List<int>(TimeRange.Range) : new List<int>(value);
			SetProperty(ref _videoHourRange, list);
			OnPropertyChanged(nameof(IsHoursRangeEnabled));
		}
	}

	private List<int> _videMinuteRange;

	public IReadOnlyList<int> VideoMinuteRange
	{
		get
		{
			if (_videMinuteRange == null)
			{
				_videMinuteRange = new List<int>(TimeRange.Range);
			}
			return _videMinuteRange;
		}
		set
		{
			var list = value == null ? new List<int>(TimeRange.Range) : new List<int>(value);
			SetProperty(ref _videMinuteRange, list);
		}
	}

	private List<int> _startVideoMinuteRange = new(TimeRange.Range);
	private List<int> _startVideoSecondRange = new(TimeRange.Range);
	private List<int> _endVideoMinuteRange = new(TimeRange.Range);
	private List<int> _endVideoSecondRange = new(TimeRange.Range);
	private bool _suppressDraftRangeClamp;

	public IReadOnlyList<int> StartVideoMinuteRange => _startVideoMinuteRange;
	public IReadOnlyList<int> StartVideoSecondRange => _startVideoSecondRange;
	public IReadOnlyList<int> EndVideoMinuteRange => _endVideoMinuteRange;
	public IReadOnlyList<int> EndVideoSecondRange => _endVideoSecondRange;

	private int MaxDraftTotalSeconds =>
		_inputDuration <= TimeSpan.Zero
			? int.MaxValue
			: Math.Max(0, (int)_inputDuration.TotalSeconds);

	private bool _canTrim = false;
	public bool CanTrim
	{
		get => _canTrim;
		set
		{
			if (!Dispatcher.UIThread.CheckAccess())
			{
				Dispatcher.UIThread.Post(() => CanTrim = value);
				return;
			}

			SetProperty(ref _canTrim, value);
		}
	}

	private string _outputFolder = string.Empty;
	public string OutputFolder
	{
		get
		{
			if (string.IsNullOrWhiteSpace(_outputFolder))
			{
				_outputFolder = Path.Combine(DefaultOutputPathRuntime.Directory, OutputFolderName);
			}
			return _outputFolder;
		}
		set
		{
			SetProperty(ref _outputFolder, value);
		}
	}

	private string _outputFolderName = string.Empty;
	public string OutputFolderName
	{
		get
		{
			if (string.IsNullOrWhiteSpace(_outputFolderName))
			{
				_outputFolderName = $"trim_combine_{DateTime.Now:yyyyMMddTHHmmss}";
			}
			return _outputFolderName;
		}
		set
		{
			SetProperty(ref _outputFolderName, value);
			// OutputFolder is lazily cached based on OutputFolderName.
			// If the name changes, invalidate the cache so subsequent operations write to the intended folder.
			_outputFolder = string.Empty;
			OnPropertyChanged(nameof(OutputFolder));
		}
	}

	public bool HasSelectedRange => _selectedStartStopRange != null;

	private bool _isStartRangeEnabled = true;
	public bool IsStartRangeEnabled
	{
		get => _isStartRangeEnabled;
		set
		{
			// At least one of start/end must stay enabled.
			if (!value && !_isEndRangeEnabled)
			{
				OnPropertyChanged(nameof(IsStartRangeEnabled));
				return;
			}
			if (SetProperty(ref _isStartRangeEnabled, value))
				SchedulePreviewRefresh();
		}
	}

	private bool _isEndRangeEnabled = true;
	public bool IsEndRangeEnabled
	{
		get => _isEndRangeEnabled;
		set
		{
			if (!value && !_isStartRangeEnabled)
			{
				OnPropertyChanged(nameof(IsEndRangeEnabled));
				return;
			}
			if (SetProperty(ref _isEndRangeEnabled, value))
				SchedulePreviewRefresh();
		}
	}

	public TimeRange StartRange { get; } = new TimeRange();
	public TimeRange EndRange { get; } = new TimeRange();

	public AsyncRelayCommand TrimCommand { get; private set; }
	public AsyncRelayCommand TrimAndCombineCommand { get; private set; }

	public RelayCommand AddTimeRangeCommand { get; private set; }

	public RelayCommand RemoveTimeRangeCommand { get; private set; }

	public RelayCommand ClearTimeRangesCommand { get; private set; }

	public RelayCommand ResetTimeRangeCommand { get; private set; }


	protected override void OnSettingsApplied()
	{
		_outputFolder = string.Empty;
		OnPropertyChanged(nameof(OutputFolder));
	}

	public TrimViewModel()
	{
		_selectedStartStopRange = null;
		TrimRanges = new ObservableCollection<StartStopRange>();
		TrimRanges.CollectionChanged += (_, _) => RefreshTrimAvailability();

		_videoHourRange = new List<int>(TimeRange.Range);
		_videMinuteRange = new List<int>(TimeRange.Range);

		StartRange.PropertyChanged += OnDraftRangePropertyChanged;
		EndRange.PropertyChanged += OnDraftRangePropertyChanged;

		ResetTimeRangeCommand = new RelayCommand(() =>
		{
			IsStartRangeEnabled = true;
			IsEndRangeEnabled = true;
			_suppressDraftRangeClamp = true;
			try
			{
				StartRange.Hours = 0;
				StartRange.Minutes = 0;
				StartRange.Seconds = 0;
				EndRange.Hours = 0;
				EndRange.Minutes = 0;
				EndRange.Seconds = 0;
			}
			finally
			{
				_suppressDraftRangeClamp = false;
			}
			RebuildAllDraftTimePickers();
			SchedulePreviewRefresh();
		});

		TrimAndCombineCommand = new AsyncRelayCommand(async () => await TrimAndCombineAsync());
		TrimCommand = new AsyncRelayCommand(async () => await TrimAndCombineAsync(false));
		AddTimeRangeCommand = new RelayCommand(() =>
		{
			if (string.IsNullOrWhiteSpace(InputPath) || !File.Exists(InputPath))
			{
				Logger.Log("Add range: select an input video first.");
				return;
			}
			if (_inputDuration <= TimeSpan.Zero)
			{
				Logger.Log("Add range: video duration not loaded yet — wait for the input file to finish probing.");
				return;
			}

			var start = IsStartRangeEnabled ? StartRange.Clone() : new TimeRange();
			TimeRange end = null;
			var hasEndBound = IsEndRangeEnabled;
			if (IsEndRangeEnabled)
			{
				var endSeconds = EndRange.TotalSeconds;
				// At or past clip end → keep through EOF (no explicit -t).
				if (endSeconds >= _inputDuration.TotalSeconds)
				{
					hasEndBound = false;
					end = null;
				}
				else
				{
					end = EndRange.Clone();
				}
			}

			var range = new StartStopRange(start, end)
			{
				InputPath = InputPath,
				HasEndBound = hasEndBound,
				SelectedDrawTextPosition = DrawTextPosition.TopLeft
			};
			if (range.IsValidRange() && IsRangeWithinInputBounds(range))
			{
				TrimRanges.Add(range);
				PrefetchRangeHoverPreviewAsync(range);
			}
			else if (!range.IsValidRange())
				Logger.Log("Add range: end time must be after start.");
			else
				Logger.Log($"Add range: selection exceeds clip duration (~{_inputDuration}).");
		});

		RemoveTimeRangeCommand = new RelayCommand(() =>
		{
			if (SelectedStartStopRange != null)
			{
				try
				{
					TrimRanges.Remove(SelectedStartStopRange);
				}
				catch
				{
					//
				}
				SelectedStartStopRange = null;
			}
		});
		ClearTimeRangesCommand = new RelayCommand(() =>
		{
			ClearTimeRanges();
		});
	}

	protected override async void OnInputPathSet()
	{
		try
		{
			if (string.IsNullOrWhiteSpace(InputPath) || !File.Exists(InputPath))
			{
				ClearPreviews("Previews appear when a video is loaded.");
				return;
			}

			PreviewStatus = "Loading video…";
			await ReadInputVideoBitDepthAsync().ConfigureAwait(true);
			await ReadFileInfoAsync().ConfigureAwait(true);
			SchedulePreviewRefresh();
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"[Trim OnInputPathSet] {ex}");
			Logger.Log($"Trim input load: {ex.Message}");
			ClearPreviews($"Preview unavailable: {ex.Message}");
		}
	}

	private void OnDraftRangePropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (_suppressDraftRangeClamp)
			return;
		if (e.PropertyName is not (nameof(TimeRange.Hours) or nameof(TimeRange.Minutes) or nameof(TimeRange.Seconds)))
			return;

		if (ReferenceEquals(sender, StartRange))
			RebuildStartDraftTimePickersAndClamp();
		else if (ReferenceEquals(sender, EndRange))
			RebuildEndDraftTimePickersAndClamp();

		SchedulePreviewRefresh();
	}

	private void RebuildAllDraftTimePickers()
	{
		RebuildStartDraftTimePickersAndClamp();
		RebuildEndDraftTimePickersAndClamp();
	}

	private void RebuildStartDraftTimePickersAndClamp()
	{
		RebuildDraftTimePickersAndClamp(
			StartRange,
			ref _startVideoMinuteRange,
			ref _startVideoSecondRange,
			nameof(StartVideoMinuteRange),
			nameof(StartVideoSecondRange));
	}

	private void RebuildEndDraftTimePickersAndClamp()
	{
		RebuildDraftTimePickersAndClamp(
			EndRange,
			ref _endVideoMinuteRange,
			ref _endVideoSecondRange,
			nameof(EndVideoMinuteRange),
			nameof(EndVideoSecondRange));
	}

	private void RebuildDraftTimePickersAndClamp(
		TimeRange range,
		ref List<int> minuteRange,
		ref List<int> secondRange,
		string minutePropertyName,
		string secondPropertyName)
	{
		var maxTotal = MaxDraftTotalSeconds;
		_suppressDraftRangeClamp = true;
		try
		{
			if (maxTotal == int.MaxValue)
			{
				minuteRange = [.. TimeRange.Range];
				secondRange = [.. TimeRange.Range];
				OnPropertyChanged(minutePropertyName);
				OnPropertyChanged(secondPropertyName);
				return;
			}

			ClampDraftTimeRangeToMax(range, maxTotal);

			var maxHours = maxTotal / 3600;
			if (range.Hours > maxHours)
				range.Hours = maxHours;

			var remainingAfterHours = Math.Max(0, maxTotal - range.Hours * 3600);
			var maxMinutes = Math.Min(59, remainingAfterHours / 60);
			minuteRange = [.. Enumerable.Range(0, maxMinutes + 1)];
			if (range.Minutes > maxMinutes)
				range.Minutes = maxMinutes;

			var remainingAfterMinutes = Math.Max(0, remainingAfterHours - range.Minutes * 60);
			var maxSeconds = Math.Min(59, remainingAfterMinutes);
			secondRange = [.. Enumerable.Range(0, maxSeconds + 1)];
			if (range.Seconds > maxSeconds)
				range.Seconds = maxSeconds;
		}
		finally
		{
			_suppressDraftRangeClamp = false;
		}

		OnPropertyChanged(minutePropertyName);
		OnPropertyChanged(secondPropertyName);
	}

	private static void ClampDraftTimeRangeToMax(TimeRange range, int maxTotalSeconds)
	{
		maxTotalSeconds = Math.Max(0, maxTotalSeconds);
		if ((int)range.TotalSeconds <= maxTotalSeconds)
			return;

		var ts = TimeSpan.FromSeconds(maxTotalSeconds);
		range.Hours = (int)ts.TotalHours;
		range.Minutes = ts.Minutes;
		range.Seconds = ts.Seconds;
	}

	private void SchedulePreviewRefresh()
	{
		if (string.IsNullOrWhiteSpace(InputPath) && SelectedStartStopRange == null)
		{
			ClearPreviews("Previews appear when a video is loaded.");
			return;
		}

		_previewCts?.Cancel();
		_previewCts?.Dispose();
		var cts = new CancellationTokenSource();
		_previewCts = cts;
		_ = RefreshPreviewsDebouncedAsync(cts);
	}

	private async Task RefreshPreviewsDebouncedAsync(CancellationTokenSource cts)
	{
		try
		{
			await Task.Delay(PreviewDebounceMs, cts.Token).ConfigureAwait(true);
			PreviewStatus = "Updating previews…";
			await RefreshPreviewsAsync(cts.Token).ConfigureAwait(true);
		}
		catch (OperationCanceledException)
		{
			// superseded
		}
		catch (Exception ex)
		{
			PreviewStatus = $"Preview failed: {ex.Message}";
			Debug.WriteLine($"[Trim preview] {ex}");
		}
	}

	private async Task RefreshPreviewsAsync(CancellationToken ct)
	{
		ResolvePreviewTargets(out var videoPath, out var startSeconds, out var endSeconds, out var endLabel);

		if (string.IsNullOrWhiteSpace(videoPath) || !File.Exists(videoPath))
		{
			ClearPreviews("Previews appear when a video is loaded.");
			return;
		}

		string startPath = null;
		string endPath = null;
		Bitmap startBitmap = null;
		Bitmap endBitmap = null;
		try
		{
			startPath = await IntroFrameExtractor.ExtractFrameAtAsync(
					videoPath, startSeconds, PreviewMaxWidth, ct, _ => { })
				.ConfigureAwait(false);
			endPath = await IntroFrameExtractor.ExtractFrameAtAsync(
					videoPath, endSeconds, PreviewMaxWidth, ct, _ => { })
				.ConfigureAwait(false);

			ct.ThrowIfCancellationRequested();

			startBitmap = new Bitmap(startPath);
			endBitmap = new Bitmap(endPath);

			void Apply()
			{
				StartPreviewImage = startBitmap;
				EndPreviewImage = endBitmap;
				startBitmap = null;
				endBitmap = null;
				PreviewStatus = $"Start {FormatPreviewTime(startSeconds)} · End {endLabel}";
			}

			if (Dispatcher.UIThread.CheckAccess())
				Apply();
			else
				await Dispatcher.UIThread.InvokeAsync(Apply);
		}
		finally
		{
			startBitmap?.Dispose();
			endBitmap?.Dispose();
			TempPathHelper.DeleteTemporaryFileUnlessRetained(startPath);
			TempPathHelper.DeleteTemporaryFileUnlessRetained(endPath);
		}
	}

	private void ResolvePreviewTargets(
		out string videoPath,
		out double startSeconds,
		out double endSeconds,
		out string endLabel)
	{
		var selected = SelectedStartStopRange;
		if (selected != null)
		{
			videoPath = ResolveRangeInputPath(selected);
			if (string.IsNullOrWhiteSpace(videoPath))
				videoPath = InputPath;

			startSeconds = selected.StartRange?.TotalSeconds ?? 0;
			if (!selected.HasEndBound || selected.EndRange == null)
			{
				endSeconds = ResolveNearEofSeconds(videoPath);
				endLabel = "end";
			}
			else
			{
				endSeconds = selected.EndRange.TotalSeconds;
				endLabel = FormatPreviewTime(endSeconds);
			}
			return;
		}

		videoPath = InputPath;
		startSeconds = IsStartRangeEnabled ? StartRange.TotalSeconds : 0;
		if (!IsEndRangeEnabled)
		{
			endSeconds = ResolveNearEofSeconds(videoPath);
			endLabel = "end";
		}
		else
		{
			endSeconds = EndRange.TotalSeconds;
			if (_inputDuration > TimeSpan.Zero && endSeconds >= _inputDuration.TotalSeconds)
			{
				endSeconds = ResolveNearEofSeconds(videoPath);
				endLabel = "end";
			}
			else
			{
				endLabel = FormatPreviewTime(endSeconds);
			}
		}
	}

	private double ResolveNearEofSeconds(string videoPath)
	{
		if (_inputDuration > TimeSpan.Zero
			&& (string.IsNullOrWhiteSpace(videoPath)
				|| string.Equals(videoPath, InputPath, StringComparison.OrdinalIgnoreCase)))
		{
			return Math.Max(0, _inputDuration.TotalSeconds);
		}

		// Selected range may use a different source; fall back to a small seek from 0
		// when duration for that file is unknown in this VM.
		return Math.Max(0, _inputDuration.TotalSeconds);
	}

	private static string FormatPreviewTime(double seconds)
	{
		var ts = TimeSpan.FromSeconds(Math.Max(0, seconds));
		if (ts.TotalHours >= 1)
			return $"{(int)ts.TotalHours:00}:{ts.Minutes:00}:{ts.Seconds:00}";
		return $"{ts.Minutes:00}:{ts.Seconds:00}";
	}

	private void ClearPreviews(string status)
	{
		_previewCts?.Cancel();
		StartPreviewImage = null;
		EndPreviewImage = null;
		PreviewStatus = status ?? string.Empty;
		ClearRangeHoverPreviewCache();
	}

	/// <summary>
	/// Loads (or returns cached) start/end thumbnails for a list range.
	/// Bitmaps are owned by the trim VM cache — do not dispose the returned instances.
	/// </summary>
	public async Task<(Bitmap Start, Bitmap End)?> GetOrLoadRangeHoverPreviewsAsync(
		StartStopRange range,
		CancellationToken ct = default)
	{
		if (range == null)
			return null;

		var cacheKey = BuildRangeHoverCacheKey(range);
		lock (_rangeHoverPreviewCacheLock)
		{
			if (_rangeHoverPreviewCache.TryGetValue(cacheKey, out var cached))
				return cached;
		}

		ResolveRangePreviewTimes(range, out var videoPath, out var startSeconds, out var endSeconds);
		if (string.IsNullOrWhiteSpace(videoPath) || !File.Exists(videoPath))
			return null;

		string startPath = null;
		string endPath = null;
		Bitmap startBitmap = null;
		Bitmap endBitmap = null;
		try
		{
			startPath = await IntroFrameExtractor.ExtractFrameAtAsync(
					videoPath, startSeconds, HoverPreviewMaxWidth, ct, _ => { })
				.ConfigureAwait(false);
			endPath = await IntroFrameExtractor.ExtractFrameAtAsync(
					videoPath, endSeconds, HoverPreviewMaxWidth, ct, _ => { })
				.ConfigureAwait(false);
			ct.ThrowIfCancellationRequested();

			startBitmap = new Bitmap(startPath);
			endBitmap = new Bitmap(endPath);
			var pair = (startBitmap, endBitmap);

			lock (_rangeHoverPreviewCacheLock)
			{
				if (_rangeHoverPreviewCache.TryGetValue(cacheKey, out var raced))
				{
					startBitmap.Dispose();
					endBitmap.Dispose();
					startBitmap = null;
					endBitmap = null;
					return raced;
				}
				_rangeHoverPreviewCache[cacheKey] = pair;
			}

			startBitmap = null;
			endBitmap = null;
			return pair;
		}
		finally
		{
			startBitmap?.Dispose();
			endBitmap?.Dispose();
			TempPathHelper.DeleteTemporaryFileUnlessRetained(startPath);
			TempPathHelper.DeleteTemporaryFileUnlessRetained(endPath);
		}
	}

	public void PrefetchRangeHoverPreviewAsync(StartStopRange range)
	{
		if (range == null)
			return;
		_ = PrefetchRangeHoverPreviewCoreAsync(range);
	}

	private async Task PrefetchRangeHoverPreviewCoreAsync(StartStopRange range)
	{
		try
		{
			await GetOrLoadRangeHoverPreviewsAsync(range, CancellationToken.None).ConfigureAwait(false);
		}
		catch (Exception ex)
		{
			Logger.Log($"Hover preview failed: {ex.Message}");
		}
	}

	private void ResolveRangePreviewTimes(
		StartStopRange range,
		out string videoPath,
		out double startSeconds,
		out double endSeconds)
	{
		videoPath = ResolveRangeInputPath(range);
		if (string.IsNullOrWhiteSpace(videoPath))
			videoPath = InputPath;

		startSeconds = range.StartRange?.TotalSeconds ?? 0;
		if (!range.HasEndBound || range.EndRange == null)
			endSeconds = ResolveNearEofSeconds(videoPath);
		else
			endSeconds = range.EndRange.TotalSeconds;
	}

	private string BuildRangeHoverCacheKey(StartStopRange range)
	{
		ResolveRangePreviewTimes(range, out var videoPath, out var startSeconds, out var endSeconds);
		return string.Create(
			System.Globalization.CultureInfo.InvariantCulture,
			$"{videoPath}|{startSeconds:0.###}|{endSeconds:0.###}|{range.HasEndBound}");
	}

	private void ClearRangeHoverPreviewCache()
	{
		List<(Bitmap Start, Bitmap End)> doomed;
		lock (_rangeHoverPreviewCacheLock)
		{
			doomed = _rangeHoverPreviewCache.Values.ToList();
			_rangeHoverPreviewCache.Clear();
		}
		foreach (var (start, end) in doomed)
		{
			start?.Dispose();
			end?.Dispose();
		}
	}

	/// <summary>Uses a dropped video file as the Trim source.</summary>
	public bool AcceptDroppedVideoFile(string filePath)
	{
		if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
			return false;

		SetFile(filePath);
		return true;
	}

	private async Task TrimAndCombineAsync(bool combine = true)
	{
		if (!CanTrim || CanStop)
			return;

		CanTrim = false;

		if (!Directory.Exists(OutputFolder))
		{
			Directory.CreateDirectory(OutputFolder);
		}
		var logOutputPath = Path.Combine(OutputFolder, "log.txt");
		var logged_ffmpeg_output = new System.Collections.Concurrent.ConcurrentQueue<string>();
		EventHandler<string> handler = (s, msg) =>
		{
			if (string.IsNullOrWhiteSpace(msg))
				return;
			logged_ffmpeg_output.Enqueue(msg);
			while (logged_ffmpeg_output.Count > 4000 && logged_ffmpeg_output.TryDequeue(out _))
			{
			}
		};
		Logger.LogMessageReceived += handler;
		var ct = BeginFfmpegOperation();
		ReportTrimStep(combine ? "Starting trim and combine…" : "Starting trim…");
		var cleanupSegmentsAfterSuccess = combine && UiBehaviorSettingsRuntime.DeleteTrimSegmentsAfterTrimAndCombine;
		try
		{
			await Task.Run(async () => await TrimAndCombineAsyncInternal(OutputFolder, combine, cleanupSegmentsAfterSuccess, ct), ct).ConfigureAwait(false);
		}
		catch (OperationCanceledException)
		{
			Logger.Log("Trim cancelled.");
			ReportTrimStep("Cancelled.");
		}
		catch (Exception ex)
		{
			Logger.Log($"Error occurred while combining files: {ex.Message}");
			ReportTrimStep($"Failed: {ex.Message}");
		}
		finally
		{
			try
			{
				if (!logged_ffmpeg_output.IsEmpty && !string.IsNullOrWhiteSpace(logOutputPath) && Path.GetDirectoryName(logOutputPath) != null && Directory.Exists(Path.GetDirectoryName(logOutputPath)))
				{
					try
					{
						File.WriteAllLines(logOutputPath, logged_ffmpeg_output.ToArray());
					}
					catch (Exception ex)
					{
						Logger.Log($"Failed to write log file: {ex.Message}");
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Log($"Unexpected error during log file handling: {ex.Message}");
			}

			EndFfmpegOperation();
		}
		Logger.LogMessageReceived -= handler;
	}

	private async Task TrimAndCombineAsyncInternal(string outTrimmedFolder, bool combine, bool deleteIntermediateSegmentsFolderOnSuccess, CancellationToken ct)
	{
		var validRanges = TrimRanges.Where(IsProcessableTrimRange).ToList();
		if (validRanges.Count == 0)
		{
			ReportTrimStep("Stopped: no valid time ranges.");
			return;
		}

		var trimPipelineSucceeded = true;
		Logger.Log("Starting trim and combine...");
		CanTrim = false;
		var tempFilesToDelete = new List<string>();
		try
		{
			var segmentsFolder = EnsureTrimSegmentsFolder(outTrimmedFolder);
			Logger.Log($"Intermediate trim segments: {segmentsFolder}");
			List<string> outputPaths = new List<string>();
			for (var ri = 0; ri < validRanges.Count; ri++)
			{
				var trim = validRanges[ri];
				ct.ThrowIfCancellationRequested();
				ReportTrimStep($"Trimming segment {ri + 1} of {validRanges.Count}…");
				Logger.Log($"Trimming {trim.SourceFileName}: {trim.StartRange} - {trim.EndRange}");
				outputPaths.Add(await TrimRangeAsync(trim, segmentsFolder, ct).ConfigureAwait(false));
			}

			if (outputPaths.Any(static p => string.IsNullOrWhiteSpace(p) || !File.Exists(p)))
			{
				trimPipelineSucceeded = false;
				Logger.Log("Trim failed: segment file(s) missing. FFmpeg steps above may show ** Exit Code ** — RunAndLog does not stop the pipeline when encode fails.");
				ReportTrimStep("Failed: trim did not produce all segment files.");
				Logger.Log(combine ? "Trim and combine failed; keeping trim ranges." : "Trim failed; keeping trim ranges.");
				return;
			}

			if (!combine)
			{
				ClearTimeRanges();
				Logger.Log("Trim complete.");
				ReportTrimStep("Trim finished successfully.");
				if (UiBehaviorSettingsRuntime.OpenOutputFolderOnComplete)
					FolderOpener.OpenContainingFolderIfExists(outTrimmedFolder);
				return;
			}

			var finalCombinedPath = FFMpegUtils.Instance.CleanupPath(Path.Combine(outTrimmedFolder, "trim_combined.mp4"));
			WriteTrimExport(finalCombinedPath);
			if (outputPaths.Count == 1)
			{
				ReportTrimStep("Writing final file…");
				Logger.Log("Only one trimmed output. Copying to final output...");
				try
				{
					if (File.Exists(outputPaths[0]))
					{
						if (File.Exists(finalCombinedPath))
							throw new IOException($"Trim output already exists: {finalCombinedPath}");
						File.Copy(outputPaths[0], finalCombinedPath, overwrite: false);
						Logger.Log("Final Output:");
						Logger.Log(finalCombinedPath);
					}
				}
				catch (Exception ex)
				{
					trimPipelineSucceeded = false;
					Debug.WriteLine($"[TrimAndCombineAsync][SingleOutputCopyError] {ex}");
					Logger.Log($"Copy Error: {ex.Message}");
					ReportTrimStep($"Failed: {ex.Message}");
				}
			}
			else if (outputPaths.Count > 1)
			{
				ReportTrimStep("Combining trimmed segments…");
				var resolveSafe = EncodingSettingsRuntime.Current.UseResolveSafeEncoding;
				if (resolveSafe)
				{
					Logger.Log("Combining trimmed files (concat demuxer, stream copy — segments already Resolve-safe)...");
					var fileList = TempPathHelper.GetTempFileName();
					try
					{
						File.WriteAllLines(fileList, outputPaths.Select(x => $"file '{ConcatPath.EscapeDemuxerPath(x)}'"));
						var concatOpts = new List<FfmpegOption?>
						{
							FfmpegOption.Unary(FfmpegArguments.OverwriteOutputFile),
							FfmpegOption.Pair(FfmpegArguments.InputFormat, FfmpegArguments.InputFormatConcatDemuxer),
							FfmpegOption.Pair(FfmpegArguments.ConcatDemuxerSafeFlag, FfmpegArguments.ConcatDemuxerAllowAnyPath),
							FfmpegCommandLine.DefaultInputThreadQueue(),
							FfmpegOption.Pair(FfmpegArguments.Input, FfmpegCommandLine.Quoted(fileList)),
							FfmpegOption.Pair(FfmpegArguments.SelectVideoCodec, FfmpegArguments.StreamCopy),
							FfmpegOption.Pair(FfmpegArguments.SelectAudioCodec, FfmpegArguments.StreamCopy),
							FfmpegOption.Positional(FfmpegCommandLine.Quoted(finalCombinedPath)),
						};

						await RunAndLogFFMpegAsync(FfmpegCommandLine.Build(concatOpts), ct).ConfigureAwait(false);
					}
					finally
					{
						TempPathHelper.DeleteTemporaryFileUnlessRetained(fileList);
					}
				}
				else
				{
					Logger.Log("Combining trimmed files (MPEG-TS stream copy)...");
					var tempTsFiles = new List<string>();
					var tsVideoBsf = MpegTsVideoBitstream.GetMp4ToAnnexBOption(
						resolveSafe ? "hevc" : InputProbeVideoCodecName);
					var audioCodecByPath = (await Task.WhenAll(outputPaths.Select(async input =>
					{
						ct.ThrowIfCancellationRequested();
						var aCodec = await FFMpegUtils.Instance
							.GetFirstAudioCodecNameAsync(input, ct, Logger.Log)
							.ConfigureAwait(false);
						return (input, aCodec);
					})).ConfigureAwait(false))
						.ToDictionary(x => x.input, x => x.aCodec, StringComparer.Ordinal);

					for (var ti = 0; ti < outputPaths.Count; ti++)
					{
						var input = outputPaths[ti];
						ct.ThrowIfCancellationRequested();
						ReportTrimStep($"Remuxing segment {ti + 1} of {outputPaths.Count} to MPEG-TS…");
						Logger.Log($"Remuxing trimmed segment to TS: {Path.GetFileName(input)}");
						var tsFile = Path.Combine(TempPathHelper.GetTempPath(), $"trim_part_{Guid.NewGuid():N}.ts");
						var tsParts = new List<FfmpegOption?>
						{
							FfmpegOption.Unary(FfmpegArguments.OverwriteOutputFile),
							FfmpegCommandLine.DefaultInputThreadQueue(),
							FfmpegOption.Pair(FfmpegArguments.Input, FfmpegCommandLine.Quoted(input)),
							FfmpegOption.Pair(FfmpegArguments.SelectVideoCodec, FfmpegArguments.StreamCopy),
							tsVideoBsf,
						};
						audioCodecByPath.TryGetValue(input, out var aCodec);
						if (MpegTsConcatAudio.ShouldTranscodeAudioMp4ToTs(aCodec))
							Logger.Log("Segment audio is Opus: using AAC in MPEG-TS intermediate.");
						MpegTsConcatAudio.AppendMp4ToTsAudioOptions(tsParts, aCodec);
						tsParts.Add(FfmpegOption.Pair(FfmpegArguments.InputFormat, FfmpegArguments.InputFormatMpegTs));
						tsParts.Add(FfmpegOption.Positional(FfmpegCommandLine.Quoted(tsFile)));
						await RunAndLogFFMpegAsync(FfmpegCommandLine.Build(tsParts), ct).ConfigureAwait(false);
						if (File.Exists(tsFile))
							tempTsFiles.Add(tsFile);
					}

					if (tempTsFiles.Count < 2)
					{
						trimPipelineSucceeded = false;
						Logger.Log("Combine failed: expected 2+ MPEG-TS parts but did not create them.");
						ReportTrimStep("Failed: combine step did not create intermediate parts.");
					}
					if (tempTsFiles.Count > 1)
					{
						ReportTrimStep("Concatenating MPEG-TS segments…");
						var concatInput = ConcatPath.JoinConcatProtocol(tempTsFiles.ToArray());
						await RunAndLogFFMpegAsync(FfmpegCommandLine.Build(
							FfmpegOption.Unary(FfmpegArguments.OverwriteOutputFile),
							FfmpegCommandLine.DefaultInputThreadQueue(),
							FfmpegOption.Pair(FfmpegArguments.Input, FfmpegCommandLine.Quoted(concatInput)),
							FfmpegOption.Pair(FfmpegArguments.SelectCodec, FfmpegArguments.StreamCopy),
							FfmpegOption.Positional(FfmpegCommandLine.Quoted(finalCombinedPath))), ct).ConfigureAwait(false);
					}

					try
					{
						foreach (var tempFile in tempTsFiles)
						{
							if (File.Exists(tempFile))
								TempPathHelper.DeleteTemporaryFileUnlessRetained(tempFile);
						}
					}
					catch (Exception e)
					{
						Logger.Log($"Error deleting temporary TS files: {e.Message}");
					}
				}

				Logger.Log("Completed combining trimmed files.");
				Logger.Log("Final Output:");
				Logger.Log(finalCombinedPath);
			}

			if (combine && trimPipelineSucceeded)
			{
				if (!File.Exists(finalCombinedPath))
				{
					trimPipelineSucceeded = false;
					Logger.Log($"Combine failed: final output was not created: {finalCombinedPath}");
					ReportTrimStep("Failed: final output was not created.");
				}
				else
				{
					try
					{
						var fi = new FileInfo(finalCombinedPath);
						if (fi.Length <= 0)
						{
							trimPipelineSucceeded = false;
							Logger.Log($"Combine failed: final output is empty: {finalCombinedPath}");
							ReportTrimStep("Failed: final output is empty.");
						}
					}
					catch (Exception ex)
					{
						trimPipelineSucceeded = false;
						Logger.Log($"Combine verification failed: {ex.Message}");
						ReportTrimStep($"Failed: {ex.Message}");
					}
				}
			}

			if (combine && trimPipelineSucceeded && deleteIntermediateSegmentsFolderOnSuccess
				&& !string.IsNullOrWhiteSpace(segmentsFolder)
				&& Directory.Exists(segmentsFolder))
			{
				try
				{
					Directory.Delete(segmentsFolder, recursive: true);
					Logger.Log($"Deleted intermediate segments folder: {segmentsFolder}");
				}
				catch (Exception ex)
				{
					Logger.Log($"Could not delete intermediate segments folder ({segmentsFolder}): {ex.Message}");
				}
			}

			try
			{
				foreach (var tempFile in tempFilesToDelete)
				{
					if (File.Exists(tempFile))
					{
						TempPathHelper.DeleteTemporaryFileUnlessRetained(tempFile);
					}
				}
			}
			catch
			{
				Logger.Log("Error deleting temporary files");
			}

			if (trimPipelineSucceeded)
			{
				ClearTimeRanges();
				Logger.Log("Trim and combine complete.");
				ReportTrimStep("Finished successfully.");
				if (UiBehaviorSettingsRuntime.OpenOutputFolderOnComplete)
					FolderOpener.OpenContainingFolderIfExists(outTrimmedFolder);
			}
			else
			{
				Logger.Log("Trim and combine failed; keeping trim ranges.");
			}
		}
		catch (OperationCanceledException)
		{
			Logger.Log("Trim cancelled; keeping trim ranges.");
			throw;
		}
		catch (Exception ex)
		{
			ReportTrimStep($"Failed: {ex.Message}");
			Logger.Log($"Trim failed: {ex.Message}");
			Logger.Log("Keeping trim ranges after failure.");
		}
		finally
		{
			RefreshTrimAvailability();
		}
	}

	private static string EnsureTrimSegmentsFolder(string mainOutputDirectory)
	{
		const string baseSegmentName = "trim";
		for (var i = 0; ; i++)
		{
			var name = i == 0 ? baseSegmentName : $"{baseSegmentName}{i}";
			var candidate = Path.Combine(mainOutputDirectory, name);
			if (Directory.Exists(candidate))
				continue;
			if (File.Exists(candidate))
				continue;
			Directory.CreateDirectory(candidate);
			return candidate;
		}
	}

	private async Task<string> TrimRangeAsync(StartStopRange range, string outFolder, CancellationToken ct)
	{
		string trimOutputPath = string.Empty;
		var sourcePath = ResolveRangeInputPath(range);
		if (string.IsNullOrWhiteSpace(sourcePath))
		{
			return trimOutputPath;
		}

		try
		{
			trimOutputPath = CreateTrimOutputPath(sourcePath, outFolder, range);
			var inputFullPath = Path.GetFullPath(sourcePath);
			if (!File.Exists(inputFullPath))
			{
				Logger.Log($"Trim skipped: input not found: {inputFullPath}");
				return string.Empty;
			}

			if (File.Exists(trimOutputPath))
				FileUtils.TryDeleteFile(trimOutputPath);

			if (!File.Exists(trimOutputPath))
			{
				string endString = null;
				if (range.HasEndBound && range.EndRange != null)
				{
					TimeSpan endSpan = new TimeSpan(range.EndRange.Hours, range.EndRange.Minutes, range.EndRange.Seconds);
					TimeSpan startSpan = new TimeSpan(range.StartRange.Hours, range.StartRange.Minutes, range.StartRange.Seconds);
					var dif = endSpan - startSpan;
					var totalHours = Math.Max(0, (int)dif.TotalHours);
					endString = $"{totalHours:00}:{dif.Minutes:00}:{dif.Seconds:00}";
				}
				var quotedInput = FfmpegCommandLine.Quoted(inputFullPath);
				var workDir = Path.GetDirectoryName(inputFullPath) ?? string.Empty;

				var encPrefs = EncodingSettingsRuntime.Current;
				var hwAccel = encPrefs.HardwareAcceleration;
				var resolveSafe = encPrefs.UseResolveSafeEncoding;

				string drawInner = null;
				if (!string.IsNullOrWhiteSpace(range.Label))
				{
					drawInner = DrawTextUtils.CreateVideoOverlayText(range.Label, range.SelectedDrawTextPosition).Trim('"');
				}

				if (resolveSafe && string.IsNullOrWhiteSpace(drawInner))
				{
					// Experiment 05: MPEG-TS roundtrip rebuilds timing; video stays stream-copied.
					Logger.Log(string.IsNullOrWhiteSpace(endString)
						? "Resolve-safe trim: MPEG-TS timing rebuild + Opus through EOF (video stream-copy)."
						: "Resolve-safe trim: MPEG-TS timing rebuild + Opus (video stream-copy).");
					await DaVinciMpegTsRoundtrip.TrimAsync(
						inputFullPath,
						trimOutputPath,
						range.StartRange.AsInputParameterString(),
						endString,
						encPrefs.TrimAudioCodec,
						ct,
						Logger.Log,
						(args, token, wd) => RunAndLogFFMpegAsync(args, token, wd),
						workDir,
						InputProbeVideoCodecName).ConfigureAwait(false);
				}
				else
				{
					var trimParts = new List<FfmpegOption?>();
					var encodingTail = new List<FfmpegOption?>();

					if (resolveSafe)
					{
						// Labels/overlays need a full encode; stream-copy cannot burn drawText.
						const bool encodeTenBit = true;
						Logger.Log(IsInput10Bit
							? $"Resolve-safe trim (label overlay): 10-bit Main10 HEVC ({VideoBitDepth}), CRF {DaVinciOutputEncoding.SoftwareCrf}, preset {DaVinciOutputEncoding.SoftwareEncoderPreset}."
							: $"Resolve-safe trim (label overlay): encoding to 10-bit Main10 HEVC (source {VideoBitDepth}), CRF {DaVinciOutputEncoding.SoftwareCrf}, preset {DaVinciOutputEncoding.SoftwareEncoderPreset}.");

						var vfOpt = DaVinciOutputEncoding.BuildVideoFilterOption(drawInner, hwAccel, encodeTenBit: encodeTenBit);
						var afOpt = DaVinciOutputEncoding.BuildAudioTimestampResetOption();
						DaVinciOutputEncoding.AppendVideoEncodeOptions(encodingTail, hwAccel, encodeTenBit);
						encodingTail.Add(FfmpegOption.Pair(FfmpegArguments.SelectAudioCodec, encPrefs.TrimAudioCodec));
						encodingTail.Add(FfmpegOption.Pair(FfmpegArguments.AudioChannels, "2"));
						encodingTail.Add(FfmpegOption.Pair(FfmpegArguments.AudioBitrate, "192k"));
						encodingTail.Add(FfmpegOption.Pair(FfmpegArguments.Vbr, "on"));
						DaVinciOutputEncoding.AppendPreInputHwOptions(trimParts, hwAccel);
						trimParts.AddRange(
							FfmpegOption.Pair(FfmpegArguments.SeekInputTimestamp, range.StartRange.AsInputParameterString()),
							FfmpegCommandLine.DefaultInputThreadQueue(),
							FfmpegOption.Pair(FfmpegArguments.Input, quotedInput),
							string.IsNullOrWhiteSpace(endString)
								? null
								: FfmpegOption.Pair(FfmpegArguments.LimitOutputDuration, endString),
							vfOpt,
							afOpt
						);
						DaVinciOutputEncoding.AppendPostInputHwOptions(trimParts, hwAccel);
					}
					else
					{
						Logger.Log(string.IsNullOrWhiteSpace(endString)
							? "Using fast stream-copy trim through EOF (end bound disabled)."
							: "Using fast stream-copy trim (Resolve-safe encoding disabled).");
						LegacyFastEncoding.AppendTrimOptions(
							trimParts,
							encodingTail,
							hwAccel,
							encPrefs.TrimAudioCodec,
							range.StartRange.AsInputParameterString(),
							quotedInput,
							endString,
							drawInner);
					}

					trimParts.AddRange(encodingTail);
					if (resolveSafe)
						DaVinciOutputEncoding.AppendMp4OutputOptions(trimParts);
					trimParts.Add(FfmpegOption.Positional(FfmpegCommandLine.Quoted(trimOutputPath)));

					var args = FfmpegCommandLine.Build(trimParts);
					await RunAndLogFFMpegAsync(args, ct, workDir).ConfigureAwait(false);
				}

				if (!File.Exists(trimOutputPath))
				{
					Logger.Log($"Trim failed: expected output was not created: {trimOutputPath}");
					return string.Empty;
				}
			}
			if (!File.Exists(trimOutputPath) || new FileInfo(trimOutputPath).Length <= 0)
			{
				Logger.Log($"Trim failed: expected output was not created: {trimOutputPath}");
				return string.Empty;
			}
		}
		catch (OperationCanceledException)
		{
			FileUtils.TryDeleteFile(trimOutputPath);
			throw;
		}
		catch (Exception e)
		{
			Logger.Log($"Error trimming range {range.StartRange} - {range.EndRange}: {e.Message}");
			FileUtils.TryDeleteFile(trimOutputPath);
			return string.Empty;
		}

		return trimOutputPath;
	}

	private void WriteTrimExport(string exportFile)
	{
		ExportState(FFMpegUtils.Instance.CleanupPath(Path.ChangeExtension(exportFile, ".json")));
	}

	private void ClearTimeRanges()
	{
		try
		{
			SelectedStartStopRange = null;
			TrimRanges.Clear();
		}
		catch
		{
			Logger.Log("Error clearing time ranges");
		}
		ClearRangeHoverPreviewCache();
		RefreshTrimAvailability();
	}

	private void RefreshTrimAvailability()
	{
		var hasProcessable = TrimRanges.Any(IsProcessableTrimRange);
		void Apply()
		{
			CanTrim = hasProcessable;
			CanClear = hasProcessable
				|| (!string.IsNullOrWhiteSpace(InputPath) && File.Exists(InputPath));
		}

		if (Dispatcher.UIThread.CheckAccess())
			Apply();
		else
			Dispatcher.UIThread.Post(Apply);
	}

	private static string ResolveRangeInputPath(StartStopRange range)
	{
		return range?.InputPath?.Trim() ?? string.Empty;
	}

	private static bool IsProcessableTrimRange(StartStopRange range)
	{
		if (range == null || range.StartRange == null || !range.IsValidRange())
			return false;
		var path = ResolveRangeInputPath(range);
		return !string.IsNullOrWhiteSpace(path) && File.Exists(path);
	}

	private string CreateTrimOutputPath(string inputPath, string outputFolder, StartStopRange startStopRange)
	{
		try
		{
			var fileName = Path.GetFileNameWithoutExtension(inputPath);
			var ext = Path.GetExtension(inputPath);
			var endLabel = startStopRange.HasEndBound
				? startStopRange.EndRange?.ToString() ?? "end"
				: "end";
			var labelPart = string.IsNullOrWhiteSpace(startStopRange.Label)
				? ""
				: "_" + FileUtils.SanitizeFileStem(startStopRange.Label);
			var outFileName = $"{fileName}_{startStopRange.StartRange}-{endLabel}{labelPart}{ext}".Replace(":", "_");
			return Path.Combine(outputFolder, outFileName);
		}
		catch
		{
			Logger.Log("Error creating trim output path, using temp file name");
		}
		return TempPathHelper.GetTempFileName();
	}

	/// <summary>Validates a draft range against the currently loaded input duration (add-range path only).</summary>
	private bool IsRangeWithinInputBounds(StartStopRange range)
	{
		if (range == null || range.StartRange == null)
		{
			return false;
		}
		if (_inputDuration <= TimeSpan.Zero)
		{
			return false;
		}
		var startSeconds = range.StartRange.TotalSeconds;
		var durationSeconds = _inputDuration.TotalSeconds;
		if (!range.HasEndBound)
		{
			return startSeconds >= 0 && startSeconds < durationSeconds;
		}
		if (range.EndRange == null)
		{
			return false;
		}
		var endSeconds = range.EndRange.TotalSeconds;
		if (endSeconds > durationSeconds)
		{
			Logger.Log("End seconds is longer than video duration");
			return false;
		}
		return startSeconds >= 0 && endSeconds > startSeconds && endSeconds <= durationSeconds;
	}

	public void ImportTrimFile(string file)
	{
		if (File.Exists(file))
		{
			try
			{
				var exportObj = JsonSerializer.Deserialize<ExportTrimState>(File.ReadAllText(file, encoding: System.Text.Encoding.UTF8));
				TrimRanges.Clear();
				InputPath = string.Empty;
				if (exportObj != null)
				{
					if (!string.IsNullOrWhiteSpace(exportObj.InputFile) && File.Exists(exportObj.InputFile))
					{
						InputPath = exportObj.InputFile;
					}
					if (exportObj.StartStopRanges != null)
					{
						foreach (var range in exportObj.StartStopRanges)
						{
							if (string.IsNullOrWhiteSpace(range.InputPath)
								&& !string.IsNullOrWhiteSpace(exportObj.InputFile))
							{
								range.InputPath = exportObj.InputFile;
							}
							range.Label = string.Empty;
							TrimRanges.Add(range);
							PrefetchRangeHoverPreviewAsync(range);
						}
					}
				}
				RefreshTrimAvailability();
			}
			catch (Exception e)
			{
				Debug.WriteLine($"[ImportTrimFile][Error] {e}");
				Logger.Log($"Import Error: {e.Message}");
			}
		}
	}

	public void ExportState(string outputFile)
	{
		var state = new ExportTrimState()
		{
			InputFile = InputPath,
			OutputFolderName = OutputFolderName,
		};
		state.StartStopRanges.AddRange(TrimRanges);
		var asJson = JsonSerializer.Serialize(state, new JsonSerializerOptions { WriteIndented = true });
		File.WriteAllText(outputFile, asJson, encoding: System.Text.Encoding.UTF8);
	}

	private async Task ReadFileInfoAsync()
	{
		VideoHourRange = [.. Range];
		VideoMinuteRange = [.. Range];
		StartRange.Hours = 0;
		StartRange.Minutes = 0;
		StartRange.Seconds = 0;
		EndRange.Hours = 0;
		EndRange.Minutes = 0;
		EndRange.Seconds = 0;
		_inputDuration = TimeSpan.Zero;
		RefreshTrimAvailability();
		try
		{
			var durationStr = await FFMpegUtils.Instance.GetFileDurationAsync(InputPath, CancellationToken.None, Logger.Log)
				.ConfigureAwait(false);

			// FFprobe -sexagesimal matches Combine (TimeRange.FromString); TimeSpan.TryParse fails on H:MM:SS.xxx.
			if (!TimeRange.TryParseMediaSeconds(durationStr, out var durationSeconds))
				return;
			var parsedSeconds = Math.Max(0d, durationSeconds - 1); // same 1s margin as before
			var parsedDuration = TimeSpan.FromSeconds(Math.Floor(parsedSeconds));

			await Dispatcher.UIThread.InvokeAsync(() =>
			{
				_inputDuration = parsedDuration;
				var hours = (int)_inputDuration.TotalHours;
				var min = _inputDuration.Minutes;
				var sec = _inputDuration.Seconds;
				VideoHourRange = [.. Enumerable.Range(0, hours + 1)];
				VideoMinuteRange = hours < 1
					? [.. Enumerable.Range(0, min + 1)]
					: [.. TimeRange.Range];

				_suppressDraftRangeClamp = true;
				try
				{
					// Default end to the max in-bounds time (do not +1 — that fails Add validation).
					EndRange.Hours = hours;
					EndRange.Minutes = min;
					EndRange.Seconds = sec;
				}
				finally
				{
					_suppressDraftRangeClamp = false;
				}

				RebuildAllDraftTimePickers();
				RefreshTrimAvailability();
			});
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"[ReadFileInfo][Error] {ex}");
			Logger.Log($"Read File Info Error: {ex.Message}");
		}
	}
}
