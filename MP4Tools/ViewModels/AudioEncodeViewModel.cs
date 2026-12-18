using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MP4Tools.Services;
using MP4ToolsLib;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MP4Tools.ViewModels;

public sealed record AudioTargetOption(DaVinciAudioTarget Target, string Display);

public partial class AudioEncodeViewModel : MP4ViewModelBase
{
	protected override LogOperationSource OperationLogSource => LogOperationSource.AudioEncode;

	public static IReadOnlyList<AudioTargetOption> AudioTargetOptions { get; } =
	[
		new(DaVinciAudioTarget.OpusMp4, DaVinciAudioRemux.DisplayName(DaVinciAudioTarget.OpusMp4)),
		new(DaVinciAudioTarget.PcmMov, DaVinciAudioRemux.DisplayName(DaVinciAudioTarget.PcmMov)),
	];

	[ObservableProperty]
	private AudioTargetOption _selectedAudioTargetOption = AudioTargetOptions[0];

	public DaVinciAudioTarget SelectedAudioTarget =>
		SelectedAudioTargetOption?.Target ?? DaVinciAudioTarget.OpusMp4;

	[ObservableProperty]
	private string _outputPath = string.Empty;

	[ObservableProperty]
	private string _operationStatus = string.Empty;

	[ObservableProperty]
	private double _progress;

	[ObservableProperty]
	private bool _showProgress;

	[ObservableProperty]
	private bool _skipCompatibleAudio = true;

	[ObservableProperty]
	private bool _canEncode;

	[ObservableProperty]
	private string _inputSummary = string.Empty;

	private double _progressWorkTotal = 1;
	private double _progressWorkDone;
	private double _progressStageSeconds = 1;
	private double _lastProgressReported = -1;

	public AsyncRelayCommand EncodeCommand { get; }

	public AudioEncodeViewModel()
	{
		EncodeCommand = new AsyncRelayCommand(EncodeAsync, () => CanEncode);
		PropertyChanged += (_, e) =>
		{
			if (e.PropertyName is nameof(CanEncode))
				EncodeCommand.NotifyCanExecuteChanged();
		};
		UpdateSuggestedOutputPath();
	}

	partial void OnSelectedAudioTargetOptionChanged(AudioTargetOption value)
	{
		UpdateSuggestedOutputPath();
		RefreshCanEncode();
	}

	partial void OnOutputPathChanged(string value) => RefreshCanEncode();

	partial void OnSkipCompatibleAudioChanged(bool value) => RefreshCanEncode();

	protected override void OnSettingsApplied()
	{
		base.OnSettingsApplied();
		UpdateSuggestedOutputPath();
	}

	protected override Task Clear()
	{
		OperationStatus = string.Empty;
		InputSummary = string.Empty;
		Progress = 0;
		ShowProgress = false;
		UpdateSuggestedOutputPath();
		return base.Clear();
	}

	protected override void OnInputPathSet()
	{
		base.OnInputPathSet();
		CanClear = !string.IsNullOrWhiteSpace(InputPath);
		UpdateInputSummary();
		UpdateSuggestedOutputPath();
		RefreshCanEncode();
		_ = ReadInputVideoBitDepthAsync();
	}

	public bool AcceptDroppedPath(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
			return false;

		if (Directory.Exists(path) || DaVinciAudioRemux.IsSupportedVideoFile(path))
		{
			InputPath = path;
			return true;
		}

		return false;
	}

	private void UpdateInputSummary()
	{
		var files = DaVinciAudioRemux.CollectInputVideos(InputPath);
		if (files.Count == 0)
		{
			InputSummary = string.IsNullOrWhiteSpace(InputPath)
				? string.Empty
				: "No supported videos found (.mp4 / .mov / .mkv / .m4v).";
			return;
		}

		InputSummary = files.Count == 1
			? $"1 video: {Path.GetFileName(files[0])}"
			: $"{files.Count} videos in folder";
	}

