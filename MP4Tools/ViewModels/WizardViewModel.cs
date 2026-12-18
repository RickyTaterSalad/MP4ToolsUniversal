using Avalonia.Media.Imaging;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MP4ToolsLib;
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MP4Tools.ViewModels;

public partial class WizardViewModel : ViewModelBase
{
	private CancellationTokenSource _previewCts;

	public CombineViewModel Combine { get; }

	[ObservableProperty]
	private int _wizardStepIndex;

	[ObservableProperty]
	private bool _hasInputFiles;

	/// <summary>Folder that supplied the current clip list (or parent folder of a single dropped file).</summary>
	[ObservableProperty]
	private string _sourceFolderPath = "";

	[ObservableProperty]
	private bool _isStepFiles = true;

	[ObservableProperty]
	private bool _isStepDetails;

	[ObservableProperty]
	private bool _isStepConfirm;

	[ObservableProperty]
	private bool _canGoNext;

	[ObservableProperty]
	private bool _canGoPrevious;

	[ObservableProperty]
	private Bitmap _previewImage;

	[ObservableProperty]
	private bool _hasPreviewImage;

	[ObservableProperty]
	private string _previewStatus = "Preview will appear here.";

	[ObservableProperty]
	private bool _showIntroPreview = true;

	/// <summary>Radio: Include Intro.</summary>
	[ObservableProperty]
	private bool _includeIntroOption = true;

	/// <summary>Radio: No Intro.</summary>
	[ObservableProperty]
	private bool _noIntroOption;

	public RelayCommand NextCommand { get; }
	public RelayCommand PreviousCommand { get; }
	public RelayCommand RestartFilesCommand { get; }

	[ObservableProperty]
	private bool _canRestartFiles;

	/// <summary>True after a successful combine on the confirm step; swaps Combine for Start Over.</summary>
	[ObservableProperty]
	private bool _isRunComplete;

	[ObservableProperty]
	private bool _showConfirmRunActions = true;

	[ObservableProperty]
	private bool _showConfirmStartOver;

	private bool _combineRunWasActive;

	public WizardViewModel()
	{
		Combine = new CombineViewModel
		{
			RunInningDetectorAfterCombine = false,
			IncludeIntro = true,
		};

		NextCommand = new RelayCommand(GoNext, () => CanGoNext);
		PreviousCommand = new RelayCommand(GoPrevious, () => CanGoPrevious);
		RestartFilesCommand = new RelayCommand(RestartFiles, () => CanRestartFiles);

		Combine.InputFiles.CollectionChanged += OnCombineInputFilesChanged;
		Combine.PropertyChanged += OnCombinePropertyChanged;
		Combine.StartRange.PropertyChanged += OnStartRangeChanged;
		Combine.EndRange.PropertyChanged += OnEndRangeChanged;

		RefreshHasInputFiles();
		RefreshSourceFolderPath();
		RefreshNavigation();
		SyncIntroRadiosFromCombine();
	}

	partial void OnCanRestartFilesChanged(bool value) => RestartFilesCommand.NotifyCanExecuteChanged();

	partial void OnIsRunCompleteChanged(bool value) => RefreshConfirmActionVisibility();

	/// <summary>
	/// Return to the empty folder-drop state on step 0 without wiping event/intro details.
	/// </summary>
	private void RestartFiles()
	{
		if (!CanRestartFiles)
			return;

		IsRunComplete = false;
		_combineRunWasActive = false;
		WizardStepIndex = 0;
		Combine.TrimFirstVideo = false;
		Combine.TrimLastVideo = false;
		Combine.StartRange.Minutes = 0;
		Combine.StartRange.Seconds = 0;
		Combine.EndRange.Minutes = 0;
		Combine.EndRange.Seconds = 0;
		Combine.SelectedInputFile = null;
		Combine.SyncSelectedInputFiles([]);
		Combine.OperationStatus = string.Empty;
		Combine.ShowProgress = false;
		Combine.Progress = 0;
		// Clears InputFiles via OnInputPathSet.
		Combine.InputPath = string.Empty;
		RefreshHasInputFiles();
		RefreshSourceFolderPath();
		RefreshNavigation();
	}

