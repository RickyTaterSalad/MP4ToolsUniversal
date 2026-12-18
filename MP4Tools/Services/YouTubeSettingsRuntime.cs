using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MP4Tools.Services;

public static class YouTubeSettingsRuntime
{
	public static string DefaultClientSecretsPath =>
		Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
			"MP4Tools",
			"youtube-client-secrets.json");

	public static string ClientSecretsPath { get; private set; } = DefaultClientSecretsPath;

	public static IReadOnlyList<YouTubeAccountSettings> Accounts { get; private set; } =
		Array.Empty<YouTubeAccountSettings>();

	public static string TokenStoreDirectory =>
		Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
			"MP4Tools",
			"youtube-oauth");

	public static void Apply(AppUserSettings settings)
	{
		var path = settings?.YouTubeClientSecretsPath?.Trim() ?? "";
		ClientSecretsPath = string.IsNullOrWhiteSpace(path) ? DefaultClientSecretsPath : path;

		Accounts = (settings?.YouTubeAccounts ?? new List<YouTubeAccountSettings>())
			.Where(a => a != null && !string.IsNullOrWhiteSpace(a.Id))
			.Select(a => new YouTubeAccountSettings
			{
				Id = a.Id.Trim(),
				DisplayName = string.IsNullOrWhiteSpace(a.DisplayName) ? a.ChannelTitle ?? a.Id : a.DisplayName.Trim(),
				ChannelId = a.ChannelId?.Trim() ?? "",
				ChannelTitle = a.ChannelTitle?.Trim() ?? "",
			})
			.ToList();
	}
}
