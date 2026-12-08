# Graph Report - MP4ToolsUniversal  (2026-12-08)

## Corpus Check
- 108 files · ~62,216 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 1765 nodes · 3581 edges · 89 communities (78 shown, 10 thin omitted)
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 110 edges (avg confidence: 0.83)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `291e879a`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- .PrependIntroAsync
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
- MainWindowViewModel
- GenerateIntroViewModel
- .RebuildEndSkipRangesAndClamp
- TimeRange
- CombineEditMap
- .ApplyAsync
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
- ReplaceSegmentRange
- LrfInningDetectorViewModel
- Options
- .DetectFromSamplesAsync
- .InsertVideoAtFront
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
- .UpdateReorderVisuals
- ExportTrimState
- .ImportReplaceFile
- AudioEncodeView
- .UploadAsync
- LrfInningDetectorView
- ReplaceSegmentView
- InningDetectionResult
- .FormatHalfInning
- .DetectCoreAsync
- EventInfoDefaultsWindow
- HalfInningDetector
- .ExtractAsync
- .Build
- YouTubeAccountSettings
- .ScheduleEdgeDurationRefresh
- .BeginFfmpegOperation
- CombineEditMapIO
- UiBehaviorSettingsRuntime
- BaseballLoggerSettingsRuntime
- YouTubeAccountOption
- export_baseballcv_onnx.sh
- IntroScreenReadResult
- .OpenContainingFolderIfExists
- ArtifactSegmentInfo
- YesNoConfirmWindow
- Phase
- .PickRefineBatterRunStart
- GenerateIntroView
- ffmpeg commands
- Resolve-safe Trim (MPEG-TS roundtrip + Opus)
- InningDetectionRecordingWriter
- ViewLocator
- .ApplyFrom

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

## Communities (89 total, 10 thin omitted)

### Community 0 - ".PrependIntroAsync"
Cohesion: 0.05
Nodes (40): Func, IProgress, Action, CancellationToken, List, Task, Action, CancellationToken (+32 more)

### Community 1 - "CombineFile"
Cohesion: 0.14
Nodes (10): PointerPressedEventArgs, SelectionChangedEventArgs, IEnumerable, IReadOnlyList, List, CombineFile, Name, CombineFileSortMode (+2 more)

### Community 2 - ".HasFilePayload"
Cohesion: 0.17
Nodes (8): IDataTransfer, HashSet, IReadOnlyList, Task, FileDropHelper, DragEventArgs, DragEventArgs, DragEventArgs

### Community 3 - ".Log"
Cohesion: 0.22
Nodes (5): Exception, IReadOnlyDictionary, CancellationToken, JsonNode, Task

### Community 4 - "FFMpegUtils"
Cohesion: 0.14
Nodes (17): audio, height, Lazy, Action, CancellationToken, HashSet, JsonElement, Process (+9 more)

### Community 5 - "CombineViewModel"
Cohesion: 0.05
Nodes (34): ConcurrentDictionary, AsyncRelayCommand, DateTime, List, LogOperationSource, ObservableCollection, RelayCommand, CombineViewModel (+26 more)

### Community 6 - "RecordingJsonElapsedOffset"
Cohesion: 0.14
Nodes (15): Elapsed, DateTime, FileUtils, Action, CancellationToken, DateTime, HashSet, JsonNode (+7 more)

### Community 7 - "TrimViewModel"
Cohesion: 0.06
Nodes (30): AsyncRelayCommand, IReadOnlyList, LogOperationSource, ObservableCollection, RelayCommand, TimeSpan, TrimViewModel, AddTimeRangeCommand (+22 more)

### Community 8 - "ReplaceSegmentViewModel"
Cohesion: 0.08
Nodes (24): AsyncRelayCommand, IReadOnlyList, LogOperationSource, ObservableCollection, RelayCommand, TimeSpan, ReplaceSegmentViewModel, AddSegmentCommand (+16 more)

### Community 9 - "AppUserSettings"
Cohesion: 0.10
Nodes (21): JsonSerializerOptions, List, AppSettingsStore, Current, SettingsFilePath, AppUserSettings, BaseballLoggerApiKey, BaseballLoggerServerUrl (+13 more)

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
Cohesion: 0.10
Nodes (18): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, Avalonia (12.2.1), Avalonia.Desktop (12.2.1), Avalonia.Fonts.Inter (12.2.1), Avalonia.Themes.Simple (12.2.1) (+10 more)

