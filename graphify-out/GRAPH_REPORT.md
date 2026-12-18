# Graph Report - MP4ToolsUniversal  (2026-12-18)

## Corpus Check
- 116 files · ~67,474 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 1917 nodes · 3976 edges · 98 communities (86 shown, 12 thin omitted)
- Extraction: 96% EXTRACTED · 4% INFERRED · 0% AMBIGUOUS · INFERRED: 146 edges (avg confidence: 0.84)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `e01bea76`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- .Pair
- CombineFile
- .HasFilePayload
- .Log
- FFMpegUtils
- CombineViewModel
- RecordingJsonElapsedOffset
- TrimViewModel
- ReplaceSegmentViewModel
- AppUserSettings
- WizardView
- Resolve MP4 Compatibility
- DrawTextPosition
- MP4Tools.csproj
- LogOperationSource
- GenerateIntroViewModel
- .RebuildEndSkipRangesAndClamp
- TimeRange
- YoloOnnxDetector
- .GetTempPath
- InvalidOperationException
- RewriteIntroViewModel
- .RefineHalfInningStartAsync
- PendingIntroSpec
- CombineView
- OptionsViewModel
- ExportReplaceSegmentState
- AudioEncodeViewModel
- StartStopRange
- LrfInningDetectorViewModel
- MP4ToolsLib
- LogViewModel
- .SetFile
- MP4ViewModelBase
- .CreateAsync
- InningDetectorView
- InningDetectionArtifactSession
- StreamProbeInfo
- WizardViewModel
- ReplaceSegmentRange
- .BuildAvaloniaApp
- Options
- TrimWizardViewModel
- CombineEditMap
- UserControl
- YoloModelStore
- ExportPendingIntro
- EncodingSettingsDto
- .ReadFileInfoAsync
- MP4Tools.Views
- InningDetectionArtifactManifest
- App.axaml.cs
- .PrependIntroAsync
- TrimView
- .RebuildDraftTimePickersAndClamp
- InningDetectorViewModel
- .ImportReplaceFile
- AudioEncodeView
- .AddAccountAsync
- LrfInningDetectorView
- ReplaceSegmentView
- InningDetectionResult
- .ApplyAsync
- .DetectWithResolvedLrfAsync
- TrimWizardView
- .AppendMp4ToTsAudioOptions
- .ExtractAsync
- HalfInningDetector
- .TryEmbedAsync
- YouTubeAccountSettings
- .ScheduleEdgeDurationRefresh
- .BeginFfmpegOperation
- .GetMp4ToAnnexBOption
- UiBehaviorSettingsRuntime
- .Apply
- YouTubeAccountOption
- export_baseballcv_onnx.sh
- IntroScreenReadResult
- .Build
- .TrimAndCombineAsyncInternal
- .WriteSessionAndYoutubeAsync
- ExportTrimState
- ffmpeg commands
- Resolve-safe Trim (MPEG-TS roundtrip + Opus)
- .TrimAsync
- ViewLocator
- .DetectFromSamplesAsync
- .ExtractFrameAtAsync
- Phase
- YesNoConfirmWindow
- .RunAndLogFFMpegAsync
- ArtifactSegmentInfo
- InningDetectionRecordingWriter
- RewriteIntroView
- .FormatHalfInning
- .Run
- MP4ToolsUniversal
- .OpenContainingFolderIfExists

## God Nodes (most connected - your core abstractions)
1. `CombineViewModel` - 127 edges
2. `TrimViewModel` - 86 edges
3. `MP4ToolsLib` - 71 edges
4. `ReplaceSegmentViewModel` - 56 edges
5. `Options` - 46 edges
6. `GenerateIntroViewModel` - 45 edges
7. `OptionsViewModel` - 44 edges
8. `HalfInningDetector` - 40 edges
9. `WizardViewModel` - 38 edges
10. `RewriteIntroViewModel` - 36 edges

## Surprising Connections (you probably didn't know these)
- `CombineViewModel` --references--> `CombineFile`  [EXTRACTED]
  MP4Tools/ViewModels/CombineViewModel.cs → MP4ToolsLib/CombineFile.cs
