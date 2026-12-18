using System;

namespace MP4ToolsLib;

public sealed class EncodingSettingsDto
{
	public string VideoCodec { get;  } = "copy";

	public  string AudioCodec { get;  } = "copy";
	public string TrimAudioCodec { get; } = "libopus";

	public string HardwareAcceleration { get; } = ProbeHardwareAcceleration();

	private static string ProbeHardwareAcceleration()
	{
		if (System.OperatingSystem.IsLinux())
			return System.IO.File.Exists("/dev/dri/renderD128") ? "vaapi" : "";
		if (System.OperatingSystem.IsWindows())
		{
			var system = Environment.GetFolderPath(Environment.SpecialFolder.System);
			return System.IO.File.Exists(System.IO.Path.Combine(system, "amfrt64.dll")) ? "amf" : "";
		}

		return "";
	}

	public bool UseResolveSafeEncoding { get; init; } = true;
}