	/// <summary>
	/// Replace the wizard clip list with videos from <paramref name="folderPath"/>.
	/// Always reloads, even when the same folder is dropped again.
	/// </summary>
	public bool ReplaceInputFolder(string folderPath)
	{
		if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath) || Combine.CanStop)
			return false;

		WizardStepIndex = 0;
		if (string.Equals(Combine.InputPath, folderPath, StringComparison.OrdinalIgnoreCase))
		{
			// Force OnInputPathSet to run a full clear+reload for the same path.
			Combine.InputPath = string.Empty;
		}

		return Combine.AcceptDroppedFolder(folderPath);
	}

	/// <summary>Replace the wizard clip list with a single dropped video.</summary>
	public bool ReplaceInputVideoFile(string filePath)
	{
		if (!CombineFile.IsSupportedVideoFile(filePath) || Combine.CanStop)
			return false;

		WizardStepIndex = 0;
		if (string.Equals(Combine.InputPath, filePath, StringComparison.OrdinalIgnoreCase))
			Combine.InputPath = string.Empty;

		return Combine.AcceptDroppedVideoFile(filePath);
	}

	private void OnStartRangeChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName is not (nameof(TimeRange.Minutes) or nameof(TimeRange.Seconds) or nameof(TimeRange.Hours)))
			return;
		if (Combine.StartRange.TotalSeconds > 0 && !Combine.TrimFirstVideo)
			Combine.TrimFirstVideo = true;
	}

	private void OnEndRangeChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName is not (nameof(TimeRange.Minutes) or nameof(TimeRange.Seconds) or nameof(TimeRange.Hours)))
			return;
		if (Combine.EndRange.TotalSeconds > 0 && !Combine.TrimLastVideo)
			Combine.TrimLastVideo = true;
	}

	partial void OnWizardStepIndexChanged(int value)
	{
		IsStepFiles = value == 0;
		IsStepDetails = value == 1;
		IsStepConfirm = value == 2;
		RefreshNavigation();

		if (value == 2)
			SchedulePreviewRefresh();
	}

	partial void OnCanGoNextChanged(bool value) => NextCommand.NotifyCanExecuteChanged();

	partial void OnCanGoPreviousChanged(bool value) => PreviousCommand.NotifyCanExecuteChanged();

	partial void OnIncludeIntroOptionChanged(bool value)
	{
		if (!value)
			return;

		NoIntroOption = false;
		if (!Combine.IncludeIntro)
			Combine.IncludeIntro = true;
		ShowIntroPreview = true;
		if (WizardStepIndex == 2)
			SchedulePreviewRefresh();
	}

	partial void OnNoIntroOptionChanged(bool value)
	{
		if (!value)
			return;

		IncludeIntroOption = false;
		if (Combine.IncludeIntro)
			Combine.IncludeIntro = false;
		ShowIntroPreview = false;
		ClearPreview("No intro will be added.");
	}

	private void GoNext()
	{
		if (WizardStepIndex >= 2)
			return;
		WizardStepIndex++;
	}

	private void GoPrevious()
	{
		if (WizardStepIndex <= 0 || Combine.CanStop || IsRunComplete)
			return;
		WizardStepIndex--;
	}

	private void OnCombineInputFilesChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		RefreshHasInputFiles();
		RefreshSourceFolderPath();
		RefreshNavigation();
		if (WizardStepIndex == 2 && IncludeIntroOption)
			SchedulePreviewRefresh();
	}

	private void OnCombinePropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
			case nameof(CombineViewModel.InputPath):
				RefreshSourceFolderPath();
				break;
			case nameof(CombineViewModel.CanStop):
				UpdateRunCompleteFromCombineStop();
				RefreshNavigation();
				break;
			case nameof(CombineViewModel.OperationStatus):
				if (!Combine.CanStop && _combineRunWasActive == false && WizardStepIndex == 2)
					TryMarkCombineRunComplete();
				break;
			case nameof(CombineViewModel.IncludeIntro):
				SyncIntroRadiosFromCombine();
				ShowIntroPreview = Combine.IncludeIntro;
				if (WizardStepIndex == 2)
				{
					if (Combine.IncludeIntro)
						SchedulePreviewRefresh();
					else
						ClearPreview("No intro will be added.");
				}
				break;
			case nameof(CombineViewModel.IntroTitle):
			case nameof(CombineViewModel.IntroSubtitle):
			case nameof(CombineViewModel.IntroDetails):
			case nameof(CombineViewModel.IntroDurationSeconds):
			case nameof(CombineViewModel.EventInfo):
			case nameof(CombineViewModel.EventDate):
			case nameof(CombineViewModel.VisitorName):
			case nameof(CombineViewModel.HomeName):
			case nameof(CombineViewModel.VisitorScore):
			case nameof(CombineViewModel.HomeScore):
				if (WizardStepIndex == 2 && Combine.IncludeIntro)
					SchedulePreviewRefresh();
				break;
		}
	}

	private void SyncIntroRadiosFromCombine()
	{
		var include = Combine.IncludeIntro;
		if (IncludeIntroOption != include)
			IncludeIntroOption = include;
		if (NoIntroOption == include)
			NoIntroOption = !include;
		ShowIntroPreview = include;
	}

	private void RefreshHasInputFiles() =>
		HasInputFiles = Combine.InputFiles.Count > 0;

	private void RefreshSourceFolderPath()
	{
		var input = Combine.InputPath?.Trim() ?? "";
		if (!string.IsNullOrWhiteSpace(input) && Directory.Exists(input))
		{
			SourceFolderPath = input;
			return;
		}

		if (!string.IsNullOrWhiteSpace(input) && File.Exists(input))
		{
			SourceFolderPath = Path.GetDirectoryName(input) ?? "";
			return;
		}

		var first = Combine.InputFiles.FirstOrDefault(f => !string.IsNullOrWhiteSpace(f?.Path));
		SourceFolderPath = first == null ? "" : (Path.GetDirectoryName(first.Path) ?? "");
	}

	private void UpdateRunCompleteFromCombineStop()
	{
		if (Combine.CanStop)
		{
			_combineRunWasActive = true;
			IsRunComplete = false;
			return;
		}

		if (_combineRunWasActive)
		{
			_combineRunWasActive = false;
			TryMarkCombineRunComplete();
		}
	}

	private void TryMarkCombineRunComplete()
	{
		if (WizardStepIndex != 2 || Combine.CanStop)
			return;
		IsRunComplete = IsSuccessfulOperationStatus(Combine.OperationStatus);
	}

	private static bool IsSuccessfulOperationStatus(string status)
	{
		if (string.IsNullOrWhiteSpace(status))
			return false;
		return status.Equals("Finished successfully.", StringComparison.OrdinalIgnoreCase)
			|| status.StartsWith("YouTube upload complete", StringComparison.OrdinalIgnoreCase);
	}

	private void RefreshConfirmActionVisibility()
	{
		var onConfirm = WizardStepIndex == 2;
		ShowConfirmStartOver = onConfirm && IsRunComplete && !Combine.CanStop;
		ShowConfirmRunActions = onConfirm && !IsRunComplete && !Combine.CanStop;
	}

	private void RefreshNavigation()
	{
		CanGoNext = WizardStepIndex < 2
			&& !Combine.CanStop
			&& !IsRunComplete
			&& (WizardStepIndex > 0 || HasInputFiles);
		CanGoPrevious = WizardStepIndex > 0 && !Combine.CanStop && !IsRunComplete;
		CanRestartFiles = !Combine.CanStop
			&& ((WizardStepIndex == 0 && HasInputFiles) || (WizardStepIndex == 2 && IsRunComplete));
		RefreshConfirmActionVisibility();
	}

	private void SchedulePreviewRefresh()
	{
		if (!Combine.IncludeIntro)
		{
			ClearPreview("No intro will be added.");
			return;
		}

		_previewCts?.Cancel();
		_previewCts?.Dispose();
		var cts = new CancellationTokenSource();
		_previewCts = cts;
		_ = RefreshPreviewDebouncedAsync(cts);
	}

	private async Task RefreshPreviewDebouncedAsync(CancellationTokenSource cts)
	{
		try
		{
			await Task.Delay(450, cts.Token).ConfigureAwait(true);
			PreviewStatus = "Updating preview…";
			await RefreshPreviewAsync(cts.Token).ConfigureAwait(true);
		}
		catch (OperationCanceledException)
		{
			// superseded
		}
		catch (Exception ex)
		{
			PreviewStatus = $"Preview failed: {ex.Message}";
			Debug.WriteLine($"[Wizard intro preview] {ex}");
		}
	}

	private async Task RefreshPreviewAsync(CancellationToken ct)
	{
		string path = null;
		try
		{
			var referencePath = Combine.InputFiles
				.Select(f => f?.Path)
				.FirstOrDefault(p => !string.IsNullOrWhiteSpace(p) && File.Exists(p));

			path = await IntroVideoComposerAsync.RenderIntroPreviewAsync(
				referencePath,
				Combine.IntroTitle ?? string.Empty,
				Combine.IntroSubtitle ?? string.Empty,
				Combine.IntroDetails ?? string.Empty,
				titleFontSize: 128,
				subtitleFontSize: 64,
				detailsFontSize: 48,
				lineGap: 36,
				backgroundColor: "0x1E1E1E",
				textColor: "white",
				scaleFontsToResolution: true,
				maxPreviewWidth: 1280,
				log: _ => { },
				ct: ct).ConfigureAwait(false);

			ct.ThrowIfCancellationRequested();
			var bitmap = new Bitmap(path);
			await Dispatcher.UIThread.InvokeAsync(() =>
			{
				if (ct.IsCancellationRequested)
				{
					bitmap.Dispose();
					return;
				}

				var previous = PreviewImage;
				PreviewImage = bitmap;
				HasPreviewImage = true;
				PreviewStatus = string.IsNullOrWhiteSpace(referencePath)
					? "Preview (default 1920×1080 — drop clips for exact sizing)"
					: "Intro preview";
				previous?.Dispose();
			});
		}
		finally
		{
			TempPathHelper.DeleteTemporaryFileUnlessRetained(path);
		}
	}

	private void ClearPreview(string status)
	{
		_previewCts?.Cancel();
		var previous = PreviewImage;
		PreviewImage = null;
		HasPreviewImage = false;
		PreviewStatus = status;
		previous?.Dispose();
	}
}
