using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace MP4ToolsLib;

/// <summary>
/// Resolve-safe trim via MPEG-TS roundtrip (experiment 05): stream-copy video through
/// MPEG-TS to rebuild PTS/timing, then remux to MP4 with Opus. Much faster than a full
/// HEVC Main10 re-encode; overlays still require <see cref="DaVinciOutputEncoding"/>.
/// </summary>
public static class DaVinciMpegTsRoundtrip
{
	public const string IntermediateAudioCodec = "aac";
	public const string IntermediateAudioBitrate = "192k";
	public const string DefaultOutputAudioBitrate = "192k";
	public const string DefaultOutputAudioChannels = "2";

	/// <summary>
	/// Pass 1: seek/trim into MPEG-TS with video copy (+ Annex-B when HEVC/H.264) and AAC audio.
	/// Omit <paramref name="durationLimit"/> (null/whitespace) to run through EOF.
	/// </summary>
	public static string BuildPass1Args(
		string inputPath,
		string outputTsPath,
		string seekTimestamp,
		string durationLimit,
		string videoCodecName)
	{
		var parts = new List<FfmpegOption?>
		{
			FfmpegOption.Unary(FfmpegArguments.DisableInteractiveStdin),
			FfmpegOption.Unary(FfmpegArguments.OverwriteOutputFile),
			FfmpegOption.Pair(FfmpegArguments.SeekInputTimestamp, seekTimestamp),
			FfmpegCommandLine.DefaultInputThreadQueue(),
			FfmpegOption.Pair(FfmpegArguments.Input, FfmpegCommandLine.Quoted(inputPath)),
		};
		if (!string.IsNullOrWhiteSpace(durationLimit))
			parts.Add(FfmpegOption.Pair(FfmpegArguments.LimitOutputDuration, durationLimit));

		parts.Add(FfmpegOption.Pair(FfmpegArguments.MapStreams, "0:v:0"));
		parts.Add(FfmpegOption.Pair(FfmpegArguments.MapStreams, "0:a:0"));
		parts.Add(FfmpegOption.Pair(FfmpegArguments.SelectVideoCodec, FfmpegArguments.StreamCopy));
		parts.Add(MpegTsVideoBitstream.GetMp4ToAnnexBOption(videoCodecName));
		parts.Add(FfmpegOption.Pair(FfmpegArguments.SelectAudioCodec, IntermediateAudioCodec));
		parts.Add(FfmpegOption.Pair(FfmpegArguments.AudioBitrate, IntermediateAudioBitrate));
		parts.Add(FfmpegOption.Pair(FfmpegArguments.InputFormat, FfmpegArguments.InputFormatMpegTs));
		parts.Add(FfmpegOption.Positional(FfmpegCommandLine.Quoted(outputTsPath)));
		return FfmpegCommandLine.Build(parts);
	}

	/// <summary>
	/// Pass 2: remux MPEG-TS to MP4 — video copy, Opus audio, timing/colr flags for Resolve.
	/// </summary>
	public static string BuildPass2Args(
		string inputTsPath,
		string outputMp4Path,
		string outputAudioCodec,
		string audioBitrate = DefaultOutputAudioBitrate)
	{
		var codec = string.IsNullOrWhiteSpace(outputAudioCodec)
			? "libopus"
			: outputAudioCodec.Trim();
		var bitrate = string.IsNullOrWhiteSpace(audioBitrate)
			? DefaultOutputAudioBitrate
			: audioBitrate.Trim();

		var parts = new List<FfmpegOption?>
		{
			FfmpegOption.Unary(FfmpegArguments.DisableInteractiveStdin),
			FfmpegOption.Unary(FfmpegArguments.OverwriteOutputFile),
			FfmpegCommandLine.DefaultInputThreadQueue(),
			FfmpegOption.Pair(FfmpegArguments.Input, FfmpegCommandLine.Quoted(inputTsPath)),
			FfmpegOption.Pair(FfmpegArguments.MapStreams, "0:v:0"),
			FfmpegOption.Pair(FfmpegArguments.MapStreams, "0:a:0"),
			FfmpegOption.Pair(FfmpegArguments.SelectVideoCodec, FfmpegArguments.StreamCopy),
			FfmpegOption.Pair(FfmpegArguments.SelectAudioCodec, codec),
			FfmpegOption.Pair(FfmpegArguments.AudioBitrate, bitrate),
			FfmpegOption.Pair(FfmpegArguments.AudioChannels, DefaultOutputAudioChannels),
			FfmpegOption.Pair(
				FfmpegArguments.AudioFilter,
				DaVinciOutputEncoding.ResetAudioPresentationTimestampsFilter),
			FfmpegOption.Pair("-avoid_negative_ts", "make_zero"),
			FfmpegOption.Pair("-fflags", "+genpts"),
			FfmpegOption.Pair(FfmpegArguments.MuxerFlags, "+faststart+write_colr"),
			FfmpegOption.Positional(FfmpegCommandLine.Quoted(outputMp4Path)),
		};
		return FfmpegCommandLine.Build(parts);
	}

