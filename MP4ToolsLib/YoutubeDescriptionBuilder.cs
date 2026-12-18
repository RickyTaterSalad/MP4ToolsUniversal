using System;
using System.Text;

namespace MP4ToolsLib;

/// <summary>Builds a YouTube description from combine game info.</summary>
public static class YoutubeDescriptionBuilder
{
	public static string Build(
		DateTime? eventDate,
		string eventInfo,
		string visitorName,
		int? visitorScore,
		string homeName,
		int? homeScore)
	{
		var sb = new StringBuilder();

		var visitor = visitorName?.Trim() ?? string.Empty;
		var home = homeName?.Trim() ?? string.Empty;

		if (TryGetWinnerLine(visitor, visitorScore, home, homeScore, out var winnerLine))
			sb.AppendLine(winnerLine);

		if (eventDate.HasValue)
			sb.AppendLine($"Event Date: {eventDate.Value:MM/dd/yyyy}");

		if (!string.IsNullOrWhiteSpace(eventInfo))
			sb.AppendLine($"Event Info: {eventInfo.Trim()}");

		if (!string.IsNullOrWhiteSpace(visitor) || !string.IsNullOrWhiteSpace(home) || visitorScore.HasValue || homeScore.HasValue)
		{
			var visitorPart = FormatTeamLine(visitor, visitorScore);
			var homePart = FormatTeamLine(home, homeScore);
			sb.AppendLine($"Visitor: {visitorPart}");
			sb.AppendLine($"Home: {homePart}");
		}

		return sb.ToString().TrimEnd() + Environment.NewLine;
	}

	private static string FormatTeamLine(string name, int? score)
	{
		if (string.IsNullOrWhiteSpace(name) && !score.HasValue)
			return string.Empty;
		if (string.IsNullOrWhiteSpace(name))
			return score.HasValue ? score.Value.ToString() : string.Empty;
		return score.HasValue ? $"{name} ({score.Value})" : name;
	}

	private static bool TryGetWinnerLine(
		string visitorName,
		int? visitorScore,
		string homeName,
		int? homeScore,
		out string winnerLine)
	{
		winnerLine = null;
		if (!visitorScore.HasValue || !homeScore.HasValue)
			return false;

		var visScore = visitorScore.Value;
		var hScore = homeScore.Value;
		if (visScore > hScore)
		{
			var winner = !string.IsNullOrWhiteSpace(visitorName) ? visitorName : "Visitor";
			winnerLine = $"Winner: {winner} ({visScore}-{hScore})";
			return true;
		}
		if (hScore > visScore)
		{
			var winner = !string.IsNullOrWhiteSpace(homeName) ? homeName : "Home";
			winnerLine = $"Winner: {winner} ({hScore}-{visScore})";
			return true;
		}

		winnerLine = $"Winner: TIE ({visScore}-{hScore})";
		return true;
	}
}
