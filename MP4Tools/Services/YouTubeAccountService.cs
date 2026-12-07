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

		var credential = await AuthorizeAsync(accountId, ct).ConfigureAwait(false);
		using var youtube = CreateService(credential);

		var channel = await FetchMineChannelAsync(youtube, ct).ConfigureAwait(false);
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

	public static async Task<YouTubeUploadResult> UploadAsync(
		string accountId,
		string videoPath,
		string title,
		string description,
		string privacyStatus = "unlisted",
		CancellationToken ct = default,
		Action<string> log = null)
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
					PrivacyStatus = string.IsNullOrWhiteSpace(privacyStatus) ? "unlisted" : privacyStatus.Trim(),
					SelfDeclaredMadeForKids = false,
				},
			};

			await using var fileStream = File.OpenRead(videoPath);
			var insert = youtube.Videos.Insert(video, "snippet,status", fileStream, "video/*");
			insert.ProgressChanged += progress =>
			{
				if (progress.Status == UploadStatus.Uploading)
					log?.Invoke($"YouTube upload: {progress.BytesSent:N0} bytes sent…");
				else if (progress.Status == UploadStatus.Failed)
					log?.Invoke($"YouTube upload failed: {progress.Exception?.Message}");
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

	private static async Task<UserCredential> AuthorizeAsync(string accountId, CancellationToken ct)
	{
		var secretsPath = YouTubeSettingsRuntime.ClientSecretsPath;
		if (string.IsNullOrWhiteSpace(secretsPath) || !File.Exists(secretsPath))
			throw new FileNotFoundException(
				$"YouTube client secrets file not found: {secretsPath}",
				secretsPath);

		Directory.CreateDirectory(YouTubeSettingsRuntime.TokenStoreDirectory);
		await using var stream = File.OpenRead(secretsPath);
		var secrets = await GoogleClientSecrets.FromStreamAsync(stream, ct).ConfigureAwait(false);
		return await GoogleWebAuthorizationBroker.AuthorizeAsync(
			secrets.Secrets,
			Scopes,
			accountId,
			ct,
			new FileDataStore(YouTubeSettingsRuntime.TokenStoreDirectory, fullPath: true)).ConfigureAwait(false);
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
