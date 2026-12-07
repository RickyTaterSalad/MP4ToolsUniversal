# Graph Report - MP4ToolsUniversal  (2026-12-07)

## Corpus Check
- 108 files · ~62,019 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 1760 nodes · 3573 edges · 86 communities (75 shown, 10 thin omitted)
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 110 edges (avg confidence: 0.83)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `6e1b483e`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- .Pair
- CombineFile
- .HasFilePayload
- Task
- FFMpegUtils
- CombineViewModel
- RecordingJsonElapsedOffset
- TrimViewModel
- ReplaceSegmentViewModel
- AppUserSettings
- WizardView
- Resolve MP4 Compatibility
- DrawTextUtils
- MP4Tools.csproj
- MainWindowViewModel
- GenerateIntroViewModel
- .OnPropertyChanged
- TimeRange
- CombineEditMap
- .Combine
- BoxScoreUploader
- RewriteIntroViewModel
- YoloOnnxDetector
- PendingIntroSpec
- CombineView
- OptionsViewModel
- ExportReplaceSegmentState
- AudioEncodeViewModel
- StartStopRange
- .WriteSessionAndYoutubeAsync
- MP4ToolsLib
- LogViewModel
- .SetFile
- MP4ViewModelBase
- ModifiedRecordingUploader
- InningDetectorView
- InningDetectionArtifactSession
- StreamProbeInfo
- WizardViewModel
- .Build
- LrfInningDetectorViewModel
- Options
- HalfInningDetector
- .ApplyAsync
- UserControl
- .EnsureDetectorModelAsync
- ExportPendingIntro
- .Apply
- InningDetectorViewModel
- MP4Tools.ViewModels
- InningDetectionArtifactManifest
- MP4Tools
- RewriteIntroView
- TrimView
- .PrependIntroAsync
- ExportTrimState
- .ImportReplaceFile
- AudioEncodeView
- .UploadToYouTubeIfNeededAsync
- LrfInningDetectorView
- ReplaceSegmentView
- .TrimAsync
- .FormatHalfInning
- .DetectCoreAsync
- .FindEarliestBatterStartInSamples
- IReadOnlyList
- .ExtractAsync
- RelayCommand
- .Log
- YouTubeAccountSettings
- .ScheduleEdgeDurationRefresh
- .BeginFfmpegOperation
- CombineEditMapIO
- UiBehaviorSettingsRuntime
- BaseballLoggerSettingsRuntime
- YouTubeAccountOption
- export_baseballcv_onnx.sh
- IntroScreenReadResult
- .CombineInternal
- App.axaml.cs
- YesNoConfirmWindow
- Phase
- .PickRefineBatterRunStart
- ffmpeg commands
- Resolve-safe Trim (MPEG-TS roundtrip + Opus)

## God Nodes (most connected - your core abstractions)
1. `CombineViewModel` - 126 edges
2. `MP4ToolsLib` - 67 edges
3. `ReplaceSegmentViewModel` - 56 edges
4. `TrimViewModel` - 53 edges
5. `Options` - 46 edges
6. `GenerateIntroViewModel` - 45 edges
7. `OptionsViewModel` - 43 edges
8. `HalfInningDetector` - 38 edges
9. `RewriteIntroViewModel` - 36 edges
10. `InningDetectionArtifactManifest` - 35 edges

## Surprising Connections (you probably didn't know these)
- `CombineViewModel` --references--> `CombineFile`  [EXTRACTED]
  MP4Tools/ViewModels/CombineViewModel.cs → MP4ToolsLib/CombineFile.cs
- `CombineViewModel` --references--> `CombineFileSortMode`  [EXTRACTED]
  MP4Tools/ViewModels/CombineViewModel.cs → MP4ToolsLib/CombineFile.cs
- `CombineViewModel` --references--> `TimeRange`  [EXTRACTED]
  MP4Tools/ViewModels/CombineViewModel.cs → MP4ToolsLib/TimeRange.cs
- `ReplaceSegmentViewModel` --references--> `TimeRange`  [EXTRACTED]
  MP4Tools/ViewModels/ReplaceSegmentViewModel.cs → MP4ToolsLib/TimeRange.cs
