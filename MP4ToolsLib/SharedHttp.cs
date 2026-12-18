using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace MP4ToolsLib;

internal static class SharedHttp
{
	public static readonly HttpClient Client = new()
	{
		Timeout = TimeSpan.FromMinutes(10),
	};

	public const int MaxTextBytes = 2 * 1024 * 1024;

	public static async Task<string> ReadHttpsTextAsync(Uri uri, CancellationToken ct, int maxBytes = MaxTextBytes)
	{
		if (uri == null || uri.Scheme != Uri.UriSchemeHttps)
			throw new InvalidOperationException("Only HTTPS URLs are allowed.");

		using var response = await Client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
		response.EnsureSuccessStatusCode();
		if (response.Content.Headers.ContentLength is long length && length > maxBytes)
			throw new InvalidOperationException($"Response is larger than {maxBytes} bytes.");

		await using var stream = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
		using var buffer = new MemoryStream();
		var chunk = new byte[8192];
		int read;
		while ((read = await stream.ReadAsync(chunk.AsMemory(0, chunk.Length), ct).ConfigureAwait(false)) > 0)
		{
			if (buffer.Length + read > maxBytes)
				throw new InvalidOperationException($"Response is larger than {maxBytes} bytes.");
			buffer.Write(chunk, 0, read);
		}

		return System.Text.Encoding.UTF8.GetString(buffer.ToArray());
	}
}