- `CombineViewModel` --references--> `CombineFileSortMode`  [EXTRACTED]
  MP4Tools/ViewModels/CombineViewModel.cs → MP4ToolsLib/CombineFile.cs
- `CombineViewModel` --references--> `TimeRange`  [EXTRACTED]
  MP4Tools/ViewModels/CombineViewModel.cs → MP4ToolsLib/TimeRange.cs
- `ReplaceSegmentRange` --references--> `TimeRange`  [EXTRACTED]
  MP4Tools/ViewModels/ReplaceSegmentRange.cs → MP4ToolsLib/TimeRange.cs
- `ReplaceSegmentViewModel` --references--> `TimeRange`  [EXTRACTED]
  MP4Tools/ViewModels/ReplaceSegmentViewModel.cs → MP4ToolsLib/TimeRange.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **DaVinci Resolve crash mux/timing factors in 1.mp4** — mp4tools_notes_1_vs_1_working_analysis_1_mp4, mp4tools_notes_1_vs_1_working_analysis_ctts_box, mp4tools_notes_1_vs_1_working_analysis_edit_list, mp4tools_notes_1_vs_1_working_analysis_open_gop, mp4tools_notes_1_vs_1_working_analysis_broken_mp4_timeline, mp4tools_notes_1_vs_1_working_analysis_davinci_resolve [EXTRACTED 1.00]
- **Resolve-safe re-encode remediation path** — mp4tools_notes_1_vs_1_working_analysis_libx265_reencode, mp4tools_notes_1_vs_1_working_analysis_1_working_mp4, mp4tools_notes_1_vs_1_working_analysis_ffmpeg, mp4tools_notes_1_vs_1_working_analysis_hevc_main_8bit [EXTRACTED 1.00]
- **1.mp4 vs 1_working.mp4 container contrast** — mp4tools_notes_1_vs_1_working_analysis_1_mp4, mp4tools_notes_1_vs_1_working_analysis_1_working_mp4, mp4tools_notes_1_vs_1_working_analysis_ctts_box, mp4tools_notes_1_vs_1_working_analysis_colr_box, mp4tools_notes_1_vs_1_working_analysis_hevc_main_10, mp4tools_notes_1_vs_1_working_analysis_hevc_main_8bit [EXTRACTED 1.00]

## Communities (98 total, 12 thin omitted)

### Community 0 - ".Pair"
Cohesion: 0.14
Nodes (8): ICollection, DaVinciOutputEncoding, IEnumerable, FfmpegArguments, FfmpegOption, IsSkipped, ICollection, LegacyFastEncoding

### Community 1 - "CombineFile"
Cohesion: 0.11
Nodes (10): IEnumerable, IReadOnlyList, IEnumerable, IReadOnlyList, List, CombineFile, Name, CombineFileSortMode (+2 more)

### Community 2 - ".HasFilePayload"
Cohesion: 0.12
Nodes (10): IDataTransfer, DragEventArgs, HashSet, IReadOnlyList, Task, FileDropHelper, DragEventArgs, DragEventArgs (+2 more)

### Community 3 - ".Log"
Cohesion: 0.21
Nodes (5): Exception, IReadOnlyDictionary, CancellationToken, JsonNode, Task

### Community 4 - "FFMpegUtils"
Cohesion: 0.14
Nodes (17): audio, height, Lazy, Action, CancellationToken, Dictionary, JsonElement, Process (+9 more)

### Community 5 - "CombineViewModel"
Cohesion: 0.04
Nodes (35): ConcurrentDictionary, AsyncRelayCommand, DateTime, List, LogOperationSource, ObservableCollection, RelayCommand, CombineViewModel (+27 more)

### Community 6 - "RecordingJsonElapsedOffset"
Cohesion: 0.16
Nodes (13): Elapsed, Action, CancellationToken, DateTime, HashSet, JsonNode, JsonObject, JsonSerializerOptions (+5 more)

### Community 7 - "TrimViewModel"
Cohesion: 0.05
Nodes (40): AsyncRelayCommand, Dictionary, IReadOnlyList, LogOperationSource, ObservableCollection, RelayCommand, TimeSpan, TrimViewModel (+32 more)