- `ExportTrimState` --references--> `StartStopRange`  [EXTRACTED]
  MP4Tools/ViewModels/TrimViewModel.cs → MP4ToolsLib/Ranges.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **DaVinci Resolve crash mux/timing factors in 1.mp4** — mp4tools_notes_1_vs_1_working_analysis_1_mp4, mp4tools_notes_1_vs_1_working_analysis_ctts_box, mp4tools_notes_1_vs_1_working_analysis_edit_list, mp4tools_notes_1_vs_1_working_analysis_open_gop, mp4tools_notes_1_vs_1_working_analysis_broken_mp4_timeline, mp4tools_notes_1_vs_1_working_analysis_davinci_resolve [EXTRACTED 1.00]
- **Resolve-safe re-encode remediation path** — mp4tools_notes_1_vs_1_working_analysis_libx265_reencode, mp4tools_notes_1_vs_1_working_analysis_1_working_mp4, mp4tools_notes_1_vs_1_working_analysis_ffmpeg, mp4tools_notes_1_vs_1_working_analysis_hevc_main_8bit [EXTRACTED 1.00]
- **1.mp4 vs 1_working.mp4 container contrast** — mp4tools_notes_1_vs_1_working_analysis_1_mp4, mp4tools_notes_1_vs_1_working_analysis_1_working_mp4, mp4tools_notes_1_vs_1_working_analysis_ctts_box, mp4tools_notes_1_vs_1_working_analysis_colr_box, mp4tools_notes_1_vs_1_working_analysis_hevc_main_10, mp4tools_notes_1_vs_1_working_analysis_hevc_main_8bit [EXTRACTED 1.00]

## Communities (86 total, 10 thin omitted)

### Community 0 - ".Pair"
Cohesion: 0.15
Nodes (8): ICollection, DaVinciOutputEncoding, IEnumerable, FfmpegArguments, FfmpegOption, IsSkipped, ICollection, LegacyFastEncoding

### Community 1 - "CombineFile"
Cohesion: 0.11
Nodes (11): IEnumerable, IReadOnlyList, SelectionChangedEventArgs, IEnumerable, IReadOnlyList, List, CombineFile, Name (+3 more)

### Community 2 - ".HasFilePayload"
Cohesion: 0.18
Nodes (8): IDataTransfer, HashSet, IReadOnlyList, Task, FileDropHelper, DragEventArgs, DragEventArgs, DragEventArgs

### Community 3 - "Task"
Cohesion: 0.21
Nodes (3): CancellationToken, JsonNode, Task

### Community 4 - "FFMpegUtils"
Cohesion: 0.14
Nodes (17): audio, height, Lazy, Action, CancellationToken, HashSet, JsonElement, Process (+9 more)

### Community 5 - "CombineViewModel"
Cohesion: 0.05
Nodes (33): ConcurrentDictionary, AsyncRelayCommand, DateTime, LogOperationSource, ObservableCollection, RelayCommand, CombineViewModel, CanCombine (+25 more)

### Community 6 - "RecordingJsonElapsedOffset"
Cohesion: 0.14
Nodes (15): Elapsed, DateTime, FileUtils, Action, CancellationToken, DateTime, HashSet, JsonNode (+7 more)

### Community 7 - "TrimViewModel"
Cohesion: 0.06
Nodes (30): AsyncRelayCommand, IReadOnlyList, LogOperationSource, ObservableCollection, RelayCommand, TimeSpan, TrimViewModel, AddTimeRangeCommand (+22 more)

### Community 8 - "ReplaceSegmentViewModel"
Cohesion: 0.07
Nodes (25): AsyncRelayCommand, IReadOnlyList, List, LogOperationSource, ObservableCollection, RelayCommand, TimeSpan, ReplaceSegmentViewModel (+17 more)

### Community 9 - "AppUserSettings"
Cohesion: 0.10
Nodes (21): JsonSerializerOptions, List, AppSettingsStore, Current, SettingsFilePath, AppUserSettings, BaseballLoggerApiKey, BaseballLoggerServerUrl (+13 more)

### Community 10 - "WizardView"
Cohesion: 0.10
Nodes (16): DispatcherTimer, DragEventArgs, EventArgs, IPointer, IReadOnlyList, List, ListBoxItem, Point (+8 more)

### Community 11 - "Resolve MP4 Compatibility"
Cohesion: 0.22
Nodes (16): 1.mp4, 1_working.mp4, B-frames, Broken MP4 timeline, colr box, ctts box, DaVinci Resolve, Edit list (+8 more)

