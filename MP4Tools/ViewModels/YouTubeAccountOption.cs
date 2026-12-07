namespace MP4Tools.ViewModels;

/// <summary>ComboBox row for YouTube upload target selection (includes a None sentinel).</summary>
public sealed class YouTubeAccountOption
{
	public static YouTubeAccountOption None { get; } = new()
	{
		Id = "",
		DisplayName = "Don't upload",
	};

	public string Id { get; init; } = "";

	public string DisplayName { get; init; } = "";

	public override string ToString() => DisplayName ?? "";
}
