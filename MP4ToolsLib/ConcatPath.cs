using System;
using System.IO;

namespace MP4ToolsLib;

/// <summary>Escapes paths for ffmpeg concat demuxer lists and the concat: protocol.</summary>
public static class ConcatPath
{
	public static string EscapeDemuxerPath(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
			throw new ArgumentException("Concat path is required.", nameof(path));
		if (path.IndexOfAny(new[] { '\r', '\n' }) >= 0)
			throw new InvalidOperationException("Concat paths cannot contain line breaks.");

		var normalized = path.Replace('\\', '/');
		return normalized.Replace("'", "'\\''");
	}

	public static string JoinConcatProtocol(params string[] paths)
	{
		if (paths == null || paths.Length == 0)
			throw new ArgumentException("At least one concat path is required.", nameof(paths));

		for (var i = 0; i < paths.Length; i++)
		{
			var path = paths[i];
			if (string.IsNullOrWhiteSpace(path))
				throw new ArgumentException("Concat path is required.", nameof(paths));
			if (path.Contains('|') || path.IndexOfAny(new[] { '\r', '\n' }) >= 0)
				throw new InvalidOperationException("Concat protocol paths cannot contain '|' or line breaks.");
		}

		return paths.Length == 1 ? paths[0] : "concat:" + string.Join("|", paths);
	}
}
