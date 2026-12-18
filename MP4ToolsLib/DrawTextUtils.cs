using System;

namespace MP4ToolsLib
{
	public static class DrawTextUtils
	{
		public static string EscapeDrawTextValue(string value)
		{
			// text='...' : a literal apostrophe must close the quote, emit an escaped quote, and reopen.
			return (value ?? string.Empty)
				.Replace("\r", " ")
				.Replace("\n", " ")
				.Replace("\\", "\\\\")
				.Replace("%", "\\%")
				.Replace(":", "\\:")
				.Replace("'", "'\\''");
		}

		public static string CreateVideoOverlayText(string value, DrawTextPosition position)
		{
			var escapedValue = EscapeDrawTextValue(value);
			var positionPart = position switch
			{
				DrawTextPosition.TopLeft => "x=10:y=10",
				DrawTextPosition.TopRight => "x=w-text_w-10:y=10",
				DrawTextPosition.BottomLeft => "x=10:y=h-text_h-10",
				DrawTextPosition.BottomRight => "x=w-text_w-10:y=h-text_h-10",
				_ => "x=10:y=10"
			};
			var font = OperatingSystem.IsLinux() ? 
			"/usr/share/fonts/truetype/noto/NotoSansMono-Regular.ttf" : "C\\:/Windows/Fonts/seguiemj.ttf";
			return $"\"drawtext=fontfile='{font}':text='{escapedValue}':fontcolor=white:fontsize=64:box=1:boxcolor=black@0.75:boxborderw=5:{positionPart}\"";
		}
	}
}
