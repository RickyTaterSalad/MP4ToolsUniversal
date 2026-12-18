# MP4ToolsUniversal

Desktop tools for combining, trimming, and rewriting baseball game video.

## Build

```bash
dotnet build -c Release
```

Requires the .NET 10 SDK plus `ffmpeg` and `ffprobe` on `PATH`.

## Tests

```bash
dotnet test -c Release
```

## Safety notes

- Rewrite Intro, Replace Segment, and Generate Intro refuse an output path that is the same file as the source.
- Rewrite Intro keeps the source until the rewritten output exists.
- YouTube uploads default to private. Change privacy on the Combine confirm step.
- Settings and YouTube tokens are written with owner-only permissions on Unix.
- OpenRouter, Baseball Logger, and recording JSON fetches require HTTPS.
