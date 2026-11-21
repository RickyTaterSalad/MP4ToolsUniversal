# DaVinci Resolve audio remux (Linux)

Resolve on Linux does **not** decode AAC. DJI Action 4/5 (and most cams) record AAC in MP4/HEVC, so clips import silent until audio is remuxed.

**Edit → Audio Encode** implements this: video stream-copy, audio re-encode only.

Outputs go to `{Default Output Directory}/AudioRemux/` (created if missing).

## ffmpeg commands

### Opus in MP4 (default — fast, Resolve Linux–friendly)

```bash
ffmpeg -nostdin -y -i input.mp4 -map 0:v:0? -map 0:a:0? -c:v copy -c:a libopus -b:a 128k output.mp4
```

Typical time for a 1.5h 4K30 Action clip on a fast NVMe: **~1–4 minutes** (no video re-encode).

### PCM 16-bit in MOV (lossless audio)

```bash
ffmpeg -nostdin -y -i input.mp4 -map 0:v:0? -map 0:a:0? -c:v copy -c:a pcm_s16le output.mov
```

### Batch a folder

```bash
mkdir -p fixed
for f in *.MP4 *.mp4; do
  [ -f "$f" ] || continue
  ffmpeg -nostdin -y -i "$f" -map 0:v:0? -map 0:a:0? -c:v copy -c:a libopus -b:a 128k "fixed/${f%.*}_davinci.mp4"
done
```

## Library entry points

- `MP4ToolsLib.DaVinciAudioRemux` — collect inputs, build args, remux one file
- `MP4Tools.ViewModels.AudioEncodeViewModel` — Edit tab UI (file or folder)
