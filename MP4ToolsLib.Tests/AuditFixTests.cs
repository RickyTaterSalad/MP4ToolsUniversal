using System;
using MP4ToolsLib;
using Xunit;

namespace MP4ToolsLib.Tests;

public class AuditFixTests
{
	[Fact]
	public void MediaDurationKeepsFractionalSeconds()
	{
		Assert.True(TimeRange.TryParseMediaSeconds("0:01:23.87", out var seconds));
		Assert.Equal(83.87, seconds, 3);
	}

	[Fact]
	public void QuotedEscapesEmbeddedQuotes()
	{
		var quoted = FfmpegCommandLine.Quoted("clip\".mp4");
		Assert.Contains("\\\"", quoted);
	}

	[Fact]
	public void DrawtextEscapesPercentAndApostrophe()
	{
		var escaped = DrawTextUtils.EscapeDrawTextValue("O'Brien 100%");
		Assert.Contains("'\\''", escaped);
		Assert.Contains("\\%", escaped);
	}

	[Fact]
	public void GameInfoStemDropsPathSeparators()
	{
		var stem = FileUtils.BuildGameInfoOutputFileName(
			new DateTime(2026, 4, 1),
			"A/B",
			"C\\D");
		Assert.DoesNotContain("/", stem);
		Assert.DoesNotContain("\\", stem);
	}

	[Fact]
	public void ConcatPathRejectsLineBreaks()
	{
		Assert.Throws<InvalidOperationException>(() => ConcatPath.EscapeDemuxerPath("a\nb.mp4"));
	}
}
