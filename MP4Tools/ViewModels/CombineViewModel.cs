using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MP4Tools.Services;
using MP4Tools.Views;
using MP4ToolsLib;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MP4Tools.ViewModels;

public partial class CombineViewModel : MP4ViewModelBase
{
	protected override LogOperationSource OperationLogSource => LogOperationSource.Combine;

	private const string DefaultIntroTitle = "{VISITOR} vs. {HOME}";
	private const string DefaultIntroDetails = "Final Score {SCORE} {WINNER}";

	protected override async Task<bool> ConfirmStopAsync()
	{
		var status = OperationStatus ?? string.Empty;
		var isUpload = status.Contains("Uploading", StringComparison.OrdinalIgnoreCase);
		var message = isUpload
			? "Stop uploading? The upload will be cancelled."
			: "Stop combine? The current operation will be cancelled.";
		var title = isUpload ? "Stop upload" : "Stop combine";

		return await Dispatcher.UIThread.InvokeAsync(async () =>
		{
			if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime
			    {
				    MainWindow: { } window
			    })
			{
				return true;
			}

			var dialog = new YesNoConfirmWindow(message, title);
			var result = await dialog.ShowDialog<bool?>(window).ConfigureAwait(true);
			return result == true;
		}).ConfigureAwait(true);
	}

	public ObservableCollection<YouTubeAccountOption> YouTubeUploadTargets { get; } = new();

	public IReadOnlyList<string> YouTubePrivacyOptions { get; } = new[] { "private", "unlisted", "public" };

	[ObservableProperty]
	private string _youTubePrivacyStatus = "private";

	[ObservableProperty]
	private bool _youTubeMadeForKids;

	[ObservableProperty]
	private YouTubeAccountOption _selectedYouTubeUploadTarget = YouTubeAccountOption.None;

	[ObservableProperty]
	private int _introDurationSeconds = 5;

	[ObservableProperty]
	private string _introTitle;
	[ObservableProperty]
	private string _introDetails;
	[ObservableProperty]
	private string _introSubtitle;

	/// <summary>
	/// When true, prepend an intro screen. Auto-checked when any intro text field has content;
	/// unchecking skips the intro without clearing those fields.
	/// </summary>
	[ObservableProperty]
	private bool _includeIntro;

	/// <summary>
	/// When true, run local inning detection after a successful Combine. Prefers DJI .LRF
	/// proxies beside the source clips when every clip has a match; otherwise runs on the
	/// combined MP4.
	/// </summary>
	[ObservableProperty]
	private bool _runInningDetectorAfterCombine;

	[ObservableProperty]
	private string _outputPath;

	/// <summary>Local path or http(s) URL to a recording JSON whose elapsed times should be aligned with Start Video Skip.</summary>
	[ObservableProperty]
	private string _recordingJsonPath;

	/// <summary>
	/// Local path to a box-score image (JPEG/PNG/WebP/GIF).
	/// With a share JSON: attached to the source recording after revision upload.
	/// Without a share JSON: sent with <c>POST /api/boxscore-sessions</c> when creating a session.
	/// </summary>
	[ObservableProperty]
	private string _boxScoreImagePath;

	/// <summary>High-level combine progress shown above the action buttons.</summary>
	private string _operationStatus = string.Empty;
	public string OperationStatus
	{
		get => _operationStatus;
		set => SetProperty(ref _operationStatus, value);
	}

	[ObservableProperty]
	private double _progress;

	[ObservableProperty]
	private bool _showProgress;

	/// <summary>
	/// Duration-weighted combine progress (0–1). Media work (trim/intro/remux/concat/write)
	/// fills up to <see cref="_progressMediaCap"/>; optional post-combine inning detection
	/// uses mediaCap..youTubeStart; optional YouTube upload uses youTubeStart..1.
	/// </summary>
	private double _progressMediaCap = 1;
	private double _progressYouTubeStart = 1;
	private double _progressWorkTotal = 1;
	private double _progressWorkDone;
	private double _progressStageUnits = 1;
	private double _lastProgressReported = -1;
	private long _lastYouTubeStatusBytes = -1;

	private string _homeName;

	public string HomeName
	{
		get => _homeName;
		set
		{
			if (SetProperty(ref _homeName, value))
			{
				OptInIntroFromGameInfo(!string.IsNullOrWhiteSpace(value));
				UpdateIntroTitleFromGameInfo();
				UpdateIntroDetailsFromGameInfo();
				UpdateOutputPathFromGameInfo();
			}
		}
	}


	private string _visitorName;



	public string VisitorName
	{
		get => _visitorName;
		set
		{
			if (SetProperty(ref _visitorName, value))
			{
				OptInIntroFromGameInfo(!string.IsNullOrWhiteSpace(value));
				UpdateIntroTitleFromGameInfo();
				UpdateIntroDetailsFromGameInfo();
				UpdateOutputPathFromGameInfo();
			}
		}
	}

	[ObservableProperty]
	private bool _trimFirstVideo;

	[ObservableProperty]
	private bool _trimLastVideo;

	[ObservableProperty]
	private TimeRange _startRange = new TimeRange();

	[ObservableProperty]
	private TimeRange _endRange = new TimeRange();

	/// <summary>Max representable skip/keep in the minute+second combo boxes (UI uses 0–59 per field).</summary>
	private const int MaxUiSeconds = 59 * 60 + 59;

	private CancellationTokenSource _edgeDurationRefreshCts;
	private double? _firstClipDurationSeconds;
	private double? _lastClipDurationSeconds;
	private string _trackedFirstPath;
	private string _trackedLastPath;
	private int _edgeRefreshSuspendCount;
	private readonly ConcurrentDictionary<string, double> _clipDurationCache =
		new(StringComparer.OrdinalIgnoreCase);

	private List<int> _startVideoMinuteRange = new List<int>(TimeRange.Range);
	private List<int> _startVideoSecondRange = new List<int>(TimeRange.Range);
	private List<int> _endVideoMinuteRange = new List<int>(TimeRange.Range);
	private List<int> _endVideoSecondRange = new List<int>(TimeRange.Range);

	private CombineFile _selectedInputFile;
	public CombineFile SelectedInputFile
	{
		get => _selectedInputFile;
		set
		{
			SetProperty(ref _selectedInputFile, value);
			OnPropertyChanged(nameof(HasSelectedInputFile));
		}
	}

	private readonly List<CombineFile> _selectedInputFiles = new();
	public IReadOnlyList<CombineFile> SelectedInputFiles => _selectedInputFiles;

	public bool HasSelectedInputFile => _selectedInputFiles.Count > 0 || SelectedInputFile != null;

	public void SyncSelectedInputFiles(IEnumerable<CombineFile> selected)
	{
		_selectedInputFiles.Clear();
		if (selected != null)
		{
			foreach (var file in selected)
			{
				if (file != null)
					_selectedInputFiles.Add(file);
			}
		}

		OnPropertyChanged(nameof(SelectedInputFiles));
		OnPropertyChanged(nameof(HasSelectedInputFile));
		NotifyCommandsCanExecuteChanged();
	}

	public void MoveInputFilesToIndex(IReadOnlyList<CombineFile> sources, int insertIndex)
	{
		if (sources == null || sources.Count == 0 || InputFiles == null)
			return;

		var ordered = sources
			.Where(s => s != null && InputFiles.Contains(s))
			.Distinct()
			.OrderBy(s => InputFiles.IndexOf(s))
			.ToList();
		if (ordered.Count == 0)
			return;

		BeginEdgeRefreshSuspend();
		try
		{
			insertIndex = Math.Clamp(insertIndex, 0, InputFiles.Count);
			foreach (var source in ordered)
			{
				var sourceIndex = InputFiles.IndexOf(source);
				if (sourceIndex < 0)
					continue;
				if (sourceIndex < insertIndex)
					insertIndex--;
				InputFiles.Remove(source);
			}

			insertIndex = Math.Clamp(insertIndex, 0, InputFiles.Count);
			for (var i = 0; i < ordered.Count; i++)
				InputFiles.Insert(insertIndex + i, ordered[i]);
		}
		finally
		{
			EndEdgeRefreshSuspend();
		}

		SelectedInputFile = ordered[^1];
		SyncSelectedInputFiles(ordered);
	}

	public static IReadOnlyList<int> IntroDurationRange { get; } = Enumerable.Range(1, 59).ToList();

	public static IReadOnlyList<string> InputFileSortOptions { get; } = ["Creation", "File name"];

	private string _selectedInputFileSort = "Creation";
	public string SelectedInputFileSort
	{
		get => _selectedInputFileSort;
		set
		{
			if (!SetProperty(ref _selectedInputFileSort, value ?? "Creation"))
				return;
			ResortInputFiles();
		}
	}

	private CombineFileSortMode CurrentInputFileSortMode =>
		string.Equals(SelectedInputFileSort, "File name", StringComparison.OrdinalIgnoreCase)
			? CombineFileSortMode.FileName
			: CombineFileSortMode.Creation;

	private ObservableCollection<CombineFile> _inputFiles = new ObservableCollection<CombineFile>();
	public ObservableCollection<CombineFile> InputFiles
	{
		get => _inputFiles;
		set
		{
			if (ReferenceEquals(_inputFiles, value))
				return;

			if (_inputFiles != null)
				_inputFiles.CollectionChanged -= OnInputFilesCollectionChanged;

			SetProperty(ref _inputFiles, value ?? new ObservableCollection<CombineFile>());
			_inputFiles.CollectionChanged += OnInputFilesCollectionChanged;

			RefreshCanCombineFromInputs();
			OnPropertyChanged(nameof(HasSelectedInputFile));
		}
	}

	public AsyncRelayCommand CombineCommand { get; private set; }
	public RelayCommand RemoveSelectedFileCommand { get; private set; }

	private void NotifyCommandsCanExecuteChanged()
	{
		if (Dispatcher.UIThread.CheckAccess())
		{
			CombineCommand?.NotifyCanExecuteChanged();
			RemoveSelectedFileCommand?.NotifyCanExecuteChanged();
			return;
		}

		Dispatcher.UIThread.Post(() =>
		{
			CombineCommand?.NotifyCanExecuteChanged();
			RemoveSelectedFileCommand?.NotifyCanExecuteChanged();
		});
	}

	private void ReportCombineStep(string message)
	{
		var m = message ?? string.Empty;
		if (Dispatcher.UIThread.CheckAccess())
			OperationStatus = m;
		else
			Dispatcher.UIThread.Post(() => OperationStatus = m);
	}

	private void SetCombineProgress(double value01)
	{
		var value = Math.Clamp(value01, 0, 1);
		if (value < _lastProgressReported + 0.002 && value < 0.995)
			return;
		_lastProgressReported = value;
		if (Dispatcher.UIThread.CheckAccess())
			Progress = value;
		else
			Dispatcher.UIThread.Post(() => Progress = value);
	}

	private void BeginCombineProgress(bool reserveInningDetector, bool reserveYouTubeUpload)
	{
		var postSlots = (reserveInningDetector ? 1 : 0) + (reserveYouTubeUpload ? 1 : 0);
		_progressMediaCap = postSlots switch
		{
			0 => 1.0,
			1 => 0.85,
			_ => 0.75,
		};
		_progressYouTubeStart = reserveYouTubeUpload
			? (reserveInningDetector
				? _progressMediaCap + (1.0 - _progressMediaCap) * 0.5
				: _progressMediaCap)
			: 1.0;
		_progressWorkTotal = 1;
		_progressWorkDone = 0;
		_progressStageUnits = 1;
		_lastProgressReported = -1;
		_lastYouTubeStatusBytes = -1;
		if (Dispatcher.UIThread.CheckAccess())
		{
			Progress = 0;
			ShowProgress = true;
		}
		else
		{
			Dispatcher.UIThread.Post(() =>
			{
				Progress = 0;
				ShowProgress = true;
			});
		}
	}

	private void PlanCombineProgressWork(double totalWorkSeconds)
	{
		_progressWorkTotal = Math.Max(totalWorkSeconds, 1);
		_progressWorkDone = 0;
		_progressStageUnits = 1;
	}

	private void BeginCombineProgressStage(double workSeconds)
	{
		_progressStageUnits = Math.Max(workSeconds, 0.01);
	}

	private void CompleteCombineProgressStage()
	{
		_progressWorkDone += _progressStageUnits;
		_progressStageUnits = 0.01;
		PublishCombineProgressUnits(_progressWorkDone);
	}

	private void ReportCombineProgressStageFraction(double fraction01)
	{
		var frac = Math.Clamp(fraction01, 0, 1);
		PublishCombineProgressUnits(_progressWorkDone + frac * _progressStageUnits);
	}

	private void ReportCombineProgressFromFfmpegLine(string line)
	{
		if (!FfmpegProgressParser.TryParseTimeSeconds(line, out var mediaSeconds))
			return;
		ReportCombineProgressStageFraction(mediaSeconds / _progressStageUnits);
	}

	private void PublishCombineProgressUnits(double unitsDone)
	{
		var mediaFrac = Math.Clamp(unitsDone / _progressWorkTotal, 0, 1);
		SetCombineProgress(mediaFrac * _progressMediaCap);
	}

	private void ReportCombineInningDetectorProgress(double progress01)
	{
		var p = Math.Clamp(progress01, 0, 1);
		var end = _progressYouTubeStart;
		SetCombineProgress(_progressMediaCap + (end - _progressMediaCap) * p);
	}

	private void ReportYouTubeUploadProgress(double progress01)
	{
		var p = Math.Clamp(progress01, 0, 1);
		SetCombineProgress(_progressYouTubeStart + (1.0 - _progressYouTubeStart) * p);
	}

	private void FinishCombineProgress()
	{
		_lastProgressReported = -1;
		SetCombineProgress(1);
	}

	private async Task RunCombineFfmpegWithProgressAsync(
		string args,
		CancellationToken ct,
		double stageWorkSeconds)
	{
		BeginCombineProgressStage(stageWorkSeconds);
		try
		{
			await RunAndLogFFMpegAsync(
					args,
					ct,
					onOutputLine: ReportCombineProgressFromFfmpegLine)
				.ConfigureAwait(false);
		}
		finally
		{
			CompleteCombineProgressStage();
		}
	}

	private static double GetClipDurationSeconds(
		IReadOnlyDictionary<string, double> videoDurations,
		string path,
		double fallback = 1)
	{
		if (!string.IsNullOrWhiteSpace(path)
			&& videoDurations != null
			&& videoDurations.TryGetValue(path, out var seconds)
			&& seconds > 0)
		{
			return seconds;
		}

		return fallback;
	}

	public CombineViewModel()
	{
		CombineCommand = new AsyncRelayCommand(Combine, () => CanCombine);
		RemoveSelectedFileCommand = new RelayCommand(RemoveSelectedFile, () => HasSelectedInputFile);
		EventDate = null; //DateTime.Today;
		_inputFiles.CollectionChanged += OnInputFilesCollectionChanged;
		_startRange.PropertyChanged += OnStartRangeTimePartChanged;
		_endRange.PropertyChanged += OnEndRangeTimePartChanged;
		RefreshYouTubeUploadTargets();
		AppSettingsStore.SettingsChanged += (_, _) =>
		{
			Dispatcher.UIThread.Post(RefreshYouTubeUploadTargets);
		};

		PropertyChanged += (_, e) =>
		{
			if (e.PropertyName is nameof(OutputPath))
			{
				// OutputPath participates in CanCombine, but CanCombine won't auto-raise for dependent changes.
				if (Dispatcher.UIThread.CheckAccess())
					OnPropertyChanged(nameof(CanCombine));
				else
					Dispatcher.UIThread.Post(() => OnPropertyChanged(nameof(CanCombine)));

				NotifyCommandsCanExecuteChanged();
			}
			else if (e.PropertyName is nameof(CanCombine))
			{
				NotifyCommandsCanExecuteChanged();
			}
			else if (e.PropertyName is nameof(SelectedInputFile) or nameof(HasSelectedInputFile))
			{
				NotifyCommandsCanExecuteChanged();
			}
		};
	}

	private void RefreshYouTubeUploadTargets()
	{
		var keepId = SelectedYouTubeUploadTarget?.Id ?? "";
		YouTubeUploadTargets.Clear();
		YouTubeUploadTargets.Add(YouTubeAccountOption.None);
		foreach (var account in YouTubeSettingsRuntime.Accounts)
		{
			YouTubeUploadTargets.Add(new YouTubeAccountOption
			{
				Id = account.Id,
				DisplayName = string.IsNullOrWhiteSpace(account.DisplayName)
					? (account.ChannelTitle ?? account.Id)
					: account.DisplayName,
			});
		}

		SelectedYouTubeUploadTarget = YouTubeUploadTargets.FirstOrDefault(a => a.Id == keepId)
			?? YouTubeAccountOption.None;
		if (!YouTubeUploadTargets.Contains(SelectedYouTubeUploadTarget))
			SelectedYouTubeUploadTarget = YouTubeAccountOption.None;
	}

	private void RemoveSelectedFile()
	{
		var toRemove = _selectedInputFiles.Count > 0
			? _selectedInputFiles.ToList()
			: SelectedInputFile != null ? [SelectedInputFile] : [];
		if (toRemove.Count == 0)
			return;

		BeginEdgeRefreshSuspend();
		try
		{
			foreach (var file in toRemove)
				InputFiles.Remove(file);
		}
		finally
		{
			EndEdgeRefreshSuspend();
		}

		_selectedInputFiles.Clear();
		SelectedInputFile = null;
		OnPropertyChanged(nameof(SelectedInputFiles));
		OnPropertyChanged(nameof(HasSelectedInputFile));
		RefreshCanCombineFromInputs();
	}

	private bool HasIntroContent =>
		!string.IsNullOrWhiteSpace(IntroTitle)
		|| !string.IsNullOrWhiteSpace(IntroSubtitle)
		|| !string.IsNullOrWhiteSpace(IntroDetails);

	/// <summary>
	/// Multiple clips always combine; a single clip is allowed only when an intro will be prepended.
	/// </summary>
	private bool EvaluateCanCombineFiles() =>
		InputFiles.Count > 1 || (InputFiles.Count == 1 && IncludeIntro && HasIntroContent);

	private void RefreshCanCombineFromInputs() =>
		CanCombine = EvaluateCanCombineFiles();

	private void OnIntroFieldTextChanged(string value)
	{
		// Typing into any intro field opts in; unchecking later leaves the text intact.
		if (!string.IsNullOrWhiteSpace(value))
			IncludeIntro = true;
		RefreshCanCombineFromInputs();
	}

	/// <summary>Any game-info field with a value opts into the intro screen (same as typing intro text).</summary>
	private void OptInIntroFromGameInfo(bool hasValue)
	{
		if (hasValue)
			IncludeIntro = true;
	}

	partial void OnIntroTitleChanged(string value) => OnIntroFieldTextChanged(value);
	partial void OnIntroSubtitleChanged(string value) => OnIntroFieldTextChanged(value);
	partial void OnIntroDetailsChanged(string value) => OnIntroFieldTextChanged(value);
	partial void OnIncludeIntroChanged(bool value) => RefreshCanCombineFromInputs();

	private void OnInputFilesCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (_edgeRefreshSuspendCount > 0)
			return;

		ScheduleEdgeDurationRefresh();
	}

	private void BeginEdgeRefreshSuspend() => _edgeRefreshSuspendCount++;

	private void EndEdgeRefreshSuspend()
	{
		if (_edgeRefreshSuspendCount > 0)
			_edgeRefreshSuspendCount--;
		if (_edgeRefreshSuspendCount == 0)
			ScheduleEdgeDurationRefresh();
	}

	private void OnStartRangeTimePartChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName is nameof(TimeRange.Minutes) or nameof(TimeRange.Hours))
		{
			RebuildStartSecondRangeOnly();
		}
	}

	private void OnEndRangeTimePartChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName is nameof(TimeRange.Minutes) or nameof(TimeRange.Hours))
		{
			RebuildEndSecondRangeOnly();
		}
	}

	private void CancelEdgeDurationRefresh()
	{
		try
		{
			_edgeDurationRefreshCts?.Cancel();
		}
		catch
		{
			// ignored
		}

		_edgeDurationRefreshCts?.Dispose();
		_edgeDurationRefreshCts = null;
	}

	private void ScheduleEdgeDurationRefresh()
	{
		if (_edgeRefreshSuspendCount > 0)
			return;

		try
		{
			_edgeDurationRefreshCts?.Cancel();
		}
		catch
		{
			// ignored
		}

		_edgeDurationRefreshCts?.Dispose();
		_edgeDurationRefreshCts = new CancellationTokenSource();
		var token = _edgeDurationRefreshCts.Token;
		_ = RunEdgeRefreshAsync(token);
	}

	private async Task<double?> ResolveClipDurationSecondsAsync(string path, CancellationToken ct)
	{
		if (string.IsNullOrWhiteSpace(path))
			return null;

		if (_clipDurationCache.TryGetValue(path, out var cached))
			return cached;

		try
		{
			var durStr = await FFMpegUtils.Instance.GetFileDurationAsync(path, ct, Logger.Log).ConfigureAwait(false);
			if (!TimeRange.TryParseMediaSeconds(durStr, out var seconds))
				return null;

			_clipDurationCache[path] = seconds;
			return seconds;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch
		{
			return null;
		}
	}

	private async Task RunEdgeRefreshAsync(CancellationToken ct)
	{
		try
		{
			await Task.Delay(50, ct).ConfigureAwait(false);

			string[] pathsSnapshot = await Dispatcher.UIThread.InvokeAsync(
				() => _inputFiles.Select(f => f.Path).ToArray());

			if (pathsSnapshot.Length == 0)
			{
				await Dispatcher.UIThread.InvokeAsync(() =>
				{
					if (!ct.IsCancellationRequested)
					{
						_firstClipDurationSeconds = null;
						_lastClipDurationSeconds = null;
						_trackedFirstPath = null;
						_trackedLastPath = null;
						ApplyDefaultSkipRanges();
					}
				});
				return;
			}

			string firstPath = pathsSnapshot[0];
			string lastPath = pathsSnapshot[^1];

			double? firstDur;
			double? lastDur;
			if (string.Equals(firstPath, lastPath, StringComparison.OrdinalIgnoreCase))
			{
				firstDur = lastDur = await ResolveClipDurationSecondsAsync(firstPath, ct).ConfigureAwait(false);
			}
			else
			{
				var firstTask = ResolveClipDurationSecondsAsync(firstPath, ct);
				var lastTask = ResolveClipDurationSecondsAsync(lastPath, ct);
				await Task.WhenAll(firstTask, lastTask).ConfigureAwait(false);
				firstDur = await firstTask.ConfigureAwait(false);
				lastDur = await lastTask.ConfigureAwait(false);
			}

			await Dispatcher.UIThread.InvokeAsync(() =>
			{
				if (ct.IsCancellationRequested)
					return;

				var firstChanged = !string.Equals(_trackedFirstPath, firstPath, StringComparison.OrdinalIgnoreCase);
				var lastChanged = !string.Equals(_trackedLastPath, lastPath, StringComparison.OrdinalIgnoreCase);

				if (firstChanged)
				{
					StartRange.Minutes = 0;
					StartRange.Seconds = 0;
					_trackedFirstPath = firstPath;
				}

				if (lastChanged)
				{
					EndRange.Minutes = 0;
					EndRange.Seconds = 0;
					_trackedLastPath = lastPath;
				}

				_firstClipDurationSeconds = firstDur;
				_lastClipDurationSeconds = lastDur;
				// Always rebuild combo ItemsSources from probed/cached duration — independent of TrimFirst/TrimLast toggles.
				RebuildAllEdgeSkipRanges();
			});
		}
		catch (OperationCanceledException)
		{
			// refresh superseded or Clear()
		}
	}

	private void ApplyDefaultSkipRanges()
	{
		_startVideoMinuteRange = new List<int>(TimeRange.Range);
		_startVideoSecondRange = new List<int>(TimeRange.Range);
		_endVideoMinuteRange = new List<int>(TimeRange.Range);
		_endVideoSecondRange = new List<int>(TimeRange.Range);
		OnPropertyChanged(nameof(StartVideoMinuteRange));
		OnPropertyChanged(nameof(StartVideoSecondRange));
		OnPropertyChanged(nameof(EndVideoMinuteRange));
		OnPropertyChanged(nameof(EndVideoSecondRange));
	}

	/// <summary>
	/// UI max for skip (start) or keep-from-end (end): one second less than reported duration so the trim never consumes the entire clip.
	/// </summary>
	private static int MaxSkipOrKeepSecondsFromDuration(double durationSeconds)
	{
		var durFloor = (int)Math.Floor(durationSeconds);
		return Math.Max(0, durFloor - 1);
	}

	private int GetMaxStartSkipSecondsBounded()
	{
		if (!_firstClipDurationSeconds.HasValue)
		{
			return MaxUiSeconds;
		}

		return Math.Min(MaxUiSeconds, MaxSkipOrKeepSecondsFromDuration(_firstClipDurationSeconds.Value));
	}

	private int GetMaxEndKeepSecondsBounded()
	{
		if (!_lastClipDurationSeconds.HasValue)
		{
			return MaxUiSeconds;
		}

		return Math.Min(MaxUiSeconds, MaxSkipOrKeepSecondsFromDuration(_lastClipDurationSeconds.Value));
	}

	private static void ClampTimeRangeToMax(TimeRange range, int maxTotalSeconds)
	{
		maxTotalSeconds = Math.Max(0, maxTotalSeconds);
		var cur = (int)range.TotalSeconds;
		if (cur <= maxTotalSeconds)
		{
			return;
		}

		range.Hours = 0;
		range.Minutes = Math.Min(59, maxTotalSeconds / 60);
		range.Seconds = Math.Min(59, maxTotalSeconds - range.Minutes * 60);
	}

	private void RebuildStartSkipRangesAndClamp()
	{
		int maxSec = GetMaxStartSkipSecondsBounded();
		ClampTimeRangeToMax(StartRange, maxSec);
		int maxMin = Math.Min(59, maxSec / 60);
		_startVideoMinuteRange = Enumerable.Range(0, maxMin + 1).ToList();
		if (StartRange.Minutes > maxMin)
		{
			StartRange.Minutes = maxMin;
		}

		RebuildStartSecondRangeOnly();
		OnPropertyChanged(nameof(StartVideoMinuteRange));
	}

	private void RebuildStartSecondRangeOnly()
	{
		int maxSec = GetMaxStartSkipSecondsBounded();
		int maxMin = Math.Min(59, maxSec / 60);
		int selMin = Math.Clamp(StartRange.Minutes, 0, maxMin);
		if (StartRange.Minutes != selMin)
		{
			StartRange.Minutes = selMin;
		}

		int secMax = Math.Min(59, Math.Max(0, maxSec - selMin * 60));
		_startVideoSecondRange = Enumerable.Range(0, secMax + 1).ToList();
		if (StartRange.Seconds > secMax)
		{
			StartRange.Seconds = secMax;
		}

		OnPropertyChanged(nameof(StartVideoSecondRange));
	}

	private void RebuildEndSkipRangesAndClamp()
	{
		int maxSec = GetMaxEndKeepSecondsBounded();
		ClampTimeRangeToMax(EndRange, maxSec);
		int maxMin = Math.Min(59, maxSec / 60);
		_endVideoMinuteRange = Enumerable.Range(0, maxMin + 1).ToList();
		if (EndRange.Minutes > maxMin)
		{
			EndRange.Minutes = maxMin;
		}

		RebuildEndSecondRangeOnly();
		OnPropertyChanged(nameof(EndVideoMinuteRange));
	}

	private void RebuildEndSecondRangeOnly()
	{
		int maxSec = GetMaxEndKeepSecondsBounded();
		int maxMin = Math.Min(59, maxSec / 60);
		int selMin = Math.Clamp(EndRange.Minutes, 0, maxMin);
		if (EndRange.Minutes != selMin)
		{
			EndRange.Minutes = selMin;
		}

		int secMax = Math.Min(59, Math.Max(0, maxSec - selMin * 60));
		_endVideoSecondRange = Enumerable.Range(0, secMax + 1).ToList();
		if (EndRange.Seconds > secMax)
		{
			EndRange.Seconds = secMax;
		}

		OnPropertyChanged(nameof(EndVideoSecondRange));
	}

	private void RebuildAllEdgeSkipRanges()
	{
		RebuildStartSkipRangesAndClamp();
		RebuildEndSkipRangesAndClamp();
	}

	private bool _canCombine = false;
	public bool CanCombine
	{
		get => !string.IsNullOrWhiteSpace(OutputPath) && _canCombine;
		set
		{
			if (!SetProperty(ref _canCombine, value))
				return;

			// CanCombine affects enablement; this must be observed/triggered on the UI thread in Avalonia.
			if (Dispatcher.UIThread.CheckAccess())
				OnPropertyChanged(nameof(CanCombine));
			else
				Dispatcher.UIThread.Post(() => OnPropertyChanged(nameof(CanCombine)));

			NotifyCommandsCanExecuteChanged();
			if (!_canCombine && CanClear)
			{
				CanClear = false;
			}
			if (!CanClear && _canCombine
				&& (Directory.Exists(InputPath) || File.Exists(InputPath)))
			{
				CanClear = true;
			}
		}
	}



	private int? _visitorScore;
	public int? VisitorScore
	{
		get => _visitorScore;
		set
		{
			if (!value.HasValue)
			{
				if (SetProperty(ref _visitorScore, null))
				{
					UpdateOutputPathFromGameInfo();
					UpdateIntroDetailsFromGameInfo();
				}
				return;
			}
			var newVal = Math.Max(0, value.Value);
			if (SetProperty(ref _visitorScore, newVal))
			{
				OptInIntroFromGameInfo(true);
				UpdateOutputPathFromGameInfo();
				UpdateIntroDetailsFromGameInfo();
			}
		}
	}

	private int? _homeScore;
	public int? HomeScore
	{
		get => _homeScore;
		set
		{
			if (!value.HasValue)
			{
				if (SetProperty(ref _homeScore, null))
				{
					UpdateOutputPathFromGameInfo();
					UpdateIntroDetailsFromGameInfo();
				}
				return;
			}
			var newVal = Math.Max(0, value.Value);
			if (SetProperty(ref _homeScore, newVal))
			{
				OptInIntroFromGameInfo(true);
				UpdateOutputPathFromGameInfo();
				UpdateIntroDetailsFromGameInfo();
			}
		}
	}


	public IReadOnlyList<int> StartVideoMinuteRange => _startVideoMinuteRange;

	public IReadOnlyList<int> StartVideoSecondRange => _startVideoSecondRange;

	public IReadOnlyList<int> EndVideoMinuteRange => _endVideoMinuteRange;

	public IReadOnlyList<int> EndVideoSecondRange => _endVideoSecondRange;

	public static IReadOnlyList<string> EventInfoDefaults { get; } =
	[
		"SB Senior League",
	];

	private string _eventInfo = string.Empty;
	public string EventInfo
	{
		get => _eventInfo;
		set
		{
			if (SetProperty(ref _eventInfo, value ?? string.Empty))
			{
				OptInIntroFromGameInfo(!string.IsNullOrWhiteSpace(value));
				UpdateSubtitleFromEventInfoAndDate();
			}
		}
	}
	private DateTime? _eventDate;

	public DateTime? EventDate
	{
		get => _eventDate;
		set
		{
			if (SetProperty(ref _eventDate, value))
			{
				OptInIntroFromGameInfo(value.HasValue);
				UpdateOutputPathFromGameInfo();
				UpdateSubtitleFromEventInfoAndDate();
			}
		}
	}

	protected override void OnSettingsApplied()
	{
		UpdateOutputPathFromGameInfo();
	}

	private void UpdateOutputPathFromGameInfo()
	{
		if (string.IsNullOrWhiteSpace(InputPath))
		{
			return;
		}

		var baseDir = DefaultOutputPathRuntime.Directory;
		var gameName = BuildGameInfoOutputFileName();
		if (!string.IsNullOrWhiteSpace(gameName))
		{
			OutputPath = FFMpegUtils.Instance.CleanupPath(Path.Combine(baseDir, $"{gameName}.mp4"));
			return;
		}

		if (Directory.Exists(InputPath))
		{
			var leaf = new DirectoryInfo(InputPath).Name;
			OutputPath = FFMpegUtils.Instance.CleanupPath(Path.Combine(baseDir, leaf, "combined.mp4"));
		}
		else if (File.Exists(InputPath))
		{
			var leaf = Path.GetFileNameWithoutExtension(InputPath);
			OutputPath = FFMpegUtils.Instance.CleanupPath(Path.Combine(baseDir, $"{leaf}_combined.mp4"));
		}
		else
		{
			OutputPath = FFMpegUtils.Instance.CleanupPath(Path.Combine(baseDir, "combined.mp4"));
		}
	}

	private void UpdateSubtitleFromEventInfoAndDate()
	{
		if (!EventDate.HasValue && string.IsNullOrWhiteSpace(EventInfo))
		{
			IntroSubtitle = string.Empty;
			return;
		}
		var datePart = EventDate.HasValue ? EventDate.Value.ToString("MM/dd/yyyy") : string.Empty;
		if (!string.IsNullOrWhiteSpace(datePart) && !string.IsNullOrWhiteSpace(EventInfo))
		{
			IntroSubtitle = $"{datePart} {EventInfo}";
		}
		else if (!string.IsNullOrWhiteSpace(datePart))
		{
			IntroSubtitle = datePart;
		}
		else
		{
			IntroSubtitle = EventInfo;
		}
	}

	private string BuildGameInfoOutputFileName()
	{
		return FileUtils.BuildGameInfoOutputFileName(EventDate, VisitorName, HomeName);
	}

	private void UpdateIntroDetailsFromGameInfo()
	{
		if (!string.IsNullOrWhiteSpace(VisitorName) && !string.IsNullOrWhiteSpace(HomeName))
		{
			if (VisitorScore.HasValue && HomeScore.HasValue)
			{
				var visScore = VisitorScore.Value;
				var homeScore = HomeScore.Value;
				// Only update if at least one score is set
				if (visScore > 0 || homeScore > 0)
				{
					string winner;
					int high, low;
					if (visScore > homeScore)
					{
						winner = VisitorName;
						high = visScore;
						low = homeScore;
					}
					else if (homeScore > visScore)
					{
						winner = HomeName;
						high = homeScore;
						low = visScore;
					}
					else
					{
						// Tie case
						winner = "TIE";
						high = low = visScore;
					}
					var scoreStr = $"{high}-{low}";
					IntroDetails = DefaultIntroDetails.Replace("{WINNER}", winner).Replace("{SCORE}", scoreStr);
				}
			}
		}
	}
	protected override void OnInputPathSet()
	{
		IReadOnlyList<CombineFile> fileListResult;
		if (Directory.Exists(InputPath))
		{
			try
			{
				fileListResult = CombineFile.FromFolder(InputPath, CurrentInputFileSortMode);
			}
			catch (Exception ex)
			{
				Logger.Log(ex.Message);
				fileListResult = Array.Empty<CombineFile>();
			}
		}
		else if (CombineFile.IsSupportedVideoFile(InputPath))
			fileListResult = CombineFile.FromVideoFile(InputPath);
		else
			fileListResult = Array.Empty<CombineFile>();

		UpdateOutputPathFromGameInfo();
		_clipDurationCache.Clear();
		_trackedFirstPath = null;
		_trackedLastPath = null;
		BeginEdgeRefreshSuspend();
		try
		{
			InputFiles.Clear();
			foreach (var file in fileListResult)
				InputFiles.Add(file);
		}
		finally
		{
			EndEdgeRefreshSuspend();
		}
		RefreshCanCombineFromInputs();
	}

	private void ResortInputFiles()
	{
		if (InputFiles == null || InputFiles.Count <= 1)
			return;

		var sorted = CombineFile.Sort(InputFiles, CurrentInputFileSortMode);
		var selected = SelectedInputFile;
		BeginEdgeRefreshSuspend();
		try
		{
			InputFiles.Clear();
			foreach (var file in sorted)
				InputFiles.Add(file);
		}
		finally
		{
			EndEdgeRefreshSuspend();
		}
		if (selected != null && InputFiles.Contains(selected))
			SelectedInputFile = selected;
	}

	/// <summary>Uses a dragged folder as the Combine input folder (loads clips from it).</summary>
	public bool AcceptDroppedFolder(string folderPath)
	{
		if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
			return false;

		SetFile(folderPath);
		return true;
	}

	/// <summary>Uses a dragged video file as the sole Combine input (intro + single clip).</summary>
	public bool AcceptDroppedVideoFile(string filePath)
	{
		if (!CombineFile.IsSupportedVideoFile(filePath))
			return false;

		SetFile(filePath);
		return true;
	}

	/// <summary>
	/// Inserts a generated intro (or any supported video) at the front of the combine list
	/// without clearing existing clips.
	/// </summary>
	public bool InsertVideoAtFront(string filePath)
	{
		if (!CombineFile.IsSupportedVideoFile(filePath))
			return false;

		var fileInfo = new FileInfo(filePath);
		var item = new CombineFile { Name = fileInfo.Name, Path = fileInfo.FullName };
		BeginEdgeRefreshSuspend();
		try
		{
			InputFiles.Insert(0, item);
		}
		finally
		{
			EndEdgeRefreshSuspend();
		}

		SelectedInputFile = item;
		SyncSelectedInputFiles([item]);
		RefreshCanCombineFromInputs();
		Logger.Log($"Added to Combine (first): {item.Path}");
		return true;
	}

	protected override Task Clear()
	{
		CancelEdgeDurationRefresh();
		_clipDurationCache.Clear();
		_firstClipDurationSeconds = null;
		_lastClipDurationSeconds = null;
		_trackedFirstPath = null;
		_trackedLastPath = null;
		OperationStatus = string.Empty;
		Progress = 0;
		ShowProgress = false;
		OutputPath = string.Empty;
		RecordingJsonPath = string.Empty;
		BoxScoreImagePath = string.Empty;
		EventInfo = string.Empty;
		TrimFirstVideo = TrimLastVideo = false;
		StartRange.Minutes = 0;
		StartRange.Seconds = 0;
		IntroTitle = string.Empty;
		IntroSubtitle = string.Empty;
		IntroDetails = string.Empty;
		IncludeIntro = false;
		IntroDurationSeconds = 5;
		EventDate = null;//DateTime.Today;
		VisitorName = string.Empty;
		VisitorScore = null;
		HomeName = string.Empty;
		HomeScore = null;

		EndRange.Minutes = 0;
		EndRange.Seconds = 0;
		ApplyDefaultSkipRanges();
		return base.Clear();
	}

	private async Task Combine()
	{
		if (!CanCombine || string.IsNullOrWhiteSpace(OutputPath))
			return;

		if (UiBehaviorSettingsRuntime.WarnOnInsufficientDiskSpace)
		{
			var shouldAddIntro = IncludeIntro && HasIntroContent;
			var estimate = DiskSpaceEstimator.EstimateCombine(
				InputFiles.Select(f => f.Path),
				OutputPath,
				shouldAddIntro,
				IntroDurationSeconds);
			var check = DiskSpaceEstimator.Evaluate(estimate);
			if (!check.IsSufficient)
			{
				Logger.Log(
					$"Disk space check: need ~{DiskSpaceEstimator.FormatBytes(check.RequiredTempBytes)} peak " +
					$"(final {DiskSpaceEstimator.FormatBytes(estimate.FinalBytes)}, temp {DiskSpaceEstimator.FormatBytes(estimate.TempBytes)}); " +
					$"free temp {DiskSpaceEstimator.FormatBytes(check.FreeTempBytes)}, free output {DiskSpaceEstimator.FormatBytes(check.FreeOutputBytes)}.");
				var proceed = await DiskSpaceWarning.ConfirmContinueIfNeededAsync(check).ConfigureAwait(true);
				if (!proceed)
				{
					ReportCombineStep("Cancelled: insufficient disk space.");
					Logger.Log("Combine cancelled: user declined to continue with insufficient disk space.");
					return;
				}
			}
		}

		var logOutputPath = !string.IsNullOrWhiteSpace(OutputPath) ? Path.ChangeExtension(OutputPath, ".log") : null;
		var loggedFfmpegOutput = new ConcurrentQueue<string>();
		EventHandler<string> handler = (s, msg) =>
		{
			if (!string.IsNullOrWhiteSpace(msg))
				loggedFfmpegOutput.Enqueue(msg);
		};
		Logger.LogMessageReceived += handler;
		var ct = BeginFfmpegOperation();
		CanCombine = false;
		var uploadYouTube = !string.IsNullOrWhiteSpace(SelectedYouTubeUploadTarget?.Id);
		BeginCombineProgress(RunInningDetectorAfterCombine, uploadYouTube);
		ReportCombineStep("Starting combine…");
		try
		{
			await CombineInternal(ct).ConfigureAwait(false);
		}
		catch (OperationCanceledException)
		{
			Logger.Log("Combine cancelled.");
			ReportCombineStep("Cancelled.");
		}
		catch (Exception ex)
		{
			Logger.Log($"Error occurred while combining files: {ex.Message}");
			ReportCombineStep($"Failed: {ex.Message}");
		}
		finally
		{
			Logger.LogMessageReceived -= handler;

			try
			{
				if (!loggedFfmpegOutput.IsEmpty && !string.IsNullOrWhiteSpace(logOutputPath) && Path.GetDirectoryName(logOutputPath) != null && Directory.Exists(Path.GetDirectoryName(logOutputPath)))
				{
					try
					{
						File.WriteAllLines(logOutputPath, loggedFfmpegOutput.ToArray());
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

			RefreshCanCombineFromInputs();
			EndFfmpegOperation();
		}
	}

	private async Task CombineInternal(CancellationToken ct)
	{

		if (string.IsNullOrWhiteSpace(OutputPath))
		{
			return;
		}
		var encPrefs = EncodingSettingsRuntime.Current;
		try
		{
			ReportCombineStep("Initializing…");
			Logger.Log("Starting combine...");
			if (InputPath == null)
			{
				Logger.Log("Input path is null.");
				ReportCombineStep("Stopped: missing input path.");
				return;
			}
			var cleanedOutputPath = FFMpegUtils.Instance.CleanupPath(OutputPath);
			await Dispatcher.UIThread.InvokeAsync(() => { OutputPath = cleanedOutputPath; });
			if (File.Exists(cleanedOutputPath) || InputFiles.Count == 0)
			{
				if (File.Exists(cleanedOutputPath))
				{
					Logger.Log($"Output Already Exists: {cleanedOutputPath}");
					ReportCombineStep("Stopped: output file already exists.");
				}
				else
				{
					Logger.Log("No input files to combine.");
					ReportCombineStep("Stopped: no input files.");
				}
				return;
			}
			var outputFolder = Path.GetDirectoryName(cleanedOutputPath) ?? string.Empty;
			if (!Directory.Exists(outputFolder))
			{
				try
				{
					Directory.CreateDirectory(outputFolder);

				}
				catch
				{
					Logger.Log($"Failed to create output folder: {outputFolder}");
					ReportCombineStep("Failed: could not create output folder.");
					return;
				}
			}
			ReportCombineStep("Preparing clips…");
			Logger.Log("Preparing input files...");
			var writeFiles = new List<CombineFile>();
			writeFiles.AddRange(InputFiles);
			// Preserve original source paths before intro rewrite mutates writeFiles[0].
			var originalSourcePaths = InputFiles.Select(f => f.Path).ToList();
			Logger.Log($"Prepared {writeFiles.Count} files.");
			var combineSucceeded = true;

			double dblTotalDuration = 0;
			var videoDurations = new Dictionary<string, double>();
			ReportCombineStep("Reading clip durations…");
			Logger.Log("Reading input durations...");
			var durationResults = await Task.WhenAll(writeFiles.Select(async file =>
			{
				try
				{
					ct.ThrowIfCancellationRequested();
					var vidDurationString = await FFMpegUtils.Instance
						.GetFileDurationAsync(file.Path, ct, Logger.Log)
						.ConfigureAwait(false);
					var parsed = TimeRange.TryParseMediaSeconds(vidDurationString, out var seconds) ? seconds : 0;
					return (Path: file.Path, Seconds: parsed, Error: parsed > 0 ? (string)null : "Could not parse duration.");
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception ex)
				{
					return (Path: file.Path, Seconds: 0d, Error: ex.Message);
				}
			})).ConfigureAwait(false);

			foreach (var result in durationResults)
			{
				if (!string.IsNullOrWhiteSpace(result.Error) || result.Seconds <= 0)
				{
					Logger.Log($"Failed to read duration for '{result.Path}': {result.Error ?? "duration was empty"}");
					combineSucceeded = false;
					continue;
				}

				videoDurations[result.Path] = result.Seconds;
				dblTotalDuration += result.Seconds;
			}

			if (!combineSucceeded)
			{
				ReportCombineStep("Failed: could not read every clip duration.");
				Logger.Log("Combine stopped because a clip duration could not be read.");
			}

			var combineOutputFile = cleanedOutputPath;
			var shouldAddIntro = IncludeIntro && HasIntroContent;
			var scanOpt = TrimFirstVideo
				? FfmpegOption.Pair(FfmpegArguments.SeekInputTimestamp, StartRange.AsInputParameterString())
				: default;
			var tempFilesToDelete = new List<string>();
			var lastSourcePath = writeFiles.Count > 0 ? writeFiles[^1].Path : null;
			var startSkipSeconds = TrimFirstVideo ? StartRange.TotalSeconds : 0;
			var firstSourcePath = writeFiles.Count > 0 ? writeFiles[0].Path : null;
			var firstClipSeconds = Math.Max(
				0.1,
				GetClipDurationSeconds(videoDurations, firstSourcePath) - startSkipSeconds);
			var introWorkSeconds = shouldAddIntro
				? Math.Max(0.1, IntroDurationSeconds + firstClipSeconds)
				: 0;
			var estimatedOutputSeconds = Math.Max(
				0.1,
				dblTotalDuration - startSkipSeconds + (shouldAddIntro ? IntroDurationSeconds : 0));

			// Duration-weighted plan: intro build + remux/concat + final write.
			var plannedWork = new List<double>();
			if (shouldAddIntro)
				plannedWork.Add(introWorkSeconds);
			if (!shouldAddIntro)
			{
				plannedWork.Add(estimatedOutputSeconds);
			}
			else if (writeFiles.Count == 1)
			{
				plannedWork.Add(estimatedOutputSeconds);
			}
			else
			{
				plannedWork.Add(introWorkSeconds); // remux intro-merged first clip
				for (var i = 1; i < writeFiles.Count; i++)
					plannedWork.Add(Math.Max(0.1, GetClipDurationSeconds(videoDurations, writeFiles[i].Path)));
				plannedWork.Add(estimatedOutputSeconds); // final MPEG-TS → MP4 write
			}

			PlanCombineProgressWork(plannedWork.Sum());

			var introFirstFile = "";
			var introApplied = false;
			if (combineSucceeded && shouldAddIntro && writeFiles.Count > 0)
			{
				ReportCombineStep("Building intro…");
				Logger.Log("Building intro clip...");
				var effectiveTitle = IntroTitle?.Trim() ?? string.Empty;
				var effectiveSubtitle = IntroSubtitle?.Trim() ?? string.Empty;
				var effectiveDetails = IntroDetails?.Trim() ?? string.Empty;
				if (string.IsNullOrWhiteSpace(effectiveTitle) && !string.IsNullOrWhiteSpace(effectiveSubtitle))
				{
					effectiveTitle = effectiveSubtitle;
					effectiveSubtitle = string.Empty;
				}
				if (string.IsNullOrWhiteSpace(effectiveTitle) && !string.IsNullOrWhiteSpace(effectiveDetails) && string.IsNullOrWhiteSpace(effectiveSubtitle))
				{
					effectiveTitle = effectiveDetails;
					effectiveDetails = string.Empty;
				}

				var firstFile = writeFiles.First();
				var seekBeforeMain = scanOpt;
				if (!scanOpt.IsSkipped)
				{
					ReportCombineStep("Trimming start of first clip…");
					Logger.Log("Applying first-file start trim during intro merge (input seek, stream copy)…");
				}

				introFirstFile = Path.Combine(TempPathHelper.GetTempPath(), $"first_intro_{Guid.NewGuid():N}.mp4");
				BeginCombineProgressStage(introWorkSeconds);
				try
				{
					await IntroVideoComposerAsync.PrependIntroAsync(
						firstFile.Path,
						effectiveTitle,
						effectiveSubtitle,
						introFirstFile,
						IntroDurationSeconds,
						detailsText: effectiveDetails,
						log: Logger.Log,
						progress: new Progress<double>(ReportCombineProgressStageFraction),
						ct: ct,
						operationStep: ReportCombineStep,
						seekBeforeMainInput: seekBeforeMain,
						hwAccelForIntro: encPrefs.HardwareAcceleration,
						resolveSafeEncoding: encPrefs.UseResolveSafeEncoding).ConfigureAwait(false);
				}
				finally
				{
					CompleteCombineProgressStage();
				}
				if (File.Exists(introFirstFile))
				{
					writeFiles[0] = new CombineFile { Name = Path.GetFileName(introFirstFile), Path = introFirstFile };
					tempFilesToDelete.Add(introFirstFile);
					scanOpt = default;
					introApplied = true;
				}
				else
				{
					combineSucceeded = false;
					Logger.Log("Intro clip was not created.");
					ReportCombineStep("Failed: intro clip was not created.");
				}
			}

			var trimEndOpt = default(FfmpegOption);
			if (combineSucceeded && TrimLastVideo
				&& !string.IsNullOrWhiteSpace(lastSourcePath)
				&& videoDurations.TryGetValue(lastSourcePath, out var lastVideoSeconds))
			{
				ReportCombineStep("Calculating end trim…");
				Logger.Log("Applying end-duration trim...");
				var finalVideoDuration = TimeSpan.FromSeconds(lastVideoSeconds);
				var keepFromEnd = TimeSpan.FromSeconds(EndRange.TotalSeconds);

				// EndRange represents "keep last X" (bounded by UI). If X exceeds the clip, don't trim.
				var trimOffFinal = finalVideoDuration - keepFromEnd;
				if (trimOffFinal < TimeSpan.Zero)
					trimOffFinal = TimeSpan.Zero;

				var introAddSeconds = introApplied ? IntroDurationSeconds : 0;
				var timelineSeconds = dblTotalDuration - startSkipSeconds + introAddSeconds;
				var fullVideoSpan = TimeSpan.FromSeconds(Math.Max(0, timelineSeconds));
				var limit = fullVideoSpan - trimOffFinal;
				if (limit < TimeSpan.Zero)
					limit = TimeSpan.Zero;

				var endString = limit.TotalSeconds.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
				trimEndOpt = FfmpegOption.Pair(FfmpegArguments.LimitOutputDuration, endString);
			}

			if (combineSucceeded && !shouldAddIntro)
			{
				ReportCombineStep("Combining clips (concat)…");
				Logger.Log("Combining with concat demuxer (stream copy)...");
				var fileList = TempPathHelper.GetTempFileName();
				try
				{
					File.WriteAllLines(fileList, writeFiles.Select(x => $"file '{ConcatPath.EscapeDemuxerPath(x.Path)}'"));
					var concatOpts = new List<FfmpegOption?>
					{
						scanOpt,
						FfmpegOption.Pair(FfmpegArguments.InputFormat, FfmpegArguments.InputFormatConcatDemuxer),
						FfmpegOption.Pair(FfmpegArguments.ConcatDemuxerSafeFlag, FfmpegArguments.ConcatDemuxerAllowAnyPath),
						FfmpegCommandLine.DefaultInputThreadQueue(),
						FfmpegOption.Pair(FfmpegArguments.Input, FfmpegCommandLine.Quoted(fileList)),
						trimEndOpt,
					};
					LegacyFastEncoding.AppendStreamCopyTail(concatOpts);
					concatOpts.Add(FfmpegOption.Positional(FfmpegCommandLine.Quoted(combineOutputFile)));

					await RunCombineFfmpegWithProgressAsync(
						FfmpegCommandLine.Build(concatOpts),
						ct,
						estimatedOutputSeconds).ConfigureAwait(false);
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception e)
				{
					combineSucceeded = false;
					Logger.Log($"Error during combine: {e.Message}");
					ReportCombineStep($"Failed: {e.Message}");
				}
				finally
				{
					TempPathHelper.DeleteTemporaryFileUnlessRetained(fileList);
					foreach (var tempFile in tempFilesToDelete)
					{
						TempPathHelper.DeleteTemporaryFileUnlessRetained(tempFile);
					}
				}
			}
			else if (combineSucceeded && introApplied && writeFiles.Count == 1)
			{
				// PrependIntroAsync already produced intro+clip as an MP4; do not remux via MPEG-TS again.
				ReportCombineStep("Writing final MP4…");
				var introMergedPath = writeFiles[0].Path;
				try
				{
					if (trimEndOpt.IsSkipped)
					{
						Logger.Log("Intro + single clip already complete; promoting to output...");
						if (File.Exists(combineOutputFile))
							File.Delete(combineOutputFile);
						FileUtils.MoveFileAcrossVolumes(introMergedPath, combineOutputFile);
						tempFilesToDelete.Remove(introMergedPath);
						BeginCombineProgressStage(estimatedOutputSeconds);
						CompleteCombineProgressStage();
					}
					else
					{
						Logger.Log("Intro + single clip complete; applying end trim to output (stream copy)...");
						var promoteOpts = new List<FfmpegOption?>
						{
							FfmpegOption.Unary(FfmpegArguments.OverwriteOutputFile),
							FfmpegCommandLine.DefaultInputThreadQueue(),
							FfmpegOption.Pair(FfmpegArguments.Input, FfmpegCommandLine.Quoted(introMergedPath)),
							trimEndOpt,
						};
						LegacyFastEncoding.AppendStreamCopyTail(promoteOpts);
						promoteOpts.Add(FfmpegOption.Positional(FfmpegCommandLine.Quoted(combineOutputFile)));
						await RunCombineFfmpegWithProgressAsync(
							FfmpegCommandLine.Build(promoteOpts),
							ct,
							estimatedOutputSeconds).ConfigureAwait(false);
					}
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception e)
				{
					combineSucceeded = false;
					Logger.Log($"Error during combine: {e.Message}");
					ReportCombineStep($"Failed: {e.Message}");
				}
				finally
				{
					foreach (var tempFile in tempFilesToDelete)
						TempPathHelper.DeleteTemporaryFileUnlessRetained(tempFile);
				}
			}
			else if (combineSucceeded)
			{
				ReportCombineStep("Merging clips (MPEG-TS pass)…");
				Logger.Log("Combining with single-pass MPEG-TS concat (intro enabled)...");
				var partTsFiles = new List<string>();
				try
				{
					var videoCodecByPath = new Dictionary<string, string>();
					var audioCodecByPath = new Dictionary<string, string>();
					var codecResults = await Task.WhenAll(writeFiles.Select(async f =>
					{
						ct.ThrowIfCancellationRequested();
						var (vc, ac) = await FFMpegUtils.Instance
							.GetFirstAvCodecNamesAsync(f.Path, ct, Logger.Log)
							.ConfigureAwait(false);
						return (f.Path, vc, ac);
					})).ConfigureAwait(false);
					foreach (var (path, vc, ac) in codecResults)
					{
						videoCodecByPath[path] = vc;
						audioCodecByPath[path] = ac;
					}

					var remuxDurations = new double[writeFiles.Count];
					for (var i = 0; i < writeFiles.Count; i++)
					{
						remuxDurations[i] = i == 0 && introApplied
							? introWorkSeconds
							: Math.Max(0.1, GetClipDurationSeconds(videoDurations, writeFiles[i].Path));
					}

					for (int i = 0; i < writeFiles.Count; i++)
					{
						ct.ThrowIfCancellationRequested();
						var input = writeFiles[i].Path;
						ReportCombineStep($"Remuxing clip {i + 1} of {writeFiles.Count} to MPEG-TS…");
						Logger.Log($"Remuxing part {i + 1}/{writeFiles.Count}: {Path.GetFileName(input)}");
						var partTsFile = Path.Combine(TempPathHelper.GetTempPath(), $"combine_part_{Guid.NewGuid():N}.ts");
						videoCodecByPath.TryGetValue(input, out var vProbe);
						audioCodecByPath.TryGetValue(input, out var aProbe);
						var partTsOpts = new List<FfmpegOption?>
						{
							FfmpegOption.Unary(FfmpegArguments.OverwriteOutputFile),
							i == 0 ? scanOpt : default,
							FfmpegCommandLine.DefaultInputThreadQueue(),
							FfmpegOption.Pair(FfmpegArguments.Input, FfmpegCommandLine.Quoted(input)),
							FfmpegOption.Pair(FfmpegArguments.SelectVideoCodec, FfmpegArguments.StreamCopy),
							MpegTsVideoBitstream.GetMp4ToAnnexBOption(vProbe),
						};
						if (MpegTsConcatAudio.ShouldTranscodeAudioMp4ToTs(aProbe))
							Logger.Log("Clip audio is Opus: using AAC in MPEG-TS intermediate.");
						MpegTsConcatAudio.AppendMp4ToTsAudioOptions(partTsOpts, aProbe);
						partTsOpts.Add(FfmpegOption.Pair(FfmpegArguments.InputFormat, FfmpegArguments.InputFormatMpegTs));
						partTsOpts.Add(FfmpegOption.Positional(FfmpegCommandLine.Quoted(partTsFile)));
						await RunCombineFfmpegWithProgressAsync(
							FfmpegCommandLine.Build(partTsOpts),
							ct,
							remuxDurations[i]).ConfigureAwait(false);
						if (!File.Exists(partTsFile))
						{
							combineSucceeded = false;
							Logger.Log($"MPEG-TS remux failed for clip {i + 1}: {Path.GetFileName(input)}");
							ReportCombineStep($"Failed: MPEG-TS remux for clip {i + 1}.");
							break;
						}

						partTsFiles.Add(partTsFile);

						// Intro-merged (and other managed) temps are obsolete after remux; free when on output volume.
						// Never delete original source clips — only paths we created under the temp root.
						if (tempFilesToDelete.Contains(input)
							&& TempPathHelper.TryDeleteObsoleteTemporaryOnOutputVolume(input, combineOutputFile, Logger.Log))
						{
							tempFilesToDelete.Remove(input);
						}
					}

					if (combineSucceeded && partTsFiles.Count > 0)
					{
						ReportCombineStep("Writing final MP4…");
						Logger.Log(
							partTsFiles.Count == 1
								? "Finalizing MPEG-TS into MP4 (stream copy)..."
								: $"Concatenating {partTsFiles.Count} MPEG-TS parts into MP4 (stream copy)...");

						var tsInput = ConcatPath.JoinConcatProtocol(partTsFiles.ToArray());
						var finalizeParts = new List<FfmpegOption?>
						{
							FfmpegOption.Unary(FfmpegArguments.OverwriteOutputFile),
							FfmpegCommandLine.DefaultInputThreadQueue(),
							FfmpegOption.Pair(FfmpegArguments.Input, FfmpegCommandLine.Quoted(tsInput)),
							trimEndOpt,
						};
						LegacyFastEncoding.AppendStreamCopyTail(finalizeParts);
						finalizeParts.Add(FfmpegOption.Positional(FfmpegCommandLine.Quoted(combineOutputFile)));

						await RunCombineFfmpegWithProgressAsync(
							FfmpegCommandLine.Build(finalizeParts),
							ct,
							estimatedOutputSeconds).ConfigureAwait(false);
					}
					else if (combineSucceeded)
					{
						combineSucceeded = false;
						Logger.Log("Combine failed: MPEG-TS parts were not created.");
						ReportCombineStep("Failed: MPEG-TS parts were not created.");
					}
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception e)
				{
					combineSucceeded = false;
					Logger.Log($"Error during combine: {e.Message}");
					ReportCombineStep($"Failed: {e.Message}");
				}
				finally
				{
					try
					{
						foreach (var partTs in partTsFiles)
							TempPathHelper.DeleteTemporaryFileUnlessRetained(partTs);
						foreach (var tempFile in tempFilesToDelete)
							TempPathHelper.DeleteTemporaryFileUnlessRetained(tempFile);
					}
					catch (Exception e)
					{
						Logger.Log(e.Message);
					}
				}
			}

			if (combineSucceeded
				&& (!File.Exists(combineOutputFile) || new FileInfo(combineOutputFile).Length <= 0))
			{
				combineSucceeded = false;
				Logger.Log("Combine failed: output file missing or empty.");
				ReportCombineStep("Failed: output file missing or empty.");
			}

			await Dispatcher.UIThread.InvokeAsync(() => { OutputPath = FFMpegUtils.Instance.CleanupPath(combineOutputFile); });
			Logger.Log(combineSucceeded ? "Combine complete." : "Combine failed.");
			if (combineSucceeded)
			{
				// Media merge/write complete — park at media cap before optional post steps.
				SetCombineProgress(_progressMediaCap);
				var introChapterOffsetSeconds = introApplied ? IntroDurationSeconds : 0;
				await WriteCombineEditMapIfNeededAsync(
					combineOutputFile,
					originalSourcePaths,
					videoDurations,
					introApplied,
					ct).ConfigureAwait(false);
				await WriteOffsetRecordingJsonIfNeededAsync(combineOutputFile, introChapterOffsetSeconds, ct)
					.ConfigureAwait(false);
				await CreateBoxScoreSessionIfNeededAsync(ct).ConfigureAwait(false);
				await RunInningDetectorIfNeededAsync(combineOutputFile, ct).ConfigureAwait(false);
				await UploadToYouTubeIfNeededAsync(combineOutputFile, introChapterOffsetSeconds, ct)
					.ConfigureAwait(false);
				FinishCombineProgress();
				ReportCombineStep("Finished successfully.");
				if (UiBehaviorSettingsRuntime.OpenOutputFolderOnComplete)
					FolderOpener.OpenContainingFolderIfExists(combineOutputFile);
			}
		}
		catch (OperationCanceledException)
		{
			Logger.Log("Combine cancelled.");
			throw;
		}
		catch (Exception ex)
		{
			ReportCombineStep($"Failed: {ex.Message}");
			Logger.Log($"Combine failed: {ex.Message}");
		}
	}

	private async Task UploadToYouTubeIfNeededAsync(
		string combineOutputFile,
		double introChapterOffsetSeconds,
		CancellationToken ct)
	{
		var accountId = SelectedYouTubeUploadTarget?.Id?.Trim() ?? "";
		if (string.IsNullOrWhiteSpace(accountId))
			return;

		var accountLabel = SelectedYouTubeUploadTarget?.DisplayName ?? accountId;
		try
		{
			_lastYouTubeStatusBytes = -1;
			ReportCombineStep($"Uploading to YouTube ({accountLabel})…");
			ReportYouTubeUploadProgress(0);

			var descriptionPath = Path.ChangeExtension(combineOutputFile, ".txt");
			string description;
			if (File.Exists(descriptionPath))
			{
				description = await File.ReadAllTextAsync(descriptionPath, ct).ConfigureAwait(false);
			}
			else
			{
				description = RecordingJsonElapsedOffset.BuildYoutubeDescription(
					null,
					EventDate,
					EventInfo,
					VisitorName,
					VisitorScore,
					HomeName,
					HomeScore,
					introChapterOffsetSeconds);
			}

			var title = BuildYouTubeTitle();
			var result = await YouTubeAccountService.UploadAsync(
				accountId,
				combineOutputFile,
				title,
				description,
				privacyStatus: string.IsNullOrWhiteSpace(YouTubePrivacyStatus) ? "private" : YouTubePrivacyStatus.Trim(),
				ct,
				Logger.Log,
				progress: (sent, total) =>
				{
					ReportYouTubeUploadProgress(total > 0 ? (double)sent / total : 0);
					// Refresh status ~every 512 KiB (or first/last) so the UI stays responsive.
					if (_lastYouTubeStatusBytes >= 0
						&& sent < total
						&& sent - _lastYouTubeStatusBytes < 512L * 1024)
					{
						return;
					}

					_lastYouTubeStatusBytes = sent;
					ReportCombineStep(
						$"Uploading to YouTube ({accountLabel}): " +
						$"{YouTubeAccountService.FormatByteSize(sent)} / {YouTubeAccountService.FormatByteSize(total)} " +
						$"({YouTubeAccountService.FormatPercent(sent, total)})");
				},
				madeForKids: YouTubeMadeForKids).ConfigureAwait(false);

			if (!result.Success)
			{
				Logger.Log($"YouTube upload failed: {result.ErrorMessage}");
				ReportCombineStep($"YouTube upload failed: {result.ErrorMessage}");
			}
			else if (!string.IsNullOrWhiteSpace(result.VideoId))
			{
				ReportCombineStep($"YouTube upload complete: https://youtu.be/{result.VideoId}");
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex)
		{
			Logger.Log($"YouTube upload failed: {ex.Message}");
			ReportCombineStep($"YouTube upload failed: {ex.Message}");
		}
	}

	private string BuildYouTubeTitle()
	{
		string title;
		if (!string.IsNullOrWhiteSpace(IntroTitle))
		{
			title = IntroTitle.Trim();
		}
		else if (!string.IsNullOrWhiteSpace(VisitorName) && !string.IsNullOrWhiteSpace(HomeName))
		{
			title = $"{VisitorName.Trim()} vs. {HomeName.Trim()}";
			if (!string.IsNullOrWhiteSpace(EventInfo))
				title = $"{title} — {EventInfo.Trim()}";
		}
		else if (!string.IsNullOrWhiteSpace(EventInfo))
		{
			title = EventInfo.Trim();
		}
		else
		{
			title = Path.GetFileNameWithoutExtension(OutputPath) ?? "Combined video";
		}

		if (EventDate.HasValue)
			title = $"{EventDate.Value:yyyy-MM-dd} {title}";

		return title;
	}

	private async Task WriteOffsetRecordingJsonIfNeededAsync(
		string combineOutputFile,
		double introChapterOffsetSeconds,
		CancellationToken ct)
	{
		if (!BaseballLoggerSettingsRuntime.IsEnabled)
			return;

		var jsonSource = RecordingJsonPath?.Trim();
		if (string.IsNullOrWhiteSpace(jsonSource))
			return;

		try
		{
			ReportCombineStep("Writing offset recording JSON…");
			var offsetSeconds = TrimFirstVideo ? StartRange.TotalSeconds : 0;
			var jsonDestPath = Path.ChangeExtension(combineOutputFile, ".json");
			var txtDestPath = Path.ChangeExtension(combineOutputFile, ".txt");
			var offsetRoot = await RecordingJsonElapsedOffset.WriteOffsetCopyAsync(
				jsonSource,
				jsonDestPath,
				offsetSeconds,
				ct,
				Logger.Log,
				introChapterOffsetSeconds).ConfigureAwait(false);

			RecordingJsonElapsedOffset.ApplyCombineMetadata(
				offsetRoot,
				IntroTitle,
				IntroSubtitle,
				IntroDetails,
				IncludeIntro && HasIntroContent ? IntroDurationSeconds : 0,
				EventDate,
				EventInfo,
				VisitorName,
				VisitorScore,
				HomeName,
				HomeScore);
			await RecordingJsonElapsedOffset.WriteJsonNodeAsync(offsetRoot, jsonDestPath, ct, Logger.Log)
				.ConfigureAwait(false);

			ReportCombineStep("Writing YouTube description…");
			// Intro is already baked into offsetRoot elapsed times; do not add it again.
			await RecordingJsonElapsedOffset.WriteYoutubeDescriptionAsync(
				offsetRoot,
				txtDestPath,
				EventDate,
				EventInfo,
				VisitorName,
				VisitorScore,
				HomeName,
				HomeScore,
				ct,
				Logger.Log).ConfigureAwait(false);

			await UploadModifiedRecordingIfNeededAsync(jsonSource, offsetRoot, ct).ConfigureAwait(false);

			// MP4 chapter embedding is disabled for now; YouTube chapters come from the .txt description.
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex)
		{
			Logger.Log($"Failed to write recording JSON / YouTube description: {ex.Message}");
		}
	}

	private async Task UploadModifiedRecordingIfNeededAsync(
		string jsonSource,
		System.Text.Json.Nodes.JsonNode offsetRoot,
		CancellationToken ct)
	{
		if (!BaseballLoggerSettingsRuntime.IsEnabled)
			return;

		if (offsetRoot is null)
			return;

		var configuredServer = BaseballLoggerSettingsRuntime.ServerUrl;
		if (!ModifiedRecordingUploader.CanUploadFromSource(jsonSource, configuredServer))
		{
			Logger.Log(
				"Skipping modified recording upload: recording JSON is not a share URL on the configured Baseball Logger server.");
			return;
		}

		try
		{
			ReportCombineStep("Uploading modified recording JSON…");
			var serverBase = ModifiedRecordingUploader.ResolveServerBaseUrl(configuredServer);
			var jsonBody = offsetRoot.ToJsonString();
			var result = await ModifiedRecordingUploader.UploadModifiedAsync(
				serverBase,
				jsonSource,
				jsonBody,
				BaseballLoggerSettingsRuntime.ApiKey,
				ct,
				Logger.Log).ConfigureAwait(false);

			if (!string.IsNullOrWhiteSpace(result.SourceViewUrl))
				Logger.Log($"Modified recording available at: {result.SourceViewUrl}");

			await UploadBoxScoreIfNeededAsync(
				jsonSource,
				serverBase,
				result.SourceRecordingId,
				ct).ConfigureAwait(false);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex)
		{
			Logger.Log($"Failed to upload modified recording JSON: {ex.Message}");
		}
	}

	private async Task UploadBoxScoreIfNeededAsync(
		string jsonSource,
		string serverBase,
		string sourceRecordingId,
		CancellationToken ct)
	{
		if (!BaseballLoggerSettingsRuntime.IsEnabled)
			return;

		if (!BoxScoreUploader.CanUpload(
			    jsonSource,
			    BoxScoreImagePath,
			    BaseballLoggerSettingsRuntime.ServerUrl,
			    BaseballLoggerSettingsRuntime.ApiKey))
		{
			if (!string.IsNullOrWhiteSpace(BoxScoreImagePath))
			{
				Logger.Log(
					"Skipping box score upload: image path, Recording JSON, server URL, and API key are all required.");
			}
			return;
		}

		try
		{
			ReportCombineStep("Uploading box score image…");
			UploadBoxScoreResult result;
			if (!string.IsNullOrWhiteSpace(sourceRecordingId))
			{
				result = await BoxScoreUploader.UploadToRecordingAsync(
					serverBase,
					sourceRecordingId,
					BoxScoreImagePath,
					BaseballLoggerSettingsRuntime.ApiKey,
					ct,
					Logger.Log).ConfigureAwait(false);
			}
			else
			{
				result = await BoxScoreUploader.UploadAsync(
					serverBase,
					jsonSource,
					BoxScoreImagePath,
					BaseballLoggerSettingsRuntime.ApiKey,
					ct,
					Logger.Log).ConfigureAwait(false);
			}

			var status = result.Parsed
				? "Box score uploaded and parsed."
				: result.ParseSkipped
					? "Box score uploaded (parse skipped)."
					: !string.IsNullOrWhiteSpace(result.ParseError)
						? $"Box score uploaded (parse failed: {result.ParseError})."
						: "Box score uploaded.";
			Logger.Log(status);
			if (!string.IsNullOrWhiteSpace(result.ImageUrl))
				Logger.Log($"Box score image URL: {result.ImageUrl}");
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex)
		{
			Logger.Log($"Failed to upload box score: {ex.Message}");
		}
	}

	private async Task WriteCombineEditMapIfNeededAsync(
		string combineOutputFile,
		IReadOnlyList<string> originalSourcePaths,
		IReadOnlyDictionary<string, double> videoDurations,
		bool introApplied,
		CancellationToken ct)
	{
		if (string.IsNullOrWhiteSpace(combineOutputFile) || !File.Exists(combineOutputFile))
			return;
		if (originalSourcePaths == null || originalSourcePaths.Count == 0)
			return;

		try
		{
			ReportCombineStep("Writing combine edit map…");
			var clips = new List<(string Path, double DurationSeconds)>(originalSourcePaths.Count);
			foreach (var path in originalSourcePaths)
			{
				var duration = 0.0;
				if (videoDurations == null || !videoDurations.TryGetValue(path, out duration) || duration <= 0)
					throw new InvalidOperationException($"Combine map is missing a duration for '{path}'.");
				clips.Add((path, duration));
			}

			var map = CombineEditMapIO.Build(
				combineOutputFile,
				clips,
				introApplied,
				IntroDurationSeconds,
				TrimFirstVideo,
				StartRange.TotalSeconds,
				TrimLastVideo,
				EndRange.TotalSeconds);

			await CombineEditMapIO.WriteAsync(map, ct, Logger.Log).ConfigureAwait(false);
			await CombineEditMapEmbedder.TryEmbedAsync(map, ct, Logger.Log).ConfigureAwait(false);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex)
		{
			Logger.Log($"Failed to write combine edit map: {ex.Message}");
		}
	}

	private async Task RunInningDetectorIfNeededAsync(string combineOutputFile, CancellationToken ct)
	{
		if (!RunInningDetectorAfterCombine)
			return;
		if (string.IsNullOrWhiteSpace(combineOutputFile) || !File.Exists(combineOutputFile))
			return;

		try
		{
			var outputJsonPath = InningDetectionRecordingWriter.BuildUniqueOutputPath(combineOutputFile);
			InningDetectionResult result;

			// Prefer LRF proxies sitting next to the combine source clips when the edit map
			// is available and every clip has a matching .LRF sibling.
			if (CombineEditMapIO.TryFindMapPath(combineOutputFile, out _)
				&& await TryRunLrfInningDetectorAfterCombineAsync(combineOutputFile, outputJsonPath, ct)
					.ConfigureAwait(false) is { } lrfResult)
			{
				result = lrfResult;
			}
			else
			{
				ReportCombineStep("Running inning detector on combined MP4…");
				result = await HalfInningDetector.DetectAsync(
					combineOutputFile,
					ct,
					log: Logger.Log,
					progress01: ReportCombineInningDetectorProgress,
					options: new HalfInningDetector.Options
					{
						SkipIntroTitleCards = true,
					},
					outputJsonPath: outputJsonPath,
					status: ReportCombineStep).ConfigureAwait(false);
			}

			Logger.Log($"Inning detector JSON: {result.OutputJsonPath}");
			if (!string.IsNullOrWhiteSpace(result.OutputYoutubeDescriptionPath))
				Logger.Log($"Inning detector YouTube bookmarks: {result.OutputYoutubeDescriptionPath}");
			if (!string.IsNullOrWhiteSpace(result.ArtifactHandoffPath))
				Logger.Log($"Inning-detect Cursor handoff: {result.ArtifactHandoffPath}");
			ReportCombineStep(
				string.IsNullOrWhiteSpace(result.ArtifactHandoffPath)
					? $"Inning detector finished ({result.Events?.Count ?? 0} events)."
					: $"Inning detector finished ({result.Events?.Count ?? 0} events). Cursor handoff: {result.ArtifactHandoffPath}");
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex)
		{
			Logger.Log($"Inning detector failed: {ex.Message}");
			ReportCombineStep($"Inning detector failed: {ex.Message}");
		}
	}

	private async Task<InningDetectionResult> TryRunLrfInningDetectorAfterCombineAsync(
		string combineOutputFile,
		string outputJsonPath,
		CancellationToken ct)
	{
		try
		{
			var map = await CombineEditMapIO.LoadAsync(combineOutputFile, ct).ConfigureAwait(false);
			if (!LrfInningDetector.TryResolveLrfPathsAlongsideSources(map, out var lrfPaths, Logger.Log))
			{
				ReportCombineStep("LRF proxies not found beside all source clips — using combined MP4.");
				return null;
			}

			var sampleInterval = UiBehaviorSettingsRuntime.LrfInningSampleIntervalSeconds;
			ReportCombineStep(
				$"Running inning detector on {lrfPaths.Count} LRF proxy file(s) (sample every {sampleInterval:0.###}s)…");
			return await LrfInningDetector.DetectWithResolvedLrfAsync(
					combineOutputFile,
					map,
					lrfPaths,
					ct,
					log: Logger.Log,
					progress01: ReportCombineInningDetectorProgress,
					options: new LrfInningDetector.Options
					{
						DetectorOptions = LrfInningDetector.Options.CreateDefaultDetectorOptions(sampleInterval),
					},
					outputJsonPath: outputJsonPath,
					status: ReportCombineStep)
				.ConfigureAwait(false);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex)
		{
			Logger.Log($"LRF inning detector unavailable after combine ({ex.Message}); falling back to combined MP4.");
			ReportCombineStep($"LRF inning detector failed ({ex.Message}); falling back to combined MP4.");
			return null;
		}
	}

	/// <summary>
	/// When there is no share-linked session JSON, create a score-only (or image) session
	/// from Combine game info via <c>POST /api/boxscore-sessions</c>.
	/// </summary>
	private async Task CreateBoxScoreSessionIfNeededAsync(CancellationToken ct)
	{
		if (!BaseballLoggerSettingsRuntime.IsEnabled)
			return;

		var configuredServer = BaseballLoggerSettingsRuntime.ServerUrl;
		var apiKey = BaseballLoggerSettingsRuntime.ApiKey;
		var jsonSource = RecordingJsonPath?.Trim();

		// Share-linked path already handled revision + optional image upload.
		if (ModifiedRecordingUploader.CanUploadFromSource(jsonSource, configuredServer))
			return;

		if (!BoxScoreSessionCreator.CanCreate(VisitorName, HomeName, configuredServer, apiKey))
		{
			if (!string.IsNullOrWhiteSpace(BoxScoreImagePath)
				&& (string.IsNullOrWhiteSpace(VisitorName) || string.IsNullOrWhiteSpace(HomeName)))
			{
				Logger.Log(
					"Skipping box-score session create: visitor and home team names are required when there is no recording JSON.");
			}
			return;
		}

		try
		{
			ReportCombineStep("Creating box-score session…");
			var serverBase = ModifiedRecordingUploader.ResolveServerBaseUrl(configuredServer);
			var sessionId = BuildGameInfoOutputFileName();
			var request = new CreateBoxScoreSessionRequest(
				VisitorName,
				HomeName,
				VisitorScore ?? 0,
				HomeScore ?? 0,
				EventDate?.ToString("yyyy-MM-dd"),
				null,
				string.IsNullOrWhiteSpace(sessionId) ? null : sessionId,
				EventInfo,
				IntroTitle,
				IntroSubtitle,
				IntroDetails,
				IncludeIntro && HasIntroContent ? IntroDurationSeconds : 0,
				string.IsNullOrWhiteSpace(BoxScoreImagePath) ? null : BoxScoreImagePath);

			var result = await BoxScoreSessionCreator.CreateAsync(
				serverBase,
				apiKey,
				request,
				ct,
				Logger.Log).ConfigureAwait(false);

			if (!string.IsNullOrWhiteSpace(result.ViewUrl))
			{
				var absoluteView = result.ViewUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase)
					? result.ViewUrl
					: $"{serverBase.TrimEnd('/')}{result.ViewUrl}";
				Logger.Log($"Box-score session available at: {absoluteView}");
			}

			if (result.ManualOnly)
			{
				Logger.Log("Box-score session created without image; stats can be entered on the web detail page.");
			}
			else if (result.HasBoxScore)
			{
				var status = result.Parsed == true
					? "Box score uploaded and parsed."
					: result.ParseSkipped
						? "Box score uploaded (parse skipped)."
						: !string.IsNullOrWhiteSpace(result.ParseError)
							? $"Box score uploaded (parse failed: {result.ParseError})."
							: "Box score uploaded.";
				Logger.Log(status);
				if (!string.IsNullOrWhiteSpace(result.ImageUrl))
					Logger.Log($"Box score image URL: {result.ImageUrl}");
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex)
		{
			Logger.Log($"Failed to create box-score session: {ex.Message}");
		}
	}

	private void UpdateIntroTitleFromGameInfo()
	{
		if (!string.IsNullOrWhiteSpace(VisitorName) && !string.IsNullOrWhiteSpace(HomeName))
		{
			var newTitle = DefaultIntroTitle.Replace("{VISITOR}", VisitorName).Replace("{HOME}", HomeName);
			IntroTitle = newTitle;
		}
	}

}
