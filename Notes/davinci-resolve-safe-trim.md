# Resolve-safe Trim (MPEG-TS roundtrip + Opus)

On Linux DaVinci Resolve, plain stream-copy HEVC trims often crash or misalign (bad PTS / edit lists / missing `colr`). A full HEVC Main10 re-encode works but is slow (~27s for 60s of 4K VAAPI).

**Experiment 05** is the default Resolve-safe Trim path: copy video through an MPEG-TS intermediate (rebuilds timing), then remux to MP4 with Opus. Bench: ~1.2s vs ~27s (~22× faster). Video stays stream-copied.

## When it applies

- Options → Encoding → **Resolve-safe encoding** (`UseResolveSafeEncoding`, default on)
- Per-range Trim with **no** drawText / label overlay

Label overlays still use full `DaVinciOutputEncoding` (Main10 HEVC) because stream-copy cannot burn text.

Multi-segment Trim And Combine (Resolve-safe) still uses the concat demuxer + stream copy; each segment is already option-05 output (HEVC copy + Opus).

## ffmpeg passes

Stream copy can begin only on a keyframe. Pass 1 seeks to the keyframe at or before the requested start, and audio is cut at that same keyframe. When the trim has an end bound, `-t` is lengthened by the keyframe preroll so the clip still ends at the requested stop. Omit `-t` when the trim has no end bound (through EOF).

```bash
# KEYFRAME is the video keyframe at or before START.
# DURATION_ALIGNED is DURATION + (START - KEYFRAME) when an end bound is set.
ffmpeg -y -ss KEYFRAME -i INPUT -t DURATION_ALIGNED \
  -map 0:v:0 -map 0:a:0 -c:v copy -bsf:v hevc_mp4toannexb \
  -c:a aac -b:a 192k -f mpegts TMP.ts

# pass 2 → MP4 Opus
ffmpeg -y -i TMP.ts \
  -map 0:v:0 -map 0:a:0 \
  -c:v copy -c:a libopus -b:a 192k -ac 2 \
  -avoid_negative_ts make_zero -fflags +genpts \
  -movflags +faststart+write_colr \
  OUTPUT.mp4
```

Pass 1 uses AAC in the TS intermediate (Opus-in-TS is unreliable). Pass 2 audio codec/bitrate match trim settings (`EncodingSettingsDto.TrimAudioCodec` → `libopus`, `192k`). Pass 2 leaves audio timestamps on the same origin as the copied video.

## Library entry points

- `MP4ToolsLib.DaVinciMpegTsRoundtrip` — build/run the two passes (`TempPathHelper` for `.ts`)
- `MP4Tools.ViewModels.TrimViewModel.TrimRangeAsync` — Resolve-safe default vs overlay fallback
- `MP4ToolsLib.DaVinciOutputEncoding` — full encode fallback (overlays) and other callers
