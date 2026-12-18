using System.Collections.Generic;

namespace MP4ToolsLib;

/// <summary>
/// FFmpeg CLI flag and common literal values used when building command lines.
/// Names describe purpose; values match ffmpeg verbatim.
/// </summary>
public static class FfmpegArguments
{
	public const string DisableInteractiveStdin = "-nostdin";
	public const string OverwriteOutputFile = "-y";
	public const string Input = "-i";
	public const string InitHardwareDevice = "-init_hw_device";
	public const string FilterHardwareDevice = "-filter_hw_device";

	public const string HardwareAcceleration = "-hwaccel";
	public const string HardwareAccelerationOutputFormat = "-hwaccel_output_format";

	public const string SeekInputTimestamp = "-ss";
	public const string LimitOutputDuration = "-t";
	public const string OutputVideoFrameCount = "-frames:v";
	public const string OutputImageQuality = "-q:v";

	public const string InputFormat = "-f";
	public const string InputFormatConcatDemuxer = "concat";
	public const string InputFormatMpegTs = "mpegts";
	public const string InputFormatLavfi = "lavfi";

	/// <summary>Concat demuxer path-safety; pair with <see cref="ConcatDemuxerAllowAnyPath"/>.</summary>
	public const string ConcatDemuxerSafeFlag = "-safe";
	public const string ConcatDemuxerAllowAnyPath = "0";

	/// <summary>
	/// Muxer packet queue size (output option). FFmpeg 9+ rejects this as an input option;
	/// input-side demuxer queuing was removed with the threaded scheduler redesign.
	/// Prefer <see cref="FfmpegCommandLine.DefaultInputThreadQueue"/> which is a no-op so
	/// existing call sites stay valid across FFmpeg 7–9.
	/// </summary>
	public const string ThreadQueueSize = "-thread_queue_size";
	public const string DefaultThreadQueueSize = "512";

	public const string SelectCodec = "-c";
	public const string SelectVideoCodec = "-c:v";
	public const string SelectAudioCodec = "-c:a";
	public const string StreamCopy = "copy";

	public const string VideoBitstreamFilter = "-bsf:v";
	public const string AudioBitstreamFilter = "-bsf:a";
	public const string BitstreamFilterAacAdtsToAsc = "aac_adtstoasc";

	public const string VideoFilter = "-vf";
	public const string AudioFilter = "-af";

	public const string AudioSampleRate = "-ar";
	public const string AudioChannels = "-ac";
	public const string AudioBitrate = "-b:a";

	public const string VideoBitrate = "-b:v";

	public const string Vbr = "-vbr";

	public const string OutputVideoFrameRate = "-r";
	public const string StopEncodingWhenShortestStreamEnds = "-shortest";

	public const string ConstantRateFactor = "-crf";
	public const string EncoderPreset = "-preset";
	public const string X265Params = "-x265-params";
	public const string RateControlMode = "-rc_mode";
	public const string QuantizationParameter = "-qp";

	public const string GlobalQuality = "-global_quality";

	public const string VideoProfile = "-profile:v";
	public const string AsyncDepth = "-async_depth";
	public const string PixelFormat = "-pix_fmt";
	public const string ColorPrimaries = "-color_primaries";
	public const string ColorTransfer = "-color_trc";
	public const string ColorSpace = "-colorspace";
	public const string MuxerFlags = "-movflags";

	public const string MapStreams = "-map";
	public const string MapMetadata = "-map_metadata";
	public const string MapChapters = "-map_chapters";
}

/// <summary>
/// One ffmpeg CLI segment: unary flag, flag+value, or a positional tail token (e.g. output path).
/// Use <see cref="string.Empty"/> for the unused half of <see cref="Unary"/> or <see cref="Positional"/>.
/// </summary>
public readonly record struct FfmpegOption(string Flag, string Value)
{
	public bool IsSkipped =>
		string.IsNullOrWhiteSpace(Flag) && string.IsNullOrWhiteSpace(Value);

	public static FfmpegOption Unary(string flag) => new(flag, string.Empty);

	public static FfmpegOption Pair(string flag, string value) => new(flag, value);

	/// <summary>Argument with no leading flag (typically the output filename).</summary>
	public static FfmpegOption Positional(string argumentToken) => new(string.Empty, argumentToken);

	internal IEnumerable<string> ToArgvTokens()
	{
		if (IsSkipped)
			yield break;
		if (!string.IsNullOrWhiteSpace(Flag))
		{
			yield return Flag;
			if (!string.IsNullOrWhiteSpace(Value))
				yield return Value;
			yield break;
		}
		if (!string.IsNullOrWhiteSpace(Value))
			yield return Value;
	}
}

/// <summary>Assembles a single ffmpeg <c>Arguments</c> string from option pairs.</summary>
public static class FfmpegCommandLine
{
	public static string Build(params FfmpegOption?[] options) => Build((IEnumerable<FfmpegOption?>)options);

	public static string Build(IEnumerable<FfmpegOption?> options)
	{
		var parts = new List<string>();
		foreach (var opt in options)
		{
			if (opt is not { } o || o.IsSkipped)
				continue;
			parts.AddRange(o.ToArgvTokens());
		}
		return string.Join(" ", parts);
	}

	/// <summary>
	/// Formerly emitted <c>-thread_queue_size</c> before each <c>-i</c>. FFmpeg 9 treats that
	/// flag as output-only and errors if it appears as an input option, so this returns a
	/// skipped token. Call sites may keep invoking it for readability / future hooks.
	/// </summary>
	public static FfmpegOption DefaultInputThreadQueue() =>
		FfmpegOption.Pair(string.Empty, string.Empty);

	public static string Quoted(string value)
	{
		if (value == null)
			return "\"\"";

		// ProcessStartInfo.Arguments: a quote is escaped as \", and backslashes
		// immediately before a quote (including the closing quote) must be doubled.
		var sb = new System.Text.StringBuilder(value.Length + 2);
		sb.Append('"');
		var backslashes = 0;
		foreach (var ch in value)
		{
			if (ch == '\\')
			{
				backslashes++;
				continue;
			}

			if (ch == '"')
			{
				sb.Append('\\', backslashes * 2 + 1);
				sb.Append('"');
				backslashes = 0;
				continue;
			}

			if (backslashes > 0)
			{
				sb.Append('\\', backslashes);
				backslashes = 0;
			}

			sb.Append(ch);
		}

		if (backslashes > 0)
			sb.Append('\\', backslashes * 2);
		sb.Append('"');
		return sb.ToString();
	}
}
