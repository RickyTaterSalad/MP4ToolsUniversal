using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;

namespace MP4Tools.ViewModels;

public partial class TrimWizardViewModel : ViewModelBase
{
	public TrimViewModel Trim { get; }

	[ObservableProperty]
	private int _wizardStepIndex;

	[ObservableProperty]
	private bool _hasInputVideo;

	[ObservableProperty]
	private string _sourceVideoPath = "";

	[ObservableProperty]
	private bool _isStepRanges = true;

	[ObservableProperty]
	private bool _isStepConfirm;

	[ObservableProperty]
	private bool _canGoNext;

	[ObservableProperty]
	private bool _canGoPrevious;

	[ObservableProperty]
	private bool _canRestart;

	/// <summary>True after a successful trim on the confirm step; swaps Trim buttons for Start Over.</summary>
	[ObservableProperty]
	private bool _isRunComplete;

	[ObservableProperty]
	private bool _showConfirmRunActions = true;

	[ObservableProperty]
	private bool _showConfirmStartOver;

	[ObservableProperty]
	private int _rangeCount;

	[ObservableProperty]
	private string _rangesSummary = "";

	private bool _trimRunWasActive;

	public RelayCommand NextCommand { get; }
	public RelayCommand PreviousCommand { get; }
	public RelayCommand RestartCommand { get; }

	public TrimWizardViewModel()
	{
		Trim = new TrimViewModel();

		NextCommand = new RelayCommand(GoNext, () => CanGoNext);
		PreviousCommand = new RelayCommand(GoPrevious, () => CanGoPrevious);
		RestartCommand = new RelayCommand(Restart, () => CanRestart);

		Trim.TrimRanges.CollectionChanged += OnTrimRangesChanged;
		Trim.PropertyChanged += OnTrimPropertyChanged;

		RefreshHasInputVideo();
		RefreshSourceVideoPath();
		RefreshRangeSummary();
		RefreshNavigation();
	}

	partial void OnWizardStepIndexChanged(int value)
	{
		IsStepRanges = value == 0;
		IsStepConfirm = value == 1;
		RefreshNavigation();
		if (value == 1)
			RefreshRangeSummary();
	}

	partial void OnCanGoNextChanged(bool value) => NextCommand.NotifyCanExecuteChanged();

	partial void OnCanGoPreviousChanged(bool value) => PreviousCommand.NotifyCanExecuteChanged();

	partial void OnCanRestartChanged(bool value) => RestartCommand.NotifyCanExecuteChanged();

	partial void OnIsRunCompleteChanged(bool value) => RefreshConfirmActionVisibility();

	private void GoNext()
	{
		if (WizardStepIndex >= 1)
			return;
		WizardStepIndex++;
	}

	private void GoPrevious()
	{
		if (WizardStepIndex <= 0 || Trim.CanStop || IsRunComplete)
			return;
		WizardStepIndex--;
	}

	/// <summary>Clear source video and ranges; return to empty drop on step 1.</summary>
	private void Restart()
	{
		if (!CanRestart)
			return;

		IsRunComplete = false;
		_trimRunWasActive = false;
		WizardStepIndex = 0;
		Trim.ClearTimeRangesCommand.Execute(null);
		Trim.ResetTimeRangeCommand.Execute(null);
		Trim.SelectedStartStopRange = null;
		Trim.InputPath = string.Empty;
		Trim.OperationStatus = string.Empty;
		RefreshHasInputVideo();
		RefreshSourceVideoPath();
		RefreshRangeSummary();
		RefreshNavigation();
	}

	/// <summary>
	/// Load a video as the trim source. Clears existing ranges (wizard replace semantics).
	/// Reloads even when the same path is dropped again.
	/// </summary>
	public bool ReplaceInputVideo(string filePath)
	{
		if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath) || Trim.CanStop)
			return false;

		WizardStepIndex = 0;
		Trim.ClearTimeRangesCommand.Execute(null);
		Trim.ResetTimeRangeCommand.Execute(null);

		if (string.Equals(Trim.InputPath, filePath, StringComparison.OrdinalIgnoreCase))
			Trim.InputPath = string.Empty;

		var accepted = Trim.AcceptDroppedVideoFile(filePath);
		RefreshHasInputVideo();
		RefreshSourceVideoPath();
		RefreshRangeSummary();
		RefreshNavigation();
		return accepted;
	}

	private void OnTrimRangesChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		RefreshRangeSummary();
		RefreshNavigation();
	}

	private void OnTrimPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
			case nameof(TrimViewModel.InputPath):
				RefreshHasInputVideo();
				RefreshSourceVideoPath();
				RefreshNavigation();
				break;
			case nameof(TrimViewModel.CanTrim):
				RefreshNavigation();
				break;
			case nameof(TrimViewModel.CanStop):
				UpdateRunCompleteFromTrimStop();
				RefreshNavigation();
				break;
			case nameof(TrimViewModel.OperationStatus):
				if (!Trim.CanStop && !_trimRunWasActive && WizardStepIndex == 1)
					TryMarkTrimRunComplete();
				break;
		}
	}

	private void UpdateRunCompleteFromTrimStop()
	{
		if (Trim.CanStop)
		{
			_trimRunWasActive = true;
			IsRunComplete = false;
			return;
		}

		if (_trimRunWasActive)
		{
			_trimRunWasActive = false;
			TryMarkTrimRunComplete();
		}
	}

	private void TryMarkTrimRunComplete()
	{
		if (WizardStepIndex != 1 || Trim.CanStop)
			return;
		IsRunComplete = IsSuccessfulOperationStatus(Trim.OperationStatus);
	}

	private static bool IsSuccessfulOperationStatus(string status)
	{
		if (string.IsNullOrWhiteSpace(status))
			return false;
		return status.Equals("Finished successfully.", StringComparison.OrdinalIgnoreCase)
			|| status.Equals("Trim finished successfully.", StringComparison.OrdinalIgnoreCase);
	}

	private void RefreshConfirmActionVisibility()
	{
		var onConfirm = WizardStepIndex == 1;
		ShowConfirmStartOver = onConfirm && IsRunComplete && !Trim.CanStop;
		ShowConfirmRunActions = onConfirm && !IsRunComplete && !Trim.CanStop;
	}

	private void RefreshHasInputVideo() =>
		HasInputVideo = !string.IsNullOrWhiteSpace(Trim.InputPath) && File.Exists(Trim.InputPath);

	private void RefreshSourceVideoPath() =>
		SourceVideoPath = Trim.InputPath?.Trim() ?? "";

	private void RefreshRangeSummary()
	{
		RangeCount = Trim.TrimRanges.Count;
		if (RangeCount == 0)
		{
			RangesSummary = "No ranges yet.";
			return;
		}

		RangesSummary = string.Join(Environment.NewLine, Trim.TrimRanges);
	}

	private void RefreshNavigation()
	{
		CanGoNext = WizardStepIndex == 0 && Trim.CanTrim && !Trim.CanStop && !IsRunComplete;
		CanGoPrevious = WizardStepIndex > 0 && !Trim.CanStop && !IsRunComplete;
		CanRestart = !Trim.CanStop
			&& ((WizardStepIndex == 0 && (HasInputVideo || RangeCount > 0))
				|| (WizardStepIndex == 1 && IsRunComplete));
		RefreshConfirmActionVisibility();
	}
}
