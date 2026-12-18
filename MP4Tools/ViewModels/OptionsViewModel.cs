using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MP4Tools.Services;
using MP4ToolsLib;

namespace MP4Tools.ViewModels;

public partial class OptionsViewModel : ViewModelBase
{
	private bool _suppressAutoSave;
	private CancellationTokenSource _persistCts;

	public OptionsViewModel(AppUserSettings settings)
	{
		ApplyFrom(settings);
		AppSettingsStore.SettingsChanged += OnSettingsChanged;
	}

	private void OnSettingsChanged(object sender, EventArgs e) => ApplyFrom(AppSettingsStore.Current);

	private void ApplyFrom(AppUserSettings loaded)
	{
		_suppressAutoSave = true;
		try
		{
			loaded ??= new AppUserSettings();
			TempDirectory = loaded.TempDirectory ?? "";
			RetainTemporaryFiles = loaded.RetainTemporaryFiles;
			DefaultOutputDirectory = loaded.DefaultOutputDirectory ?? "";
			OpenOutputFolderOnComplete = loaded.OpenOutputFolderOnComplete;
			WarnOnInsufficientDiskSpace = loaded.WarnOnInsufficientDiskSpace;
			DeleteTrimSegmentsAfterTrimAndCombine = loaded.DeleteTrimSegmentsAfterTrimAndCombine ?? true;
			UseResolveSafeEncoding = loaded.UseResolveSafeEncoding;
			BaseballLoggerServerUrl = BaseballLoggerSettingsRuntime.IsEnabled
				? loaded.BaseballLoggerServerUrl ?? ""
				: "";
			BaseballLoggerApiKey = BaseballLoggerSettingsRuntime.IsEnabled
				? loaded.BaseballLoggerApiKey ?? ""
				: "";
			OpenRouterApiKey = loaded.OpenRouterApiKey ?? "";
			OpenRouterModel = loaded.OpenRouterModel ?? "";
			var lrfInterval = loaded.LrfInningSampleIntervalSeconds;
			if (double.IsNaN(lrfInterval) || double.IsInfinity(lrfInterval) || lrfInterval <= 0)
				lrfInterval = 3;
			LrfInningSampleIntervalSeconds = Math.Clamp(lrfInterval, 0.5, 30);
			SaveInningDetectionArtifacts = loaded.SaveInningDetectionArtifacts ?? false;
			var ytPath = loaded.YouTubeClientSecretsPath?.Trim() ?? "";
			YouTubeClientSecretsPath = string.IsNullOrWhiteSpace(ytPath)
				? YouTubeSettingsRuntime.DefaultClientSecretsPath
				: ytPath;
			RefreshYouTubeAccounts(loaded);
		}
		finally
		{
			_suppressAutoSave = false;
		}
	}

	private void RefreshYouTubeAccounts(AppUserSettings loaded)
	{
		var keepId = SelectedYouTubeAccount?.Id;
		YouTubeAccounts.Clear();
		foreach (var account in loaded?.YouTubeAccounts ?? Enumerable.Empty<YouTubeAccountSettings>())
		{
			if (account == null || string.IsNullOrWhiteSpace(account.Id))
				continue;
			YouTubeAccounts.Add(new YouTubeAccountSettings
			{
				Id = account.Id,
				DisplayName = account.DisplayName ?? "",
				ChannelId = account.ChannelId ?? "",
				ChannelTitle = account.ChannelTitle ?? "",
			});
		}

		SelectedYouTubeAccount = YouTubeAccounts.FirstOrDefault(a => a.Id == keepId)
			?? YouTubeAccounts.FirstOrDefault();
	}

	[ObservableProperty]
	private string _tempDirectory = "";

	[ObservableProperty]
	private string _defaultOutputDirectory = "";

	[ObservableProperty]
	private bool _retainTemporaryFiles;

	[ObservableProperty]
	private bool _openOutputFolderOnComplete;

	[ObservableProperty]
	private bool _warnOnInsufficientDiskSpace = true;

	[ObservableProperty]
	private bool _deleteTrimSegmentsAfterTrimAndCombine = true;

	[ObservableProperty]
	private bool _useResolveSafeEncoding = true;

	[ObservableProperty]
	private string _baseballLoggerServerUrl = "";

	[ObservableProperty]
	private string _baseballLoggerApiKey = "";

	[ObservableProperty]
	private string _openRouterApiKey = "";

	[ObservableProperty]
	private string _openRouterModel = "";

	[ObservableProperty]
	private double _lrfInningSampleIntervalSeconds = 3;

	[ObservableProperty]
	private bool _saveInningDetectionArtifacts = true;

	[ObservableProperty]
	private string _youTubeClientSecretsPath = YouTubeSettingsRuntime.DefaultClientSecretsPath;