### Community 12 - "DrawTextUtils"
Cohesion: 0.24
Nodes (7): IReadOnlyList, DrawTextPositionOption, DisplayName, Value, DrawTextUtils, DrawTextPositionOptions, DrawTextPositions

### Community 13 - "MP4Tools.csproj"
Cohesion: 0.10
Nodes (18): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, Avalonia (12.2.1), Avalonia.Desktop (12.2.1), Avalonia.Fonts.Inter (12.2.1), Avalonia.Themes.Simple (12.2.1) (+10 more)

### Community 14 - "MainWindowViewModel"
Cohesion: 0.10
Nodes (17): AiViewModel, InningDetectorViewModel, LrfInningDetectorViewModel, EditViewModel, AudioEncodeViewModel, ReplaceSegmentViewModel, RewriteIntroViewModel, MainWindowViewModel (+9 more)

### Community 15 - "GenerateIntroViewModel"
Cohesion: 0.05
Nodes (34): AsyncRelayCommand, Bitmap, CancellationToken, CancellationTokenSource, IReadOnlyList, LogOperationSource, RelayCommand, Task (+26 more)

### Community 17 - "TimeRange"
Cohesion: 0.10
Nodes (16): Guid, INotifyPropertyChanged, PropertyChangedEventArgs, ReplaceSegmentRange, EndSeconds, HasReplacement, Id, IsValid (+8 more)

### Community 18 - "CombineEditMap"
Cohesion: 0.09
Nodes (22): Path, DateTimeOffset, IReadOnlyList, List, CombineEditMap, Clips, CombineMapPath, CreatedUtc (+14 more)

### Community 19 - ".Combine"
Cohesion: 0.10
Nodes (13): CheckResult, ConcurrentQueue, EndSeconds, Estimate, Task, DiskSpaceWarning, IEnumerable, CheckResult (+5 more)

### Community 20 - "BoxScoreUploader"
Cohesion: 0.12
Nodes (16): HttpClient, Action, CancellationToken, JsonElement, Task, Uri, BoxScoreSessionCreator, CreateBoxScoreSessionRequest (+8 more)

### Community 21 - "RewriteIntroViewModel"
Cohesion: 0.08
Nodes (21): AsyncRelayCommand, DateTime, IReadOnlyList, LogOperationSource, RewriteIntroViewModel, CanReadIntro, CanRewrite, EventDate (+13 more)

### Community 22 - "YoloOnnxDetector"
Cohesion: 0.11
Nodes (21): DenseTensor, IDisposable, InferenceSession, HashSet, IReadOnlyList, List, Mat, Rect (+13 more)

### Community 23 - "PendingIntroSpec"
Cohesion: 0.11
Nodes (15): PendingIntroSpec, BackgroundColor, Details, DetailsFontSize, DisplaySummary, DurationSeconds, HasContent, LineGap (+7 more)

### Community 24 - "CombineView"
Cohesion: 0.08
Nodes (19): KeyEventArgs, DispatcherTimer, EventArgs, IPointer, IReadOnlyList, List, ListBoxItem, Point (+11 more)

### Community 25 - "OptionsViewModel"
Cohesion: 0.12
Nodes (7): CancellationTokenSource, ObservableCollection, OptionsViewModel, ApiKeyPasswordChar, OpenRouterApiKeyPasswordChar, SettingsFilePathDisplay, YouTubeAccounts

### Community 26 - "ExportReplaceSegmentState"
Cohesion: 0.11
Nodes (18): List, ExportReplaceSegmentRange, End, Label, PendingIntro, ReplaceWithText, Start, ExportReplaceSegmentState (+10 more)

### Community 27 - "AudioEncodeViewModel"
Cohesion: 0.07
Nodes (21): AsyncRelayCommand, CancellationToken, IReadOnlyList, LogOperationSource, Task, AudioEncodeViewModel, AudioTargetOptions, EncodeCommand (+13 more)

### Community 28 - "StartStopRange"
Cohesion: 0.12
Nodes (14): DrawTextPosition, BottomLeft, BottomRight, TopLeft, TopRight, StartStopRange, EndRange, EndRangeDisplay (+6 more)

### Community 29 - ".WriteSessionAndYoutubeAsync"
Cohesion: 0.13
Nodes (14): JsonPath, YoutubeDescriptionPath, Action, CancellationToken, DateTime, IReadOnlyList, JsonObject, JsonSerializerOptions (+6 more)

