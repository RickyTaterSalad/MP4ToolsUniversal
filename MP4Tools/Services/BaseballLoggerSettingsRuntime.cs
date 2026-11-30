namespace MP4Tools.Services;

public static class BaseballLoggerSettingsRuntime
{
	/// <summary>
	/// Master switch for Baseball Logger UI and network integration.
	/// When false, Options/Combine Baseball Logger controls are hidden and uploads/session APIs are skipped.
	/// </summary>
	public static bool IsEnabled => false;

	public static string ServerUrl { get; private set; } = "";

	public static string ApiKey { get; private set; } = "";

	public static void Apply(AppUserSettings settings)
	{
		if (!IsEnabled)
		{
			ServerUrl = "";
			ApiKey = "";
			return;
		}

		ServerUrl = settings?.BaseballLoggerServerUrl?.Trim() ?? "";
		ApiKey = settings?.BaseballLoggerApiKey?.Trim() ?? "";
	}
}