	public ObservableCollection<YouTubeAccountSettings> YouTubeAccounts { get; } = new();

	[ObservableProperty]
	private YouTubeAccountSettings _selectedYouTubeAccount;

	[ObservableProperty]
	private string _youTubeAccountStatus = "";

	[ObservableProperty]
	private bool _isYouTubeBusy;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(ApiKeyPasswordChar))]
	private bool _isApiKeyVisible;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(OpenRouterApiKeyPasswordChar))]
	private bool _isOpenRouterApiKeyVisible;

	/// <summary>Mask character when hidden; null char clears password masking.</summary>
	public char ApiKeyPasswordChar => IsApiKeyVisible ? '\0' : '*';

	public char OpenRouterApiKeyPasswordChar => IsOpenRouterApiKeyVisible ? '\0' : '*';

	public string SettingsFilePathDisplay => AppSettingsStore.SettingsFilePath;

	partial void OnTempDirectoryChanged(string value) => SchedulePersist();
	partial void OnDefaultOutputDirectoryChanged(string value) => SchedulePersist();
	partial void OnRetainTemporaryFilesChanged(bool value) => PersistNow();
	partial void OnOpenOutputFolderOnCompleteChanged(bool value) => PersistNow();
	partial void OnWarnOnInsufficientDiskSpaceChanged(bool value) => PersistNow();
	partial void OnDeleteTrimSegmentsAfterTrimAndCombineChanged(bool value) => PersistNow();
	partial void OnUseResolveSafeEncodingChanged(bool value) => PersistNow();
	partial void OnBaseballLoggerServerUrlChanged(string value) => SchedulePersist();
	partial void OnBaseballLoggerApiKeyChanged(string value) => SchedulePersist();
	partial void OnOpenRouterApiKeyChanged(string value) => SchedulePersist();
	partial void OnOpenRouterModelChanged(string value) => SchedulePersist();
	partial void OnLrfInningSampleIntervalSecondsChanged(double value) => PersistNow();
	partial void OnSaveInningDetectionArtifactsChanged(bool value) => PersistNow();
	partial void OnYouTubeClientSecretsPathChanged(string value) => SchedulePersist();

	public void FlushPendingSettings()
	{
		PersistNow();
	}

	private void PersistNow()
	{
		_persistCts?.Cancel();
		_persistCts = null;
		PersistSettings();
	}

	private async void SchedulePersist()
	{
		if (_suppressAutoSave)
			return;

		_persistCts?.Cancel();
		var cts = new CancellationTokenSource();
		_persistCts = cts;
		try
		{
			await Task.Delay(400, cts.Token).ConfigureAwait(true);
			PersistSettings();
		}
		catch (OperationCanceledException)
		{
			// superseded by a newer change
		}
		catch (Exception ex)
		{
			MP4Tools.Logger.Log($"Settings save failed: {ex.Message}");
		}
		finally
		{
			if (ReferenceEquals(_persistCts, cts))
				_persistCts = null;
			cts.Dispose();
		}
	}

	private void PersistSettings()
	{
		if (_suppressAutoSave)
			return;

		try
		{
			var trimmed = TempDirectory?.Trim() ?? "";
			if (!string.IsNullOrEmpty(trimmed) && Path.IsPathRooted(trimmed))
				Directory.CreateDirectory(trimmed);

			var outTrimmed = DefaultOutputDirectory?.Trim() ?? "";
			if (!string.IsNullOrEmpty(outTrimmed) && Path.IsPathRooted(outTrimmed))
				Directory.CreateDirectory(outTrimmed);

			var lrfInterval = LrfInningSampleIntervalSeconds;
			if (double.IsNaN(lrfInterval) || double.IsInfinity(lrfInterval) || lrfInterval <= 0)
				lrfInterval = 3;
			lrfInterval = Math.Clamp(lrfInterval, 0.5, 30);

			var ytPath = YouTubeClientSecretsPath?.Trim() ?? "";
			if (string.IsNullOrWhiteSpace(ytPath))
				ytPath = YouTubeSettingsRuntime.DefaultClientSecretsPath;

			var s = new AppUserSettings
			{
				TempDirectory = trimmed,
				RetainTemporaryFiles = RetainTemporaryFiles,
				DefaultOutputDirectory = outTrimmed,
				OpenOutputFolderOnComplete = OpenOutputFolderOnComplete,
				WarnOnInsufficientDiskSpace = WarnOnInsufficientDiskSpace,
				DeleteTrimSegmentsAfterTrimAndCombine = DeleteTrimSegmentsAfterTrimAndCombine,
				UseResolveSafeEncoding = UseResolveSafeEncoding,
				BaseballLoggerServerUrl = BaseballLoggerSettingsRuntime.IsEnabled
					? BaseballLoggerServerUrl?.Trim() ?? ""
					: AppSettingsStore.Current?.BaseballLoggerServerUrl ?? "",
				BaseballLoggerApiKey = BaseballLoggerSettingsRuntime.IsEnabled
					? BaseballLoggerApiKey?.Trim() ?? ""
					: AppSettingsStore.Current?.BaseballLoggerApiKey ?? "",
				OpenRouterApiKey = OpenRouterApiKey?.Trim() ?? "",
				OpenRouterModel = OpenRouterModel?.Trim() ?? "",
				LrfInningSampleIntervalSeconds = lrfInterval,
				SaveInningDetectionArtifacts = SaveInningDetectionArtifacts,
				YouTubeClientSecretsPath = ytPath,
				YouTubeAccounts = YouTubeAccounts
					.Where(a => a != null && !string.IsNullOrWhiteSpace(a.Id))
					.Select(a => new YouTubeAccountSettings
					{
						Id = a.Id,
						DisplayName = a.DisplayName ?? "",
						ChannelId = a.ChannelId ?? "",
						ChannelTitle = a.ChannelTitle ?? "",
					})
					.ToList(),
			};
			AppSettingsStore.SaveAndApply(s);
			MP4Tools.Logger.Log($"Settings saved. Temporary files folder: {TempPathHelper.GetTempPath()}");
			MP4Tools.Logger.Log($"Default output folder: {DefaultOutputPathRuntime.Directory}");
			MP4Tools.Logger.Log($"Open output folder on completion: {UiBehaviorSettingsRuntime.OpenOutputFolderOnComplete}");
			MP4Tools.Logger.Log($"Warn on insufficient disk space: {UiBehaviorSettingsRuntime.WarnOnInsufficientDiskSpace}");
			MP4Tools.Logger.Log($"Delete trim segments after Trim And Combine: {UiBehaviorSettingsRuntime.DeleteTrimSegmentsAfterTrimAndCombine}");
			MP4Tools.Logger.Log($"Resolve-safe encoding: {EncodingSettingsRuntime.Current.UseResolveSafeEncoding}");
			MP4Tools.Logger.Log(
				$"LRF inning sample interval: {UiBehaviorSettingsRuntime.LrfInningSampleIntervalSeconds:0.###}s");
			MP4Tools.Logger.Log(
				$"Save inning-detection artifacts: {UiBehaviorSettingsRuntime.SaveInningDetectionArtifacts}");
			if (BaseballLoggerSettingsRuntime.IsEnabled)
			{
				MP4Tools.Logger.Log(
					$"Baseball Logger server: {(string.IsNullOrWhiteSpace(BaseballLoggerSettingsRuntime.ServerUrl) ? "(not set)" : BaseballLoggerSettingsRuntime.ServerUrl)}");
				MP4Tools.Logger.Log(
					$"Baseball Logger API key: {(string.IsNullOrWhiteSpace(BaseballLoggerSettingsRuntime.ApiKey) ? "(not set)" : "(saved)")}");
			}
			MP4Tools.Logger.Log(
				$"OpenRouter API key: {(string.IsNullOrWhiteSpace(OpenRouterSettingsRuntime.ApiKey) ? "(not set)" : "(saved)")}");
			MP4Tools.Logger.Log($"OpenRouter model: {OpenRouterSettingsRuntime.Model}");
			MP4Tools.Logger.Log($"YouTube client secrets: {YouTubeSettingsRuntime.ClientSecretsPath}");
			MP4Tools.Logger.Log($"YouTube accounts: {YouTubeSettingsRuntime.Accounts.Count}");
		}
		catch (Exception ex)
		{
			MP4Tools.Logger.Log($"Could not save settings: {ex.Message}");
		}
	}

	[RelayCommand]
	private async Task BrowseDefaultOutputFolderAsync()
	{
		if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime { MainWindow: { } window })
			return;

		var result = await window.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
		{
			Title = "Default folder for combine output and trim exports",
			AllowMultiple = false,
		}).ConfigureAwait(true);

		if (result.Count == 0)
			return;

		foreach (var folder in result)
		{
			var path = folder.TryGetLocalPath();
			if (!string.IsNullOrWhiteSpace(path))
			{
				DefaultOutputDirectory = path;
				break;
			}
		}
	}

	[RelayCommand]
	private void ClearDefaultOutputFolderPath()
	{
		DefaultOutputDirectory = "";
	}

	[RelayCommand]
	private async Task BrowseTempFolderAsync()
	{
		if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime { MainWindow: { } window })
			return;

		var result = await window.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
		{
			Title = "Folder for temporary media files",
			AllowMultiple = false,
		}).ConfigureAwait(true);

		if (result.Count == 0)
			return;

		foreach (var folder in result)
		{
			var path = folder.TryGetLocalPath();
			if (!string.IsNullOrWhiteSpace(path))
			{
				TempDirectory = path;
				break;
			}
		}
	}

	[RelayCommand]
	private void ToggleApiKeyVisibility()
	{
		IsApiKeyVisible = !IsApiKeyVisible;
	}

	[RelayCommand]
	private void ToggleOpenRouterApiKeyVisibility()
	{
		IsOpenRouterApiKeyVisible = !IsOpenRouterApiKeyVisible;
	}

	[RelayCommand]
	private void ClearTempFolderPath()
	{
		TempDirectory = "";
	}

	[RelayCommand]
	private async Task BrowseYouTubeClientSecretsAsync()
	{
		if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime { MainWindow: { } window })
			return;

		var result = await window.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
		{
			Title = "YouTube OAuth client secrets JSON",
			AllowMultiple = false,
			FileTypeFilter =
			[
				new FilePickerFileType("JSON") { Patterns = ["*.json"] },
				new FilePickerFileType("All files") { Patterns = ["*"] },
			],
		}).ConfigureAwait(true);

		if (result.Count == 0)
			return;

		foreach (var file in result)
		{
			var path = file.TryGetLocalPath();
			if (!string.IsNullOrWhiteSpace(path))
			{
				YouTubeClientSecretsPath = path;
				break;
			}
		}
	}

	[RelayCommand]
	private void ResetYouTubeClientSecretsPath()
	{
		YouTubeClientSecretsPath = YouTubeSettingsRuntime.DefaultClientSecretsPath;
	}

	[RelayCommand(CanExecute = nameof(CanAddYouTubeAccount))]
	private async Task AddYouTubeAccountAsync()
	{
		if (IsYouTubeBusy)
			return;

		IsYouTubeBusy = true;
		YouTubeAccountStatus = "Waiting for Google sign-in in the browser…";
		try
		{
			// Persist secrets path first so Authorize uses the current field value.
			PersistSettings();
			var account = await YouTubeAccountService.AddAccountAsync(
				log: msg =>
				{
					YouTubeAccountStatus = msg;
					MP4Tools.Logger.Log(msg);
				}).ConfigureAwait(true);

			YouTubeAccounts.Add(account);
			SelectedYouTubeAccount = account;
			PersistSettings();
			YouTubeAccountStatus =
				$"Added '{account.DisplayName}'" +
				(string.IsNullOrWhiteSpace(account.ChannelTitle) ? "." : $" ({account.ChannelTitle}).");
		}
		catch (Exception ex)
		{
			YouTubeAccountStatus = $"Could not add YouTube account: {ex.Message}";
			MP4Tools.Logger.Log(YouTubeAccountStatus);
		}
		finally
		{
			IsYouTubeBusy = false;
			AddYouTubeAccountCommand.NotifyCanExecuteChanged();
			RemoveYouTubeAccountCommand.NotifyCanExecuteChanged();
		}
	}

	private bool CanAddYouTubeAccount() => !IsYouTubeBusy;

	[RelayCommand(CanExecute = nameof(CanRemoveYouTubeAccount))]
	private async Task RemoveYouTubeAccountAsync()
	{
		var account = SelectedYouTubeAccount;
		if (account == null || IsYouTubeBusy)
			return;

		IsYouTubeBusy = true;
		try
		{
			await YouTubeAccountService.RemoveAccountAsync(account.Id).ConfigureAwait(true);
			YouTubeAccounts.Remove(account);
			SelectedYouTubeAccount = YouTubeAccounts.FirstOrDefault();
			PersistSettings();
			YouTubeAccountStatus = $"Removed '{account.DisplayName}'.";
			MP4Tools.Logger.Log(YouTubeAccountStatus);
		}
		catch (Exception ex)
		{
			YouTubeAccountStatus = $"Could not remove YouTube account: {ex.Message}";
			MP4Tools.Logger.Log(YouTubeAccountStatus);
		}
		finally
		{
			IsYouTubeBusy = false;
			AddYouTubeAccountCommand.NotifyCanExecuteChanged();
			RemoveYouTubeAccountCommand.NotifyCanExecuteChanged();
		}
	}

	private bool CanRemoveYouTubeAccount() => !IsYouTubeBusy && SelectedYouTubeAccount != null;

	partial void OnIsYouTubeBusyChanged(bool value)
	{
		AddYouTubeAccountCommand.NotifyCanExecuteChanged();
		RemoveYouTubeAccountCommand.NotifyCanExecuteChanged();
	}

	partial void OnSelectedYouTubeAccountChanged(YouTubeAccountSettings value)
	{
		RemoveYouTubeAccountCommand.NotifyCanExecuteChanged();
	}
}