### Community 8 - "ReplaceSegmentViewModel"
Cohesion: 0.08
Nodes (24): AsyncRelayCommand, IReadOnlyList, LogOperationSource, ObservableCollection, RelayCommand, TimeSpan, ReplaceSegmentViewModel, AddSegmentCommand (+16 more)

### Community 9 - "AppUserSettings"
Cohesion: 0.09
Nodes (23): JsonSerializerOptions, List, AppSettingsStore, Current, SettingsFilePath, AppUserSettings, BaseballLoggerApiKey, BaseballLoggerServerUrl (+15 more)

### Community 10 - "WizardView"
Cohesion: 0.11
Nodes (15): DispatcherTimer, EventArgs, IPointer, IReadOnlyList, List, ListBoxItem, Point, PointerCaptureLostEventArgs (+7 more)

### Community 11 - "Resolve MP4 Compatibility"
Cohesion: 0.22
Nodes (16): 1.mp4, 1_working.mp4, B-frames, Broken MP4 timeline, colr box, ctts box, DaVinci Resolve, Edit list (+8 more)

### Community 12 - "DrawTextPosition"
Cohesion: 0.16
Nodes (12): IReadOnlyList, DrawTextPositionOption, DisplayName, Value, DrawTextUtils, DrawTextPositionOptions, DrawTextPositions, DrawTextPosition (+4 more)

### Community 13 - "MP4Tools.csproj"
Cohesion: 0.08
Nodes (24): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, Avalonia (12.2.1), Avalonia.Desktop (12.2.1) (+16 more)

### Community 14 - "LogOperationSource"
Cohesion: 0.16
Nodes (12): LogOperationSource, AudioEncode, Combine, GenerateIntro, InningDetector, LrfInningDetector, None, ReplaceSegment (+4 more)

### Community 15 - "GenerateIntroViewModel"
Cohesion: 0.05
Nodes (34): AsyncRelayCommand, Bitmap, CancellationToken, CancellationTokenSource, IReadOnlyList, LogOperationSource, RelayCommand, Task (+26 more)

### Community 17 - "TimeRange"
Cohesion: 0.18
Nodes (7): INotifyPropertyChanged, IReadOnlyList, TimeRange, Hours, Minutes, Range, TotalSeconds

### Community 18 - "YoloOnnxDetector"
Cohesion: 0.11
Nodes (21): DenseTensor, IDisposable, InferenceSession, HashSet, IReadOnlyList, List, Mat, Rect (+13 more)

### Community 19 - ".GetTempPath"
Cohesion: 0.08
Nodes (15): CheckResult, EndSeconds, Estimate, Task, DiskSpaceWarning, List, IEnumerable, CheckResult (+7 more)

### Community 20 - "InvalidOperationException"
Cohesion: 0.06
Nodes (27): MP4ToolsLib.Tests, Fact, InvalidOperationException, Action, CancellationToken, HttpClient, JsonElement, Task (+19 more)

### Community 21 - "RewriteIntroViewModel"
Cohesion: 0.08
Nodes (21): AsyncRelayCommand, DateTime, IReadOnlyList, LogOperationSource, RewriteIntroViewModel, CanReadIntro, CanRewrite, EventDate (+13 more)

### Community 22 - ".RefineHalfInningStartAsync"
Cohesion: 0.19
Nodes (10): Confidence, InBox, IRefineMediaSource, Action, CancellationToken, List, Task, TimeSpan (+2 more)

### Community 23 - "PendingIntroSpec"
Cohesion: 0.11
Nodes (15): PendingIntroSpec, BackgroundColor, Details, DetailsFontSize, DisplaySummary, DurationSeconds, HasContent, LineGap (+7 more)

### Community 24 - "CombineView"
Cohesion: 0.07
Nodes (20): KeyEventArgs, DispatcherTimer, EventArgs, IPointer, IReadOnlyList, List, ListBoxItem, Point (+12 more)

### Community 25 - "OptionsViewModel"
Cohesion: 0.09
Nodes (9): CancellationTokenSource, ObservableCollection, RelayCommand, Task, OptionsViewModel, ApiKeyPasswordChar, OpenRouterApiKeyPasswordChar, SettingsFilePathDisplay (+1 more)