### Community 14 - "MainWindowViewModel"
Cohesion: 0.10
Nodes (17): AiViewModel, InningDetectorViewModel, LrfInningDetectorViewModel, EditViewModel, AudioEncodeViewModel, ReplaceSegmentViewModel, RewriteIntroViewModel, MainWindowViewModel (+9 more)

### Community 15 - "GenerateIntroViewModel"
Cohesion: 0.05
Nodes (34): AsyncRelayCommand, Bitmap, CancellationToken, CancellationTokenSource, IReadOnlyList, LogOperationSource, RelayCommand, Task (+26 more)

### Community 17 - "TimeRange"
Cohesion: 0.18
Nodes (7): INotifyPropertyChanged, IReadOnlyList, TimeRange, Hours, Minutes, Range, TotalSeconds

### Community 18 - "CombineEditMap"
Cohesion: 0.14
Nodes (13): DateTimeOffset, CombineEditMap, Clips, CombineMapPath, CreatedUtc, EndKeepSeconds, IntroApplied, IntroDurationSeconds (+5 more)

### Community 19 - ".ApplyAsync"
Cohesion: 0.09
Nodes (15): CheckResult, EndSeconds, Estimate, Task, DiskSpaceWarning, List, IEnumerable, CheckResult (+7 more)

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
Cohesion: 0.18
Nodes (8): DispatcherTimer, IPointer, IReadOnlyList, List, PointerCaptureLostEventArgs, PointerReleasedEventArgs, RoutedEventArgs, CombineView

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
Cohesion: 0.16
Nodes (9): StartStopRange, EndRange, EndRangeDisplay, HasEndBound, InputPath, Label, SelectedDrawTextPosition, SourceFileName (+1 more)

### Community 29 - ".WriteSessionAndYoutubeAsync"
Cohesion: 0.33
Nodes (6): JsonPath, YoutubeDescriptionPath, Action, CancellationToken, JsonObject, Task

### Community 30 - "MP4ToolsLib"
Cohesion: 0.11
Nodes (5): MP4Tools.Services, MP4ToolsLib, CombineEditMapEmbedder, IntroTitleCardClassifier, IntroFrameExtractor

### Community 31 - "LogViewModel"
Cohesion: 0.07
Nodes (25): ConcurrentQueue, LogOperationSource, AudioEncode, Combine, GenerateIntro, InningDetector, LrfInningDetector, None (+17 more)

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
Cohesion: 0.10
Nodes (12): Bitmap, CancellationToken, CancellationTokenSource, NotifyCollectionChangedEventArgs, PropertyChangedEventArgs, RelayCommand, Task, WizardViewModel (+4 more)

### Community 39 - "ReplaceSegmentRange"
Cohesion: 0.15
Nodes (9): Guid, PropertyChangedEventArgs, ReplaceSegmentRange, EndSeconds, HasReplacement, Id, IsValid, ReplacementStatus (+1 more)

### Community 40 - "LrfInningDetectorViewModel"
Cohesion: 0.17
Nodes (10): AsyncRelayCommand, LogOperationSource, ObservableCollection, Task, LrfInningDetectorViewModel, DetectCommand, DetectedEventLines, MatchedLrfLines (+2 more)

### Community 41 - "Options"
Cohesion: 0.05
Nodes (42): Options, AnalysisWidth, AssumeTopFirstAtGameStart, BatterApproachRoi, BatterBoxRoi, ConfidenceThreshold, EmptyFieldHoldSeconds, FieldRoi (+34 more)

### Community 42 - ".DetectFromSamplesAsync"
Cohesion: 0.21
Nodes (6): IRefineMediaSource, Action, CancellationToken, List, Task, TimeSpan

### Community 44 - "UserControl"
Cohesion: 0.14
Nodes (7): AiView, EditView, EventArgs, LogView, OptionsView, UserControl, VisualTreeAttachmentEventArgs

### Community 45 - ".EnsureDetectorModelAsync"
Cohesion: 0.28
Nodes (6): Action, CancellationToken, IEnumerable, Task, ResolvedYoloModel, YoloModelStore

