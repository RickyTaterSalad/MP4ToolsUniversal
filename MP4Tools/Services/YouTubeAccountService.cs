using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Services;
using Google.Apis.Upload;
using Google.Apis.Util.Store;
using Google.Apis.YouTube.v3;
using Google.Apis.YouTube.v3.Data;

namespace MP4Tools.Services;

public sealed class YouTubeUploadResult
{
	public bool Success { get; init; }
	public string VideoId { get; init; }
	public string ErrorMessage { get; init; }
}

public static class YouTubeAccountService
{
	private static readonly string[] Scopes =
	{
		YouTubeService.Scope.YoutubeUpload,
		YouTubeService.Scope.YoutubeReadonly,
	};

	public static async Task<YouTubeAccountSettings> AddAccountAsync(
		string displayNameHint = null,
		CancellationToken ct = default,
		Action<string> log = null)
	{
		var secretsPath = YouTubeSettingsRuntime.ClientSecretsPath;
		if (string.IsNullOrWhiteSpace(secretsPath) || !File.Exists(secretsPath))
			throw new FileNotFoundException(
				$"YouTube client secrets file not found: {secretsPath}",
				secretsPath);

		var accountId = Guid.NewGuid().ToString("N");
		Directory.CreateDirectory(YouTubeSettingsRuntime.TokenStoreDirectory);

		log?.Invoke("Opening browser to authorize a YouTube channel…");
		log?.Invoke("If this Google login has multiple channels, pick the channel you want for this slot.");

		UserCredential credential;
		try
		{
			credential = await AuthorizeAsync(accountId, ct).ConfigureAwait(false);
			TightenTokenStorePermissions();
		}
		catch
		{
			await RemoveAccountAsync(accountId, ct).ConfigureAwait(false);
			throw;
		}

		using var youtube = CreateService(credential);

		Google.Apis.YouTube.v3.Data.Channel channel;
		try
		{
			channel = await FetchMineChannelAsync(youtube, ct).ConfigureAwait(false);
		}
		catch
		{
			await RemoveAccountAsync(accountId, ct).ConfigureAwait(false);
			throw;
		}
		var channelTitle = channel?.Snippet?.Title?.Trim() ?? "";
		var channelId = channel?.Id?.Trim() ?? "";
		var displayName = string.IsNullOrWhiteSpace(displayNameHint)
			? (string.IsNullOrWhiteSpace(channelTitle) ? $"YouTube {accountId[..8]}" : channelTitle)
			: displayNameHint.Trim();

		log?.Invoke(
			string.IsNullOrWhiteSpace(channelTitle)
				? $"Authorized YouTube account slot '{displayName}'."
				: $"Authorized YouTube channel '{channelTitle}' as '{displayName}'.");

		return new YouTubeAccountSettings
		{
			Id = accountId,
			DisplayName = displayName,
			ChannelId = channelId,
			ChannelTitle = channelTitle,
		};
	}

	public static async Task RemoveAccountAsync(string accountId, CancellationToken ct = default)
	{
		if (string.IsNullOrWhiteSpace(accountId))
			return;

		try
		{
			var store = new FileDataStore(YouTubeSettingsRuntime.TokenStoreDirectory, fullPath: true);
			await store.DeleteAsync<TokenResponse>(accountId).ConfigureAwait(false);
		}
		catch
		{
			// Token may already be gone; still remove from settings.
		}

		await Task.CompletedTask.ConfigureAwait(false);
	}