### Community 26 - "ExportReplaceSegmentState"
Cohesion: 0.11
Nodes (18): List, ExportReplaceSegmentRange, End, Label, PendingIntro, ReplaceWithText, Start, ExportReplaceSegmentState (+10 more)

### Community 27 - "AudioEncodeViewModel"
Cohesion: 0.07
Nodes (21): AsyncRelayCommand, CancellationToken, IReadOnlyList, LogOperationSource, Task, AudioEncodeViewModel, AudioTargetOptions, EncodeCommand (+13 more)

### Community 28 - "StartStopRange"
Cohesion: 0.13
Nodes (9): StartStopRange, EndRange, EndRangeDisplay, HasEndBound, InputPath, Label, SelectedDrawTextPosition, SourceFileName (+1 more)

### Community 29 - "LrfInningDetectorViewModel"
Cohesion: 0.17
Nodes (10): AsyncRelayCommand, LogOperationSource, ObservableCollection, Task, LrfInningDetectorViewModel, DetectCommand, DetectedEventLines, MatchedLrfLines (+2 more)

### Community 30 - "MP4ToolsLib"
Cohesion: 0.16
Nodes (4): MP4Tools.ViewModels, MP4Tools.Services, MP4ToolsLib, IntroTitleCardClassifier

### Community 31 - "LogViewModel"
Cohesion: 0.09
Nodes (15): Action, EventArgs, RelayCommand, Task, TimeSpan, LogViewModel, AutoScrollToBottom, CanGoToSource (+7 more)

### Community 33 - "MP4ViewModelBase"
Cohesion: 0.12
Nodes (13): IAsyncRelayCommand, EventArgs, Task, MP4ViewModelBase, CanClear, CanStop, ClearCommand, InputPath (+5 more)

### Community 34 - ".CreateAsync"
Cohesion: 0.21
Nodes (8): Action, CancellationToken, JsonElement, Task, Uri, BoxScoreSessionCreator, CreateBoxScoreSessionRequest, CreateBoxScoreSessionResult

### Community 35 - "InningDetectorView"
Cohesion: 0.38
Nodes (3): DragEventArgs, RoutedEventArgs, InningDetectorView

### Community 36 - "InningDetectionArtifactSession"
Cohesion: 0.09
Nodes (18): JsonSerializerOptions, List, Rect2d, InningDetectionArtifactSession, CombineMapCopyPath, DetectorOptionsPath, EventsCombinedPath, EventsGamePath (+10 more)

### Community 37 - "StreamProbeInfo"
Cohesion: 0.14
Nodes (12): StreamProbeInfo, BitDepth, ChannelLayout, Channels, CodecName, CodecType, FrameRate, Height (+4 more)

### Community 38 - "WizardViewModel"
Cohesion: 0.09
Nodes (12): Bitmap, CancellationToken, CancellationTokenSource, NotifyCollectionChangedEventArgs, PropertyChangedEventArgs, RelayCommand, Task, WizardViewModel (+4 more)

### Community 39 - "ReplaceSegmentRange"
Cohesion: 0.15
Nodes (9): Guid, PropertyChangedEventArgs, ReplaceSegmentRange, EndSeconds, HasReplacement, Id, IsValid, ReplacementStatus (+1 more)

### Community 40 - ".BuildAvaloniaApp"
Cohesion: 0.40
Nodes (3): AppBuilder, Program, STAThread

### Community 41 - "Options"
Cohesion: 0.05
Nodes (42): Options, AnalysisWidth, AssumeTopFirstAtGameStart, BatterApproachRoi, BatterBoxRoi, ConfidenceThreshold, EmptyFieldHoldSeconds, FieldRoi (+34 more)

### Community 42 - "TrimWizardViewModel"
Cohesion: 0.06
Nodes (26): AiViewModel, InningDetectorViewModel, LrfInningDetectorViewModel, EditViewModel, AudioEncodeViewModel, ReplaceSegmentViewModel, RewriteIntroViewModel, MainWindowViewModel (+18 more)