	private void UpdateSuggestedOutputPath()
	{
		OutputPath = DaVinciAudioRemux.GetAudioRemuxDirectory(DefaultOutputPathRuntime.Directory);
	}

	private void RefreshCanEncode()
	{
		var files = DaVinciAudioRemux.CollectInputVideos(InputPath);
		CanEncode = files.Count > 0 && !string.IsNullOrWhiteSpace(OutputPath);
	}

	private void ReportStatus(string message)
	{
		var m = message ?? string.Empty;
		if (Dispatcher.UIThread.CheckAccess())
			OperationStatus = m;
		else
			Dispatcher.UIThread.Post(() => OperationStatus = m);
	}

	private void SetProgress(double value01)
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

	private void BeginProgress()
	{
		_progressWorkTotal = 1;
		_progressWorkDone = 0;
		_progressStageSeconds = 1;
		_lastProgressReported = -1;
		void Show()
		{
			Progress = 0;
			ShowProgress = true;
		}
		if (Dispatcher.UIThread.CheckAccess())
			Show();
		else
			Dispatcher.UIThread.Post(Show);
	}

	private void FinishProgress()
	{
		_lastProgressReported = -1;
		SetProgress(1);
	}

	private void HideProgress()
	{
		void Hide()
		{
			ShowProgress = false;
		}
		if (Dispatcher.UIThread.CheckAccess())
			Hide();
		else
			Dispatcher.UIThread.Post(Hide);
	}

	private void PublishProgressUnits(double unitsDone)
	{
		SetProgress(unitsDone / Math.Max(_progressWorkTotal, 0.01));
	}

	private void BeginProgressStage(double durationSeconds)
	{
		_progressStageSeconds = Math.Max(durationSeconds, 0.01);
	}

	private void CompleteProgressStage()
	{
		_progressWorkDone += _progressStageSeconds;
		_progressStageSeconds = 0.01;
		PublishProgressUnits(_progressWorkDone);
	}

	private void ReportProgressFromFfmpegLine(string line)
	{
		if (!FfmpegProgressParser.TryParseTimeSeconds(line, out var mediaSeconds))
			return;
		var frac = Math.Clamp(mediaSeconds / _progressStageSeconds, 0, 1);
		PublishProgressUnits(_progressWorkDone + frac * _progressStageSeconds);
	}

	private static async Task<double> ProbeDurationSecondsAsync(string path, System.Threading.CancellationToken ct)
	{
		try
		{
			var durStr = await FFMpegUtils.Instance.GetFileDurationAsync(path, ct, Logger.Log).ConfigureAwait(false);
			if (string.IsNullOrWhiteSpace(durStr))
				return 1;
			if (TimeSpan.TryParse(durStr, CultureInfo.InvariantCulture, out var ts))
				return Math.Max(ts.TotalSeconds, 0.01);
			if (double.TryParse(durStr, NumberStyles.Float, CultureInfo.InvariantCulture, out var secs))
				return Math.Max(secs, 0.01);
		}
		catch
		{
			// ignore — fall through
		}
		return 1;
	}