	/// <summary>
	/// Two-pass Resolve-safe trim: MPEG-TS intermediate then Opus MP4. Deletes the <c>.ts</c>
	/// unless temporary retention is enabled.
	/// </summary>
	/// <param name="runFfmpeg">
	/// Optional runner (e.g. ViewModel <c>RunAndLogFFMpegAsync</c>). When null, uses
	/// <see cref="FFMpegUtils.RunAndLogFFMpegAsync"/>.
	/// </param>
	public static async Task TrimAsync(
		string inputPath,
		string outputMp4Path,
		string seekTimestamp,
		string durationLimit,
		string outputAudioCodec,
		CancellationToken ct,
		Action<string> log = null,
		Func<string, CancellationToken, string, Task> runFfmpeg = null,
		string workingDirectory = "",
		string videoCodecName = null)
	{
		if (string.IsNullOrWhiteSpace(inputPath) || !File.Exists(inputPath))
			throw new FileNotFoundException("Trim input not found.", inputPath);
		if (string.IsNullOrWhiteSpace(outputMp4Path))
			throw new ArgumentException("Output path is required.", nameof(outputMp4Path));
		if (string.IsNullOrWhiteSpace(seekTimestamp))
			throw new ArgumentException("Seek timestamp is required.", nameof(seekTimestamp));

		var outDir = Path.GetDirectoryName(outputMp4Path);
		if (!string.IsNullOrWhiteSpace(outDir))
			Directory.CreateDirectory(outDir);

		var workDir = !string.IsNullOrWhiteSpace(workingDirectory)
			? workingDirectory
			: Path.GetDirectoryName(inputPath) ?? string.Empty;

		if (string.IsNullOrWhiteSpace(videoCodecName))
		{
			videoCodecName = await FFMpegUtils.Instance
				.GetFirstVideoCodecNameAsync(inputPath, ct, log)
				.ConfigureAwait(false);
		}

		var tsPath = Path.Combine(TempPathHelper.GetTempPath(), $"resolve_trim_{Guid.NewGuid():N}.ts");
		try
		{
			log?.Invoke(
				$"Resolve-safe trim pass 1/2: MPEG-TS (video copy{AnnexBNote(videoCodecName)}, AAC)…");
			var pass1 = BuildPass1Args(inputPath, tsPath, seekTimestamp, durationLimit, videoCodecName);
			await RunPassAsync(pass1, ct, workDir, log, runFfmpeg).ConfigureAwait(false);

			if (!File.Exists(tsPath) || new FileInfo(tsPath).Length == 0)
				throw new InvalidOperationException("MPEG-TS intermediate was not created.");

			log?.Invoke(
				$"Resolve-safe trim pass 2/2: remux to MP4 Opus ({outputAudioCodec ?? "libopus"})…");
			var pass2 = BuildPass2Args(tsPath, outputMp4Path, outputAudioCodec);
			await RunPassAsync(pass2, ct, workDir, log, runFfmpeg).ConfigureAwait(false);

			if (!File.Exists(outputMp4Path) || new FileInfo(outputMp4Path).Length == 0)
				throw new InvalidOperationException("Resolve-safe MP4 output was not created.");
		}
		finally
		{
			TempPathHelper.DeleteTemporaryFileUnlessRetained(tsPath);
		}
	}

	static string AnnexBNote(string videoCodecName)
	{
		var filter = MpegTsVideoBitstream.GetMp4ToAnnexBFilterName(videoCodecName);
		return string.IsNullOrEmpty(filter) ? "" : $", {filter}";
	}

	static async Task RunPassAsync(
		string args,
		CancellationToken ct,
		string workingDirectory,
		Action<string> log,
		Func<string, CancellationToken, string, Task> runFfmpeg)
	{
		if (runFfmpeg != null)
		{
			await runFfmpeg(args, ct, workingDirectory).ConfigureAwait(false);
			return;
		}

		await FFMpegUtils.Instance.RunAndLogFFMpegAsync(
			args,
			(_, data) =>
			{
				if (!string.IsNullOrWhiteSpace(data))
					log?.Invoke(data);
			},
			log ?? (_ => { }),
			ct,
			workingDirectory).ConfigureAwait(false);
	}
}