### Community 30 - "MP4ToolsLib"
Cohesion: 0.11
Nodes (6): MP4Tools.Services, MP4ToolsLib, FolderOpener, CombineEditMapEmbedder, IntroTitleCardClassifier, IntroFrameExtractor

### Community 31 - "LogViewModel"
Cohesion: 0.06
Nodes (27): LogOperationSource, AudioEncode, Combine, GenerateIntro, InningDetector, LrfInningDetector, None, ReplaceSegment (+19 more)

### Community 33 - "MP4ViewModelBase"
Cohesion: 0.11
Nodes (14): IAsyncRelayCommand, EventArgs, Process, Task, MP4ViewModelBase, CanClear, CanStop, ClearCommand (+6 more)

### Community 34 - "ModifiedRecordingUploader"
Cohesion: 0.20
Nodes (7): Action, CancellationToken, JsonElement, Task, Uri, ModifiedRecordingUploader, UploadRevisionResult

### Community 35 - "InningDetectorView"
Cohesion: 0.38
Nodes (3): DragEventArgs, RoutedEventArgs, InningDetectorView

### Community 36 - "InningDetectionArtifactSession"
Cohesion: 0.09
Nodes (22): Action, CancellationToken, IReadOnlyList, JsonSerializerOptions, List, Rect2d, Task, InningDetectionArtifactSession (+14 more)

### Community 37 - "StreamProbeInfo"
Cohesion: 0.14
Nodes (12): StreamProbeInfo, BitDepth, ChannelLayout, Channels, CodecName, CodecType, FrameRate, Height (+4 more)

### Community 38 - "WizardViewModel"
Cohesion: 0.12
Nodes (11): Bitmap, CancellationToken, CancellationTokenSource, NotifyCollectionChangedEventArgs, PropertyChangedEventArgs, RelayCommand, Task, WizardViewModel (+3 more)

### Community 39 - ".Build"
Cohesion: 0.18
Nodes (8): FfmpegCommandLine, Action, CancellationToken, Task, Action, CancellationToken, Task, IntroVideoFontScaling

### Community 40 - "LrfInningDetectorViewModel"
Cohesion: 0.17
Nodes (10): AsyncRelayCommand, LogOperationSource, ObservableCollection, Task, LrfInningDetectorViewModel, DetectCommand, DetectedEventLines, MatchedLrfLines (+2 more)

### Community 41 - "Options"
Cohesion: 0.05
Nodes (42): Options, AnalysisWidth, AssumeTopFirstAtGameStart, BatterApproachRoi, BatterBoxRoi, ConfidenceThreshold, EmptyFieldHoldSeconds, FieldRoi (+34 more)

### Community 42 - "HalfInningDetector"
Cohesion: 0.19
Nodes (10): IRefineMediaSource, Action, CancellationToken, List, Task, TimeSpan, HalfInningDetector, IRefineMediaSource (+2 more)

### Community 43 - ".ApplyAsync"
Cohesion: 0.19
Nodes (9): Action, CancellationToken, IReadOnlyList, Task, RemovalRange, SegmentReplaceComposer, Action, TempPathHelper (+1 more)

### Community 44 - "UserControl"
Cohesion: 0.20
Nodes (7): AiView, EditView, List, RoutedEventArgs, GenerateIntroView, OptionsView, UserControl

### Community 45 - ".EnsureDetectorModelAsync"
Cohesion: 0.28
Nodes (6): Action, CancellationToken, IEnumerable, Task, ResolvedYoloModel, YoloModelStore

### Community 46 - "ExportPendingIntro"
Cohesion: 0.18
Nodes (11): ExportPendingIntro, BackgroundColor, Details, DetailsFontSize, DurationSeconds, LineGap, Subtitle, SubtitleFontSize (+3 more)

### Community 47 - ".Apply"
Cohesion: 0.10
Nodes (14): DefaultOutputPathRuntime, BuiltinFallbackDirectory, Directory, EncodingSettingsRuntime, Current, OpenRouterSettingsRuntime, ApiKey, Model (+6 more)

### Community 48 - "InningDetectorViewModel"
Cohesion: 0.18
Nodes (9): AsyncRelayCommand, LogOperationSource, ObservableCollection, Task, InningDetectorViewModel, DetectCommand, DetectedEventLines, OperationLogSource (+1 more)

### Community 50 - "InningDetectionArtifactManifest"
Cohesion: 0.06
Nodes (35): DateTimeOffset, ArtifactSegmentInfo, ClipIndex, ContributionSeconds, GameStartSeconds, LocalStartSeconds, MediaPath, InningDetectionArtifactManifest (+27 more)

