using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MP4ToolsLib;

namespace MP4Tools.Services;

public sealed class YouTubeAccountSettings
{
	/// <summary>OAuth token slot id (one per channel authorization).</summary>
	public string Id { get; set; } = "";

	/// <summary>Label shown in settings and the upload dropdown.</summary>
	public string DisplayName { get; set; } = "";

	public string ChannelId { get; set; } = "";

	public string ChannelTitle { get; set; } = "";
}

public sealed class AppUserSettings
{
	public string TempDirectory { get; set; } = "";
	public bool RetainTemporaryFiles { get; set; }

	public string DefaultOutputDirectory { get; set; } = "";

	/// <summary>
	/// When enabled, the app opens the output folder in the OS file manager after Combine or Trim completes successfully.
	/// </summary>
	public bool OpenOutputFolderOnComplete { get; set; }

	/// <summary>
	/// When true (default), Combine and Replace Segment estimate peak disk usage (final + temps)
	/// and warn if free space looks insufficient.
	/// </summary>
	public bool WarnOnInsufficientDiskSpace { get; set; } = true;

	/// <summary>
	/// When true (default), successful Trim And Combine removes the intermediate segment clips folder under the export directory.
	/// </summary>
	public bool? DeleteTrimSegmentsAfterTrimAndCombine { get; set; }

	/// <summary>
	/// When true (default), trim uses MPEG-TS roundtrip + Opus (video stream-copy; overlays still full-encode).
	/// When false, use fast stream-copy (may break DaVinci Resolve).
	/// </summary>
	public bool UseResolveSafeEncoding { get; set; } = true;

	/// <summary>
	/// Baseball Logger Server base URL (e.g. https://logger.example.com). Used when uploading a modified recording
	/// with a bare share token; share URLs already include the host.
	/// </summary>
	public string BaseballLoggerServerUrl { get; set; } = "";

	/// <summary>
	/// Baseball Logger Server API key (<c>apikey</c> header). Optional for share-token revision uploads;
	/// required for box-score image upload.
	/// </summary>
	public string BaseballLoggerApiKey { get; set; } = "";

	/// <summary>
	/// OpenRouter API key for vision features (e.g. reading an existing intro title card).
	/// </summary>
	public string OpenRouterApiKey { get; set; } = "";

	/// <summary>
	/// OpenRouter model id for intro vision OCR. Empty uses the built-in default.
	/// </summary>
	public string OpenRouterModel { get; set; } = "";

	/// <summary>
	/// Seconds between analyzed frames when running the inning detector on DJI .LRF proxies
	/// (AI → LRF Inning Detector, or Combine after-encode LRF path). Default 3.
	/// </summary>
	public double LrfInningSampleIntervalSeconds { get; set; } = 3;

	/// <summary>
	/// When true (default), inning detection keeps a named debug package (frames, maps, options,
	/// events, and <c>CURSOR_REFINE.md</c>) under the temp folder for Cursor/model refinement.
	/// Null in older settings files means enabled.
	/// </summary>
	public bool? SaveInningDetectionArtifacts { get; set; }

	/// <summary>
	/// Path to the Google OAuth Desktop client secrets JSON for YouTube Data API uploads.
	/// Empty uses <see cref="YouTubeSettingsRuntime.DefaultClientSecretsPath"/>.
	/// </summary>
	public string YouTubeClientSecretsPath { get; set; } = YouTubeSettingsRuntime.DefaultClientSecretsPath;

	/// <summary>
	/// Authorized YouTube channel slots (one OAuth consent / token set per entry — Option A).
	/// </summary>
	public List<YouTubeAccountSettings> YouTubeAccounts { get; set; } = new();
}

public static class AppSettingsStore
{
	private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

	public static event EventHandler SettingsChanged;

	public static AppUserSettings Current { get; private set; } = new();

	public static string SettingsFilePath =>
		Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MP4Tools", "settings.json");

	public static AppUserSettings LoadFromDisk()
	{
		try
		{
			var path = SettingsFilePath;
			if (File.Exists(path))
			{
				var json = File.ReadAllText(path);
				var loaded = JsonSerializer.Deserialize<AppUserSettings>(json);
				if (loaded != null)
					return loaded;
			}
		}
		catch
		{
			// ignored — fall back to defaults
		}

		return new AppUserSettings();
	}

	public static AppUserSettings LoadAndApply()
	{
		var settings = LoadFromDisk();
		Apply(settings);
		return settings;
	}

	public static void Apply(AppUserSettings settings)
	{
		Current = settings ?? new AppUserSettings();
		TempPathHelper.ApplyConfiguration(Current.TempDirectory, Current.RetainTemporaryFiles);
		EncodingSettingsRuntime.Apply(Current);
		InningDetectionArtifactRuntime.Apply(Current.SaveInningDetectionArtifacts);
		SettingsChanged?.Invoke(null, EventArgs.Empty);
	}

	public static void Save(AppUserSettings settings)
	{
		var dir = Path.GetDirectoryName(SettingsFilePath);
		if (!string.IsNullOrEmpty(dir))
			Directory.CreateDirectory(dir);
		File.WriteAllText(SettingsFilePath, JsonSerializer.Serialize(settings ?? new AppUserSettings(), JsonOptions));
	}

	public static void SaveAndApply(AppUserSettings settings)
	{
		Save(settings);
		Apply(settings);
	}
}
