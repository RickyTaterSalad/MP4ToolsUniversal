using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MP4ToolsLib
{
	public class FileUtils
	{
		public static void TryDeleteFile(string path)
		{
			try
			{
				if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
				{
					File.Delete(path);
				}
			}
			catch
			{
			}
		}

		public static string BuildGameInfoOutputFileName(DateTime? eventDate, string visitorName, string homeName)
		{
			if (!eventDate.HasValue)
			{
				return string.Empty;
			}
			var datePart = eventDate.Value.ToString("yyyy-MM-dd");
			var parts = new List<string> { datePart };

			if (!string.IsNullOrWhiteSpace(visitorName) || !string.IsNullOrWhiteSpace(homeName))
			{
				parts.Add($"{visitorName ?? "Visitor"} vs. {homeName ?? "Home"}");
			}

			// Strip periods from the stem (e.g. "vs.") and normalize hyphens; callers add the extension separately.
			var stem = string.Join(" ", parts).Replace(".", string.Empty).Replace("-", "_");
			return SanitizeFileStem(stem);
		}

		public static string SanitizeFileStem(string stem)
		{
			if (string.IsNullOrWhiteSpace(stem))
				return string.Empty;

			var invalid = Path.GetInvalidFileNameChars();
			var chars = stem.Trim().Select(ch =>
				ch == '/' || ch == '\\' || ch == ':' || invalid.Contains(ch) ? '_' : ch).ToArray();
			var cleaned = new string(chars).Trim().Trim('.');
			while (cleaned.Contains("..", StringComparison.Ordinal))
				cleaned = cleaned.Replace("..", "_", StringComparison.Ordinal);
			return cleaned;
		}

		public static bool PathsEqual(string left, string right)
		{
			if (string.IsNullOrWhiteSpace(left) || string.IsNullOrWhiteSpace(right))
				return false;
			try
			{
				return string.Equals(Path.GetFullPath(left), Path.GetFullPath(right), StringComparison.OrdinalIgnoreCase);
			}
			catch
			{
				return false;
			}
		}

		public static void MoveFileAcrossVolumes(string source, string destination)
		{
			try
			{
				File.Move(source, destination);
			}
			catch (IOException)
			{
				File.Copy(source, destination, overwrite: false);
				File.Delete(source);
			}
		}
	}
}