### Community 51 - "MP4Tools"
Cohesion: 0.15
Nodes (7): AppBuilder, Control, MP4Tools, IDataTemplate, Program, ViewLocator, STAThread

### Community 52 - "RewriteIntroView"
Cohesion: 0.53
Nodes (3): List, RoutedEventArgs, RewriteIntroView

### Community 53 - "TrimView"
Cohesion: 0.22
Nodes (6): DataFormat, DragEventArgs, List, PointerPressedEventArgs, RoutedEventArgs, TrimView

### Community 54 - ".PrependIntroAsync"
Cohesion: 0.24
Nodes (6): IProgress, Action, CancellationToken, Task, IntroVideoComposerAsync, Font

### Community 55 - "ExportTrimState"
Cohesion: 0.33
Nodes (4): ExportTrimState, InputFile, OutputFolderName, StartStopRanges

### Community 57 - "AudioEncodeView"
Cohesion: 0.33
Nodes (4): DragEventArgs, List, RoutedEventArgs, AudioEncodeView

### Community 58 - ".UploadToYouTubeIfNeededAsync"
Cohesion: 0.17
Nodes (12): Channel, Action, CancellationToken, Task, YouTubeAccountService, YouTubeUploadResult, ErrorMessage, Success (+4 more)

### Community 59 - "LrfInningDetectorView"
Cohesion: 0.36
Nodes (3): DragEventArgs, RoutedEventArgs, LrfInningDetectorView

### Community 60 - "ReplaceSegmentView"
Cohesion: 0.48
Nodes (3): List, RoutedEventArgs, ReplaceSegmentView

### Community 61 - ".TrimAsync"
Cohesion: 0.24
Nodes (6): Func, Action, CancellationToken, Task, DaVinciMpegTsRoundtrip, MpegTsVideoBitstream

### Community 63 - ".DetectCoreAsync"
Cohesion: 0.16
Nodes (16): IReadOnlyList, InningDetectionResult, ArtifactHandoffPath, ArtifactSessionDirectory, Events, OutputJsonPath, OutputYoutubeDescriptionPath, VideoPath (+8 more)

### Community 64 - ".FindEarliestBatterStartInSamples"
Cohesion: 0.40
Nodes (3): TimedSampleFrame, Mat, Vec3b

### Community 65 - "IReadOnlyList"
Cohesion: 0.30
Nodes (6): FrameSignals, IReadOnlyList, Rect, Rect2d, FrameSignals, DetectedObject

### Community 66 - ".ExtractAsync"
Cohesion: 0.12
Nodes (16): IReadOnlyList, List, GameContentRefineMediaSource, GameContentSegment, GameEndSeconds, GameContentTimeline, Action, CancellationToken (+8 more)

### Community 69 - "YouTubeAccountSettings"
Cohesion: 0.12
Nodes (11): YouTubeAccountSettings, ChannelId, ChannelTitle, DisplayName, Id, IReadOnlyList, YouTubeSettingsRuntime, Accounts (+3 more)

### Community 71 - ".BeginFfmpegOperation"
Cohesion: 0.24
Nodes (3): CancellationToken, CancellationTokenSource, Task

### Community 72 - "CombineEditMapIO"
Cohesion: 0.33
Nodes (5): Action, CancellationToken, JsonSerializerOptions, Task, CombineEditMapIO

### Community 73 - "UiBehaviorSettingsRuntime"
Cohesion: 0.29
Nodes (6): UiBehaviorSettingsRuntime, DeleteTrimSegmentsAfterTrimAndCombine, LrfInningSampleIntervalSeconds, OpenOutputFolderOnComplete, SaveInningDetectionArtifacts, WarnOnInsufficientDiskSpace

### Community 74 - "BaseballLoggerSettingsRuntime"
Cohesion: 0.33
Nodes (4): BaseballLoggerSettingsRuntime, ApiKey, IsEnabled, ServerUrl

### Community 75 - "YouTubeAccountOption"
Cohesion: 0.29
Nodes (4): YouTubeAccountOption, DisplayName, Id, None

### Community 77 - "IntroScreenReadResult"
Cohesion: 0.06
Nodes (28): DateTime, IntroScreenReadResult, Details, EventDate, EventInfo, HomeName, HomeScore, Subtitle (+20 more)