### Community 43 - "CombineEditMap"
Cohesion: 0.14
Nodes (13): DateTimeOffset, CombineEditMap, Clips, CombineMapPath, CreatedUtc, EndKeepSeconds, IntroApplied, IntroDurationSeconds (+5 more)

### Community 44 - "UserControl"
Cohesion: 0.20
Nodes (7): AiView, EditView, List, RoutedEventArgs, GenerateIntroView, OptionsView, UserControl

### Community 45 - "YoloModelStore"
Cohesion: 0.26
Nodes (6): Action, CancellationToken, IEnumerable, Task, ResolvedYoloModel, YoloModelStore

### Community 46 - "ExportPendingIntro"
Cohesion: 0.18
Nodes (11): ExportPendingIntro, BackgroundColor, Details, DetailsFontSize, DurationSeconds, LineGap, Subtitle, SubtitleFontSize (+3 more)

### Community 47 - "EncodingSettingsDto"
Cohesion: 0.18
Nodes (8): EncodingSettingsRuntime, Current, EncodingSettingsDto, AudioCodec, HardwareAcceleration, TrimAudioCodec, UseResolveSafeEncoding, VideoCodec

### Community 49 - "MP4Tools.Views"
Cohesion: 0.20
Nodes (3): MP4Tools.Views, MP4Tools, Logger

### Community 50 - "InningDetectionArtifactManifest"
Cohesion: 0.07
Nodes (27): DateTimeOffset, InningDetectionArtifactManifest, CombineMapCopyPath, CombineMapPath, CreatedLocal, DetectorOptionsPath, EventsCombinedPath, EventsGamePath (+19 more)

### Community 51 - "App.axaml.cs"
Cohesion: 0.25
Nodes (4): Application, App, MainWindow, Window

### Community 52 - ".PrependIntroAsync"
Cohesion: 0.17
Nodes (7): IProgress, Action, CancellationToken, Task, IntroVideoComposerAsync, Font, IntroVideoFontScaling

### Community 53 - "TrimView"
Cohesion: 0.22
Nodes (6): DataFormat, DragEventArgs, List, PointerPressedEventArgs, RoutedEventArgs, TrimView

### Community 55 - "InningDetectorViewModel"
Cohesion: 0.18
Nodes (9): AsyncRelayCommand, LogOperationSource, ObservableCollection, Task, InningDetectorViewModel, DetectCommand, DetectedEventLines, OperationLogSource (+1 more)

### Community 57 - "AudioEncodeView"
Cohesion: 0.33
Nodes (4): DragEventArgs, List, RoutedEventArgs, AudioEncodeView

### Community 58 - ".AddAccountAsync"
Cohesion: 0.18
Nodes (12): Channel, Action, CancellationToken, Task, YouTubeAccountService, YouTubeUploadResult, ErrorMessage, Success (+4 more)

### Community 59 - "LrfInningDetectorView"
Cohesion: 0.36
Nodes (3): DragEventArgs, RoutedEventArgs, LrfInningDetectorView

### Community 60 - "ReplaceSegmentView"
Cohesion: 0.48
Nodes (3): List, RoutedEventArgs, ReplaceSegmentView

### Community 61 - "InningDetectionResult"
Cohesion: 0.17
Nodes (12): IReadOnlyList, InningDetectionEvent, ElapsedSeconds, Kind, Label, InningDetectionResult, ArtifactHandoffPath, ArtifactSessionDirectory (+4 more)

### Community 62 - ".ApplyAsync"
Cohesion: 0.30
Nodes (7): FfmpegCommandLine, Action, CancellationToken, IReadOnlyList, Task, SegmentReplaceComposer, RemovalRange

### Community 63 - ".DetectWithResolvedLrfAsync"
Cohesion: 0.33
Nodes (6): Action, CancellationToken, IReadOnlyList, List, Task, LrfInningDetector

### Community 64 - "TrimWizardView"
Cohesion: 0.19
Nodes (8): Bitmap, CancellationTokenSource, Control, DataFormat, DragEventArgs, PointerEventArgs, PointerPressedEventArgs, TrimWizardView

### Community 66 - ".ExtractAsync"
Cohesion: 0.11
Nodes (18): IReadOnlyList, List, GameContentRefineMediaSource, Segments, GameContentSegment, GameEndSeconds, GameContentTimeline, Action (+10 more)