### Community 46 - "ExportPendingIntro"
Cohesion: 0.18
Nodes (11): ExportPendingIntro, BackgroundColor, Details, DetailsFontSize, DurationSeconds, LineGap, Subtitle, SubtitleFontSize (+3 more)

### Community 47 - ".Apply"
Cohesion: 0.11
Nodes (14): DefaultOutputPathRuntime, BuiltinFallbackDirectory, Directory, EncodingSettingsRuntime, Current, OpenRouterSettingsRuntime, ApiKey, Model (+6 more)

### Community 48 - "InningDetectorViewModel"
Cohesion: 0.18
Nodes (9): AsyncRelayCommand, LogOperationSource, ObservableCollection, Task, InningDetectorViewModel, DetectCommand, DetectedEventLines, OperationLogSource (+1 more)

### Community 50 - "InningDetectionArtifactManifest"
Cohesion: 0.07
Nodes (27): DateTimeOffset, InningDetectionArtifactManifest, CombineMapCopyPath, CombineMapPath, CreatedLocal, DetectorOptionsPath, EventsCombinedPath, EventsGamePath (+19 more)

### Community 51 - "MP4Tools"
Cohesion: 0.18
Nodes (7): AppBuilder, Application, MP4Tools, App, Logger, Program, STAThread

### Community 52 - "RewriteIntroView"
Cohesion: 0.53
Nodes (3): List, RoutedEventArgs, RewriteIntroView

### Community 53 - "TrimView"
Cohesion: 0.22
Nodes (6): DataFormat, DragEventArgs, List, PointerPressedEventArgs, RoutedEventArgs, TrimView

### Community 54 - ".UpdateReorderVisuals"
Cohesion: 0.23
Nodes (5): EventArgs, ListBoxItem, Point, PointerEventArgs, ScrollViewer

### Community 55 - "ExportTrimState"
Cohesion: 0.20
Nodes (4): ExportTrimState, InputFile, OutputFolderName, StartStopRanges

### Community 57 - "AudioEncodeView"
Cohesion: 0.29
Nodes (4): DragEventArgs, List, RoutedEventArgs, AudioEncodeView

### Community 58 - ".UploadAsync"
Cohesion: 0.19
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

### Community 63 - ".DetectCoreAsync"
Cohesion: 0.23
Nodes (9): Options, Action, CancellationToken, IReadOnlyList, List, Task, LrfInningDetector, Options (+1 more)

### Community 64 - "EventInfoDefaultsWindow"
Cohesion: 0.23
Nodes (5): KeyEventArgs, RoutedEventArgs, SelectionChangedEventArgs, EventInfoDefaultsWindow, TappedEventArgs

### Community 65 - "HalfInningDetector"
Cohesion: 0.19
Nodes (12): FrameSignals, IReadOnlyList, Rect, Rect2d, FrameSignals, HalfInningDetector, IRefineMediaSource, TimedSampleFrame (+4 more)

### Community 66 - ".ExtractAsync"
Cohesion: 0.12
Nodes (16): IReadOnlyList, List, GameContentRefineMediaSource, GameContentSegment, GameEndSeconds, GameContentTimeline, Action, CancellationToken (+8 more)

### Community 67 - ".Build"
Cohesion: 0.17
Nodes (10): Path, IReadOnlyList, List, CombineEditMapClip, Index, SourceDurationSeconds, SourceFileName, SourcePath (+2 more)

### Community 69 - "YouTubeAccountSettings"
Cohesion: 0.17
Nodes (10): YouTubeAccountSettings, ChannelId, ChannelTitle, DisplayName, Id, IReadOnlyList, YouTubeSettingsRuntime, Accounts (+2 more)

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

### Community 79 - "ArtifactSegmentInfo"
Cohesion: 0.20
Nodes (8): ArtifactSegmentInfo, ClipIndex, ContributionSeconds, GameStartSeconds, LocalStartSeconds, MediaPath, InningDetectionArtifactRuntime, Enabled

### Community 80 - "YesNoConfirmWindow"
Cohesion: 0.22
Nodes (4): MainWindow, RoutedEventArgs, YesNoConfirmWindow, Window

### Community 81 - "Phase"
Cohesion: 0.50
Nodes (4): Phase, FieldClearing, Playing, Warmup