### Community 78 - ".CombineInternal"
Cohesion: 0.15
Nodes (8): IReadOnlyDictionary, List, Action, CancellationToken, List, Task, ICollection, MpegTsConcatAudio

### Community 79 - "App.axaml.cs"
Cohesion: 0.25
Nodes (4): Application, App, MainWindow, Window

### Community 81 - "Phase"
Cohesion: 0.50
Nodes (4): Phase, FieldClearing, Playing, Warmup

### Community 82 - ".PickRefineBatterRunStart"
Cohesion: 0.50
Nodes (3): Confidence, InBox, Time

### Community 84 - "ffmpeg commands"
Cohesion: 0.29
Nodes (6): Batch a folder, DaVinci Resolve audio remux (Linux), ffmpeg commands, Library entry points, Opus in MP4 (default — fast, Resolve Linux–friendly), PCM 16-bit in MOV (lossless audio)

### Community 85 - "Resolve-safe Trim (MPEG-TS roundtrip + Opus)"
Cohesion: 0.40
Nodes (4): ffmpeg passes, Library entry points, Resolve-safe Trim (MPEG-TS roundtrip + Opus), When it applies

## Ambiguous Edges - Review These
- `DaVinci Resolve` → `Opus audio`  [AMBIGUOUS]
  MP4Tools/Notes/1_vs_1_working_analysis.md · relation: conceptually_related_to

## Knowledge Gaps
- **458 isolated node(s):** `None`, `Combine`, `Trim`, `RewriteIntro`, `GenerateIntro` (+453 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 670 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **10 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **What is the exact relationship between `DaVinci Resolve` and `Opus audio`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._
- **Why does `MP4ToolsLib` connect `MP4ToolsLib` to `.Pair`, `CombineFile`, `FFMpegUtils`, `RecordingJsonElapsedOffset`, `DrawTextUtils`, `GenerateIntroViewModel`, `TimeRange`, `CombineEditMap`, `.Combine`, `BoxScoreUploader`, `YoloOnnxDetector`, `AudioEncodeViewModel`, `StartStopRange`, `.WriteSessionAndYoutubeAsync`, `ModifiedRecordingUploader`, `StreamProbeInfo`, `.Build`, `.ApplyAsync`, `.EnsureDetectorModelAsync`, `.Apply`, `MP4Tools.ViewModels`, `InningDetectionArtifactManifest`, `MP4Tools`, `.PrependIntroAsync`, `.TrimAsync`, `.FormatHalfInning`, `.DetectCoreAsync`, `.ExtractAsync`, `IntroScreenReadResult`, `.CombineInternal`, `App.axaml.cs`?**
  _High betweenness centrality (0.215) - this node is a cross-community bridge._
- **Why does `CombineViewModel` connect `CombineViewModel` to `CombineFile`, `Task`, `RecordingJsonElapsedOffset`, `ReplaceSegmentViewModel`, `WizardView`, `MainWindowViewModel`, `GenerateIntroViewModel`, `.OnPropertyChanged`, `TimeRange`, `.Combine`, `CombineView`, `.SetFile`, `WizardViewModel`, `InningDetectorViewModel`, `MP4Tools.ViewModels`, `.UploadToYouTubeIfNeededAsync`, `.ScheduleEdgeDurationRefresh`, `YouTubeAccountOption`, `.CombineInternal`, `YesNoConfirmWindow`, `.BuildGameInfoOutputFileName`?**
  _High betweenness centrality (0.214) - this node is a cross-community bridge._
- **Why does `ReplaceSegmentViewModel` connect `ReplaceSegmentViewModel` to `.SetFile`, `CombineViewModel`, `.ApplyAsync`, `GenerateIntroViewModel`, `.OnPropertyChanged`, `TimeRange`, `InningDetectorViewModel`, `PendingIntroSpec`, `.ImportReplaceFile`, `ExportReplaceSegmentState`, `MP4ToolsLib`?**
  _High betweenness centrality (0.072) - this node is a cross-community bridge._
- **What connects `None`, `Combine`, `Trim` to the rest of the system?**
  _458 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `CombineFile` be split into smaller, more focused modules?**
  _Cohesion score 0.11494252873563218 - nodes in this community are weakly interconnected._
- **Should `FFMpegUtils` be split into smaller, more focused modules?**
  _Cohesion score 0.14304993252361672 - nodes in this community are weakly interconnected._