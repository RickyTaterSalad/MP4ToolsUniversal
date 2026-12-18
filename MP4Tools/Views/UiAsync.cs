using System;
using System.Threading.Tasks;
using MP4Tools;

namespace MP4Tools.Views;

internal static class UiAsync
{
	public static async void Run(Func<Task> action)
	{
		try
		{
			await action().ConfigureAwait(true);
		}
		catch (Exception ex)
		{
			Logger.Log($"UI action failed: {ex.Message}");
		}
	}
}