	/// <param name="progress">
	/// Optional callback with (bytesSent, totalBytes) as the resumable upload advances.
	/// </param>
	public static async Task<YouTubeUploadResult> UploadAsync(
		string accountId,
		string videoPath,
		string title,
		string description,
		string privacyStatus = "private",
		CancellationToken ct = default,
		Action<string> log = null,
		Action<long, long> progress = null,
		bool madeForKids = false)
	{
		if (string.IsNullOrWhiteSpace(accountId))
			return new YouTubeUploadResult { Success = false, ErrorMessage = "No YouTube account selected." };
		if (string.IsNullOrWhiteSpace(videoPath) || !File.Exists(videoPath))
			return new YouTubeUploadResult { Success = false, ErrorMessage = $"Video file not found: {videoPath}" };

		try
		{
			var credential = await AuthorizeAsync(accountId, ct).ConfigureAwait(false);
			using var youtube = CreateService(credential);

			var video = new Video
			{
				Snippet = new VideoSnippet
				{
					Title = string.IsNullOrWhiteSpace(title) ? Path.GetFileNameWithoutExtension(videoPath) : title.Trim(),
					Description = description ?? "",
					CategoryId = "17", // Sports
				},
				Status = new VideoStatus
				{
					PrivacyStatus = string.IsNullOrWhiteSpace(privacyStatus) ? "private" : privacyStatus.Trim(),
					SelfDeclaredMadeForKids = madeForKids,
				},
			};

			await using var fileStream = File.OpenRead(videoPath);
			var totalBytes = fileStream.Length;
			progress?.Invoke(0, totalBytes);

			var insert = youtube.Videos.Insert(video, "snippet,status", fileStream, "video/*");
			long lastLoggedBytes = -1;
			insert.ProgressChanged += uploadProgress =>
			{
				if (uploadProgress.Status == UploadStatus.Uploading)
				{
					var sent = uploadProgress.BytesSent;
					progress?.Invoke(sent, totalBytes);
					// Keep the app log readable — roughly every 8 MiB or at completion.
					if (lastLoggedBytes < 0 || sent - lastLoggedBytes >= 8L * 1024 * 1024 || sent >= totalBytes)
					{
						lastLoggedBytes = sent;
						log?.Invoke(
							$"YouTube upload: {FormatByteSize(sent)} / {FormatByteSize(totalBytes)}" +
							$" ({FormatPercent(sent, totalBytes)})");
					}
				}
				else if (uploadProgress.Status == UploadStatus.Failed)
				{
					log?.Invoke($"YouTube upload failed: {uploadProgress.Exception?.Message}");
				}
			};

			var status = await insert.UploadAsync(ct).ConfigureAwait(false);
			if (status.Status == UploadStatus.Failed)
			{
				return new YouTubeUploadResult
				{
					Success = false,
					ErrorMessage = status.Exception?.Message ?? "Upload failed.",
				};
			}

			progress?.Invoke(totalBytes, totalBytes);

			var videoId = insert.ResponseBody?.Id;
			if (string.IsNullOrWhiteSpace(videoId))
			{
				return new YouTubeUploadResult
				{
					Success = false,
					ErrorMessage = "Upload finished but YouTube did not return a video id.",
				};
			}

			log?.Invoke($"YouTube upload complete: https://youtu.be/{videoId}");
			return new YouTubeUploadResult { Success = true, VideoId = videoId };
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex)
		{
			log?.Invoke($"YouTube upload error: {ex.Message}");
			return new YouTubeUploadResult { Success = false, ErrorMessage = ex.Message };
		}
	}

	public static string FormatByteSize(long bytes)
	{
		if (bytes < 1024)
			return $"{bytes} B";
		double value = bytes;
		string[] units = ["KB", "MB", "GB", "TB"];
		foreach (var unit in units)
		{
			value /= 1024.0;
			if (value < 1024.0 || unit == units[^1])
				return $"{value:0.0} {unit}";
		}

		return $"{bytes} B";
	}

	public static string FormatPercent(long sent, long total)
	{
		if (total <= 0)
			return "0%";
		var pct = 100.0 * Math.Clamp((double)sent / total, 0, 1);
		return $"{pct:0.0}%";
	}

	private static async Task<UserCredential> AuthorizeAsync(string accountId, CancellationToken ct)
	{
		var secretsPath = YouTubeSettingsRuntime.ClientSecretsPath;
		if (string.IsNullOrWhiteSpace(secretsPath) || !File.Exists(secretsPath))
			throw new FileNotFoundException(
				$"YouTube client secrets file not found: {secretsPath}",
				secretsPath);

		Directory.CreateDirectory(YouTubeSettingsRuntime.TokenStoreDirectory);
		AppSettingsStore.RestrictOwnerOnly(YouTubeSettingsRuntime.TokenStoreDirectory, directory: true);
		if (File.Exists(secretsPath))
			AppSettingsStore.RestrictOwnerOnly(secretsPath);
		await using var stream = File.OpenRead(secretsPath);
		var secrets = await GoogleClientSecrets.FromStreamAsync(stream, ct).ConfigureAwait(false);
		return await GoogleWebAuthorizationBroker.AuthorizeAsync(
			secrets.Secrets,
			Scopes,
			accountId,
			ct,
			new FileDataStore(YouTubeSettingsRuntime.TokenStoreDirectory, fullPath: true)).ConfigureAwait(false);
	}

	private static void TightenTokenStorePermissions()
	{
		try
		{
			var dir = YouTubeSettingsRuntime.TokenStoreDirectory;
			if (!Directory.Exists(dir))
				return;
			AppSettingsStore.RestrictOwnerOnly(dir, directory: true);
			foreach (var file in Directory.GetFiles(dir))
				AppSettingsStore.RestrictOwnerOnly(file);
		}
		catch
		{
			// ignored
		}
	}

	private static YouTubeService CreateService(UserCredential credential) =>
		new(new BaseClientService.Initializer
		{
			HttpClientInitializer = credential,
			ApplicationName = Assembly.GetExecutingAssembly().GetName().Name ?? "MP4Tools",
		});

	private static async Task<Channel> FetchMineChannelAsync(YouTubeService youtube, CancellationToken ct)
	{
		var request = youtube.Channels.List("snippet");
		request.Mine = true;
		var response = await request.ExecuteAsync(ct).ConfigureAwait(false);
		return response.Items?.FirstOrDefault();
	}
}
