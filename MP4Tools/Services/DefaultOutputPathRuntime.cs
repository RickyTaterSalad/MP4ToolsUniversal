using System;
using System.IO;

namespace MP4Tools.Services;

/// <summary>Resolved default folder for Combine output filenames and Trim export folders.</summary>
public static class DefaultOutputPathRuntime
{
	public static string BuiltinFallbackDirectory
	{
		get
		{
			var videos = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
			if (!string.IsNullOrWhiteSpace(videos))
				return Path.Combine(videos, "MP4Tools");
			var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
			return string.IsNullOrWhiteSpace(home) ? Path.Combine(Path.GetTempPath(), "MP4Tools") : Path.Combine(home, "MP4Tools");
		}
	}

	public static string Directory { get; private set; } = BuiltinFallbackDirectory;

	public static void Apply(AppUserSettings settings)
	{
		var raw = settings?.DefaultOutputDirectory?.Trim();
		Directory = string.IsNullOrEmpty(raw) ? BuiltinFallbackDirectory : raw;
	}
}