### Community 82 - ".PickRefineBatterRunStart"
Cohesion: 0.50
Nodes (3): Confidence, InBox, Time

### Community 83 - "GenerateIntroView"
Cohesion: 0.31
Nodes (4): DragEventArgs, List, RoutedEventArgs, GenerateIntroView

### Community 84 - "ffmpeg commands"
Cohesion: 0.29
Nodes (6): Batch a folder, DaVinci Resolve audio remux (Linux), ffmpeg commands, Library entry points, Opus in MP4 (default — fast, Resolve Linux–friendly), PCM 16-bit in MOV (lossless audio)

### Community 85 - "Resolve-safe Trim (MPEG-TS roundtrip + Opus)"
Cohesion: 0.40
Nodes (4): ffmpeg passes, Library entry points, Resolve-safe Trim (MPEG-TS roundtrip + Opus), When it applies

### Community 86 - "InningDetectionRecordingWriter"
Cohesion: 0.36
Nodes (4): DateTime, IReadOnlyList, JsonSerializerOptions, InningDetectionRecordingWriter

### Community 87 - "ViewLocator"
Cohesion: 0.33
Nodes (3): Control, IDataTemplate, ViewLocator

## Ambiguous Edges - Review These
- `DaVinci Resolve` → `Opus audio`  [AMBIGUOUS]
  MP4Tools/Notes/1_vs_1_working_analysis.md · relation: conceptually_related_to

## Knowledge Gaps
- **459 isolated node(s):** `None`, `Combine`, `Trim`, `RewriteIntro`, `GenerateIntro` (+454 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 673 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **10 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **What is the exact relationship between `DaVinci Resolve` and `Opus audio`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._
- **Why does `CombineViewModel` connect `CombineViewModel` to `CombineFile`, `.Log`, `ReplaceSegmentViewModel`, `WizardView`, `MainWindowViewModel`, `GenerateIntroViewModel`, `.RebuildEndSkipRangesAndClamp`, `TimeRange`, `CombineView`, `.SetFile`, `WizardViewModel`, `.InsertVideoAtFront`, `InningDetectorViewModel`, `MP4Tools.ViewModels`, `.UpdateReorderVisuals`, `.RunCombineFfmpegWithProgressAsync`, `.ScheduleEdgeDurationRefresh`, `YouTubeAccountOption`, `YesNoConfirmWindow`?**
  _High betweenness centrality (0.214) - this node is a cross-community bridge._
- **Why does `MP4ToolsLib` connect `MP4ToolsLib` to `.PrependIntroAsync`, `CombineFile`, `FFMpegUtils`, `RecordingJsonElapsedOffset`, `DrawTextPosition`, `GenerateIntroViewModel`, `TimeRange`, `.ApplyAsync`, `BoxScoreUploader`, `YoloOnnxDetector`, `AudioEncodeViewModel`, `ModifiedRecordingUploader`, `StreamProbeInfo`, `.EnsureDetectorModelAsync`, `.Apply`, `MP4Tools.ViewModels`, `MP4Tools`, `InningDetectionResult`, `.FormatHalfInning`, `.DetectCoreAsync`, `.ExtractAsync`, `.Build`, `IntroScreenReadResult`, `ArtifactSegmentInfo`, `InningDetectionRecordingWriter`?**
  _High betweenness centrality (0.202) - this node is a cross-community bridge._
- **Why does `ReplaceSegmentViewModel` connect `ReplaceSegmentViewModel` to `.SetFile`, `CombineViewModel`, `ReplaceSegmentRange`, `GenerateIntroViewModel`, `InningDetectorViewModel`, `TimeRange`, `.ApplyAsync`, `PendingIntroSpec`, `.ImportReplaceFile`, `ExportReplaceSegmentState`, `MP4ToolsLib`?**
  _High betweenness centrality (0.068) - this node is a cross-community bridge._
- **What connects `None`, `Combine`, `Trim` to the rest of the system?**
  _459 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `.PrependIntroAsync` be split into smaller, more focused modules?**
  _Cohesion score 0.05294208973761838 - nodes in this community are weakly interconnected._
- **Should `CombineFile` be split into smaller, more focused modules?**
  _Cohesion score 0.14210526315789473 - nodes in this community are weakly interconnected._