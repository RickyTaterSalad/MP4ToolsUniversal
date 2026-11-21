using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MP4ToolsLib;

/// <summary>
/// Remux targets for DaVinci Resolve on Linux, which does not decode AAC.
/// DJI Action 4/5 (and most consumer cams) record AAC in MP4 — video can stay
/// stream-copied while audio is re-encoded to Opus or PCM.
/// </summary>
public enum DaVinciAudioTarget
{
	/// <summary>H.264/H.265 copy + Opus in MP4 (fast, Resolve Linux–friendly).</summary>
	OpusMp4 = 0,

	/// <summary>Video copy + PCM 16-bit in MOV (lossless audio, larger files).</summary>
	PcmMov = 1,
}

public static class DaVinciAudioRemux
{
	public const string OpusBitrate = "128k";
	public const string OutputNameSuffix = "_davinci";
	public const string OutputSubfolderName = "AudioRemux";

	private static readonly string[] VideoExtensions = { ".mp4", ".mov", ".mkv", ".m4v" };

	public static string DisplayName(DaVinciAudioTarget target) => target switch
	{
		DaVinciAudioTarget.OpusMp4 => "Opus (MP4) — Resolve Linux",
		DaVinciAudioTarget.PcmMov => "PCM 16-bit (MOV) — lossless",
		_ => target.ToString(),
	};

	public static string OutputExtension(DaVinciAudioTarget target) => target switch
	{
		DaVinciAudioTarget.PcmMov => ".mov",
		_ => ".mp4",
	};

	public static bool IsSupportedVideoFile(string path)
	{
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return false;

		var ext = Path.GetExtension(path);
		return !string.IsNullOrEmpty(ext)
			&& VideoExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase);
	}

	public static IReadOnlyList<string> CollectInputVideos(string inputPath)
	{
		if (string.IsNullOrWhiteSpace(inputPath))
			return Array.Empty<string>();

		if (File.Exists(inputPath) && IsSupportedVideoFile(inputPath))
			return new[] { Path.GetFullPath(inputPath) };

		if (!Directory.Exists(inputPath))
			return Array.Empty<string>();

		return Directory.GetFiles(inputPath)
			.Where(IsSupportedVideoFile)
			.OrderBy(f => Path.GetFileName(f), StringComparer.OrdinalIgnoreCase)
			.Select(Path.GetFullPath)
			.ToList();
	}

	/// <summary>
	/// True when the probed audio is already usable in Resolve on Linux for the chosen target
	/// (Opus / PCM / FLAC). AAC and other unsupported codecs return false.
	/// </summary>
	public static bool IsAudioAlreadyCompatible(string probedCodecName, DaVinciAudioTarget target)
	{
		var c = probedCodecName?.Trim().ToLowerInvariant() ?? string.Empty;
		if (string.IsNullOrEmpty(c))
			return false;

		return target switch
		{
			DaVinciAudioTarget.OpusMp4 => c is "opus" || c.Contains("opus"),
			DaVinciAudioTarget.PcmMov => c.StartsWith("pcm_", StringComparison.Ordinal) || c is "pcm",
			_ => false,
		};
	}

	/// <summary>
	/// Default target folder: <c>{defaultOutputDirectory}/AudioRemux</c>.
	/// </summary>
	public static string GetAudioRemuxDirectory(string defaultOutputDirectory)
	{
		var baseDir = string.IsNullOrWhiteSpace(defaultOutputDirectory)
			? "."
			: defaultOutputDirectory.Trim();
		return Path.Combine(baseDir, OutputSubfolderName);
	}

	public static string SuggestOutputPath(string inputPath, DaVinciAudioTarget target, string preferredDirectory = null)
	{
		_ = inputPath;
		_ = target;
		return GetAudioRemuxDirectory(preferredDirectory);
	}

	public static string ResolveOutputFilePath(string inputFile, string outputPathOrFolder, DaVinciAudioTarget target)
	{
		var ext = OutputExtension(target);
		var folder = string.IsNullOrWhiteSpace(outputPathOrFolder)
			? GetAudioRemuxDirectory(null)
			: outputPathOrFolder.Trim();

		// If a file path was pasted, use its directory; otherwise treat as the remux folder.
		var outExt = Path.GetExtension(folder);
		var looksLikeFile = !string.IsNullOrEmpty(outExt)
			&& (VideoExtensions.Contains(outExt, StringComparer.OrdinalIgnoreCase)
				|| string.Equals(outExt, ext, StringComparison.OrdinalIgnoreCase));
		if (looksLikeFile)
			folder = Path.GetDirectoryName(folder) ?? GetAudioRemuxDirectory(null);

		Directory.CreateDirectory(folder);
		var stem = Path.GetFileNameWithoutExtension(inputFile);
		return Path.Combine(folder, $"{stem}{OutputNameSuffix}{ext}");
	}

	public static string BuildFfmpegArgs(string inputFile, string outputFile, DaVinciAudioTarget target)
	{
		var parts = new List<FfmpegOption?>
		{
			FfmpegOption.Unary(FfmpegArguments.DisableInteractiveStdin),
			FfmpegOption.Unary(FfmpegArguments.OverwriteOutputFile),
			FfmpegCommandLine.DefaultInputThreadQueue(),
			FfmpegOption.Pair(FfmpegArguments.Input, FfmpegCommandLine.Quoted(inputFile)),
			FfmpegOption.Pair(FfmpegArguments.MapStreams, "0:v:0?"),
			FfmpegOption.Pair(FfmpegArguments.MapStreams, "0:a:0?"),
			FfmpegOption.Pair(FfmpegArguments.SelectVideoCodec, FfmpegArguments.StreamCopy),
		};

		switch (target)
		{
			case DaVinciAudioTarget.PcmMov:
				parts.Add(FfmpegOption.Pair(FfmpegArguments.SelectAudioCodec, "pcm_s16le"));
				break;
			default:
				parts.Add(FfmpegOption.Pair(FfmpegArguments.SelectAudioCodec, "libopus"));
				parts.Add(FfmpegOption.Pair(FfmpegArguments.AudioBitrate, OpusBitrate));
				break;
		}

		parts.Add(FfmpegOption.Positional(FfmpegCommandLine.Quoted(outputFile)));
		return FfmpegCommandLine.Build(parts);
	}

	public static async Task RemuxFileAsync(
		string inputFile,
		string outputFile,
		DaVinciAudioTarget target,
		CancellationToken ct,
		Action<string> log = null,
		Action<string> onOutputLine = null)
	{
		if (!IsSupportedVideoFile(inputFile))
			throw new InvalidOperationException($"Unsupported input: {inputFile}");

		var outDir = Path.GetDirectoryName(outputFile);
		if (!string.IsNullOrWhiteSpace(outDir))
			Directory.CreateDirectory(outDir);

		var args = BuildFfmpegArgs(inputFile, outputFile, target);
		log?.Invoke($"Remux audio → {DisplayName(target)}: {Path.GetFileName(inputFile)}");

		var workDir = Path.GetDirectoryName(inputFile) ?? string.Empty;
		await FFMpegUtils.Instance.RunAndLogFFMpegAsync(
			args,
			(_, data) =>
			{
				if (string.IsNullOrWhiteSpace(data))
					return;
				log?.Invoke(data);
				onOutputLine?.Invoke(data);
			},
			log ?? (_ => { }),
			ct,
			workDir).ConfigureAwait(false);

		if (!File.Exists(outputFile) || new FileInfo(outputFile).Length == 0)
			throw new InvalidOperationException($"Audio remux produced no output for {Path.GetFileName(inputFile)}.");
	}
}