	private async Task EncodeAsync()
	{
		var inputs = DaVinciAudioRemux.CollectInputVideos(InputPath).ToList();
		if (inputs.Count == 0)
		{
			ReportStatus("No input videos.");
			return;
		}

		if (string.IsNullOrWhiteSpace(OutputPath))
		{
			ReportStatus("Set an output path.");
			return;
		}

		var ct = BeginFfmpegOperation();
		var done = 0;
		var skipped = 0;
		var failed = 0;

		BeginProgress();
		Logger.Log($"Audio Encode starting: {inputs.Count} file(s) → {OutputPath} ({DaVinciAudioRemux.DisplayName(SelectedAudioTarget)})");
		ReportStatus("Starting audio remux…");

		try
		{
			CanClear = false;

			ReportStatus("Measuring clip durations…");
			var durations = new double[inputs.Count];
			var totalDuration = 0.0;
			for (var i = 0; i < inputs.Count; i++)
			{
				ct.ThrowIfCancellationRequested();
				durations[i] = await ProbeDurationSecondsAsync(inputs[i], ct).ConfigureAwait(false);
				totalDuration += durations[i];
			}
			_progressWorkTotal = Math.Max(totalDuration, 0.01);
			_progressWorkDone = 0;

			for (var i = 0; i < inputs.Count; i++)
			{
				ct.ThrowIfCancellationRequested();
				var input = inputs[i];
				var label = Path.GetFileName(input);
				var stageSeconds = durations[i];
				ReportStatus($"[{i + 1}/{inputs.Count}] Probing {label}…");
				Logger.Log($"[{i + 1}/{inputs.Count}] {label}");

				string audioCodec = string.Empty;
				try
				{
					var (_, audio) = await FFMpegUtils.Instance
						.ProbeMediaInfoAsync(input, ct, Logger.Log)
						.ConfigureAwait(false);
					audioCodec = audio?.CodecName?.Trim() ?? string.Empty;
					if (!string.IsNullOrEmpty(audioCodec))
						Logger.Log($"Audio codec: {audioCodec}");
				}
				catch (Exception ex) when (ex is not OperationCanceledException)
				{
					Logger.Log($"Probe failed for {label}: {ex.Message}");
				}

				if (SkipCompatibleAudio
					&& DaVinciAudioRemux.IsAudioAlreadyCompatible(audioCodec, SelectedAudioTarget))
				{
					skipped++;
					Logger.Log($"Skip {label}: audio already {audioCodec}");
					ReportStatus($"[{i + 1}/{inputs.Count}] Skipped {label} (audio already {audioCodec})");
					_progressWorkDone += stageSeconds;
					PublishProgressUnits(_progressWorkDone);
					continue;
				}

				var outputFolder = string.IsNullOrWhiteSpace(OutputPath)
					? DaVinciAudioRemux.GetAudioRemuxDirectory(DefaultOutputPathRuntime.Directory)
					: OutputPath;
				var output = FFMpegUtils.Instance.CleanupPath(
					DaVinciAudioRemux.ResolveOutputFilePath(input, outputFolder, SelectedAudioTarget));
				if (File.Exists(output))
				{
					failed++;
					Logger.Log($"Skip {label}: output already exists: {output}");
					continue;
				}

				BeginProgressStage(stageSeconds);
				ReportStatus($"[{i + 1}/{inputs.Count}] Remuxing {label} → {Path.GetFileName(output)}…");
				try
				{
					await DaVinciAudioRemux
						.RemuxFileAsync(
							input,
							output,
							SelectedAudioTarget,
							ct,
							Logger.Log,
							ReportProgressFromFfmpegLine)
						.ConfigureAwait(false);
					done++;
					Logger.Log($"Wrote {output}");
					CompleteProgressStage();
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception ex)
				{
					failed++;
					Logger.Log($"Failed {label}: {ex.Message}");
					ReportStatus($"[{i + 1}/{inputs.Count}] Failed {label}: {ex.Message}");
					_progressWorkDone += stageSeconds;
					PublishProgressUnits(_progressWorkDone);
				}
			}

			FinishProgress();
			var summary = failed == 0
				? $"Done. Encoded {done}, skipped {skipped}."
				: $"Finished with errors. Encoded {done}, skipped {skipped}, failed {failed}.";
			ReportStatus(summary);
			Logger.Log(summary);
		}
		catch (OperationCanceledException)
		{
			ReportStatus("Stopped.");
			Logger.Log("Audio Encode cancelled.");
		}
		catch (Exception ex)
		{
			ReportStatus($"Error: {ex.Message}");
			Logger.Log($"Audio Encode error: {ex}");
		}
		finally
		{
			EndFfmpegOperation();
			CanClear = !string.IsNullOrWhiteSpace(InputPath);
			RefreshCanEncode();
			HideProgress();
		}
	}
}