### Community 67 - "HalfInningDetector"
Cohesion: 0.20
Nodes (11): FrameSignals, IReadOnlyList, Rect, Rect2d, FrameSignals, HalfInningDetector, TimedSampleFrame, TimedSampleFrame (+3 more)

### Community 68 - ".TryEmbedAsync"
Cohesion: 0.33
Nodes (4): Action, CancellationToken, Task, CombineEditMapEmbedder

### Community 69 - "YouTubeAccountSettings"
Cohesion: 0.12
Nodes (12): YouTubeAccountSettings, ChannelId, ChannelTitle, DisplayName, Id, IReadOnlyList, YouTubeSettingsRuntime, Accounts (+4 more)

### Community 71 - ".BeginFfmpegOperation"
Cohesion: 0.21
Nodes (3): ConcurrentQueue, CancellationTokenSource, Task

### Community 73 - "UiBehaviorSettingsRuntime"
Cohesion: 0.29
Nodes (6): UiBehaviorSettingsRuntime, DeleteTrimSegmentsAfterTrimAndCombine, LrfInningSampleIntervalSeconds, OpenOutputFolderOnComplete, SaveInningDetectionArtifacts, WarnOnInsufficientDiskSpace

### Community 74 - ".Apply"
Cohesion: 0.11
Nodes (10): BaseballLoggerSettingsRuntime, ApiKey, IsEnabled, ServerUrl, DefaultOutputPathRuntime, BuiltinFallbackDirectory, Directory, OpenRouterSettingsRuntime (+2 more)

### Community 75 - "YouTubeAccountOption"
Cohesion: 0.29
Nodes (4): YouTubeAccountOption, DisplayName, Id, None

### Community 77 - "IntroScreenReadResult"
Cohesion: 0.06
Nodes (28): DateTime, IntroScreenReadResult, Details, EventDate, EventInfo, HomeName, HomeScore, Subtitle (+20 more)

### Community 79 - ".Build"
Cohesion: 0.13
Nodes (15): Path, Action, CancellationToken, IReadOnlyList, JsonSerializerOptions, List, Task, CombineEditMapClip (+7 more)

### Community 80 - ".TrimAndCombineAsyncInternal"
Cohesion: 0.28
Nodes (4): Bitmap, CancellationToken, List, Task

### Community 82 - ".WriteSessionAndYoutubeAsync"
Cohesion: 0.33
Nodes (6): JsonPath, YoutubeDescriptionPath, Action, CancellationToken, JsonObject, Task

### Community 83 - "ExportTrimState"
Cohesion: 0.25
Nodes (4): ExportTrimState, InputFile, OutputFolderName, StartStopRanges

### Community 84 - "ffmpeg commands"
Cohesion: 0.29
Nodes (6): Batch a folder, DaVinci Resolve audio remux (Linux), ffmpeg commands, Library entry points, Opus in MP4 (default — fast, Resolve Linux–friendly), PCM 16-bit in MOV (lossless audio)

### Community 85 - "Resolve-safe Trim (MPEG-TS roundtrip + Opus)"
Cohesion: 0.40
Nodes (4): ffmpeg passes, Library entry points, Resolve-safe Trim (MPEG-TS roundtrip + Opus), When it applies

### Community 86 - ".TrimAsync"
Cohesion: 0.32
Nodes (7): DurationLimit, Action, CancellationToken, Func, Task, DaVinciMpegTsRoundtrip, SeekTimestamp

### Community 87 - "ViewLocator"
Cohesion: 0.33
Nodes (3): IDataTemplate, Control, ViewLocator

### Community 88 - ".DetectFromSamplesAsync"
Cohesion: 0.18
Nodes (7): Action, CancellationToken, IReadOnlyList, Options, Task, Options, DetectorOptions

### Community 89 - ".ExtractFrameAtAsync"
Cohesion: 0.48
Nodes (4): Action, CancellationToken, Task, IntroFrameExtractor

### Community 90 - "Phase"
Cohesion: 0.50
Nodes (4): Phase, FieldClearing, Playing, Warmup

### Community 93 - ".RunAndLogFFMpegAsync"
Cohesion: 0.50
Nodes (3): Action, CancellationToken, Process

### Community 94 - "ArtifactSegmentInfo"
Cohesion: 0.20
Nodes (8): ArtifactSegmentInfo, ClipIndex, ContributionSeconds, GameStartSeconds, LocalStartSeconds, MediaPath, InningDetectionArtifactRuntime, Enabled

### Community 96 - "InningDetectionRecordingWriter"
Cohesion: 0.36
Nodes (4): DateTime, IReadOnlyList, JsonSerializerOptions, InningDetectionRecordingWriter

### Community 99 - "RewriteIntroView"
Cohesion: 0.53
Nodes (3): List, RoutedEventArgs, RewriteIntroView

### Community 101 - ".Run"
Cohesion: 0.40
Nodes (3): Func, Task, UiAsync

### Community 102 - "MP4ToolsUniversal"
Cohesion: 0.40
Nodes (4): Build, MP4ToolsUniversal, Safety notes, Tests

## Ambiguous Edges - Review These
- `DaVinci Resolve` → `Opus audio`  [AMBIGUOUS]
  MP4Tools/Notes/1_vs_1_working_analysis.md · relation: conceptually_related_to

## Knowledge Gaps
- **483 isolated node(s):** `None`, `Combine`, `Trim`, `RewriteIntro`, `GenerateIntro` (+478 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 715 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **12 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **What is the exact relationship between `DaVinci Resolve` and `Opus audio`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._
- **Why does `MP4ToolsLib` connect `MP4ToolsLib` to `.Pair`, `CombineFile`, `FFMpegUtils`, `RecordingJsonElapsedOffset`, `AppUserSettings`, `DrawTextPosition`, `GenerateIntroViewModel`, `TimeRange`, `YoloOnnxDetector`, `.GetTempPath`, `InvalidOperationException`, `AudioEncodeViewModel`, `.CreateAsync`, `StreamProbeInfo`, `YoloModelStore`, `EncodingSettingsDto`, `MP4Tools.Views`, `App.axaml.cs`, `.PrependIntroAsync`, `InningDetectionResult`, `.DetectWithResolvedLrfAsync`, `.AppendMp4ToTsAudioOptions`, `.ExtractAsync`, `.TryEmbedAsync`, `IntroScreenReadResult`, `.Build`, `.ExtractFrameAtAsync`, `ArtifactSegmentInfo`, `InningDetectionRecordingWriter`, `.FormatHalfInning`?**
  _High betweenness centrality (0.199) - this node is a cross-community bridge._
- **Why does `CombineViewModel` connect `CombineViewModel` to `CombineFile`, `.HasFilePayload`, `.Log`, `.ScheduleEdgeDurationRefresh`, `WizardViewModel`, `ReplaceSegmentViewModel`, `TrimWizardViewModel`, `YouTubeAccountOption`, `WizardView`, `GenerateIntroViewModel`, `.RebuildEndSkipRangesAndClamp`, `TimeRange`, `InningDetectorViewModel`, `CombineView`, `YesNoConfirmWindow`, `MP4ToolsLib`?**
  _High betweenness centrality (0.176) - this node is a cross-community bridge._
- **Why does `TrimViewModel` connect `TrimViewModel` to `.SetFile`, `ReplaceSegmentRange`, `.BeginFfmpegOperation`, `.TrimAndCombineAsyncInternal`, `.ReadFileInfoAsync`, `TimeRange`, `.GetTempPath`, `ExportTrimState`, `.RebuildDraftTimePickersAndClamp`, `InningDetectorViewModel`, `ExportReplaceSegmentState`, `StartStopRange`, `MP4ToolsLib`?**
  _High betweenness centrality (0.078) - this node is a cross-community bridge._
- **What connects `None`, `Combine`, `Trim` to the rest of the system?**
  _483 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `.Pair` be split into smaller, more focused modules?**
  _Cohesion score 0.13793103448275862 - nodes in this community are weakly interconnected._
- **Should `CombineFile` be split into smaller, more focused modules?**
  _Cohesion score 0.10752688172043011 - nodes in this community are weakly interconnected._