# Graph Report - MP4ToolsUniversal  (2026-12-18)

## Corpus Check
- 88 files · ~40,800 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 1329 nodes · 2706 edges · 63 communities (55 shown, 8 thin omitted)
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 88 edges (avg confidence: 0.84)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `670f8153`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- .PrependIntroAsync
- CombineFile
- .HasFilePayload
- Task
- FFMpegUtils
- CombineViewModel
- .PersistSettings
- TrimViewModel
- ReplaceSegmentViewModel
- AppUserSettings
- WizardView
- Resolve MP4 Compatibility
- DrawTextPosition
- MP4Tools.csproj
- .ReadInputVideoBitDepthAsync
- GenerateIntroViewModel
- .RebuildEndSkipRangesAndClamp
- TimeRange
- .EstimateReplaceSegment
- RewriteIntroViewModel
- PendingIntroSpec
- CombineView
- OptionsViewModel
- ExportReplaceSegmentState
- AudioEncodeViewModel
- StartStopRange
- MP4ToolsLib
- LogViewModel
- .SetFile
- MP4ViewModelBase
- StreamProbeInfo
- WizardViewModel
- ReplaceSegmentRange
- .BuildAvaloniaApp
- TrimWizardViewModel
- .OnDrop
- ExportPendingIntro
- EncodingSettingsDto
- .Log
- MP4Tools.ViewModels
- App.axaml.cs
- TrimView
- .RebuildDraftTimePickersAndClamp
- AudioEncodeView
- .UploadToYouTubeIfNeededAsync
- ReplaceSegmentView
- TrimWizardView
- YouTubeAccountSettings
- .TrimAndCombineAsync
- UiBehaviorSettingsRuntime
- DefaultOutputPathRuntime
- YouTubeAccountOption
- .GetOrLoadRangeHoverPreviewsAsync
- ExportTrimState
- ffmpeg commands
- Resolve-safe Trim (MPEG-TS roundtrip + Opus)
- .TrimAsync
- ViewLocator
- YesNoConfirmWindow
- .RunAndLogFFMpegAsync
- UserControl
- .Run
- MP4ToolsUniversal

## God Nodes (most connected - your core abstractions)
1. `CombineViewModel` - 119 edges
2. `TrimViewModel` - 86 edges
3. `ReplaceSegmentViewModel` - 56 edges
4. `MP4ToolsLib` - 48 edges
5. `GenerateIntroViewModel` - 45 edges
6. `WizardViewModel` - 38 edges
7. `OptionsViewModel` - 34 edges
8. `AudioEncodeViewModel` - 33 edges
9. `RewriteIntroViewModel` - 31 edges
10. `FFMpegUtils` - 31 edges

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

## Communities (63 total, 8 thin omitted)

### Community 0 - ".PrependIntroAsync"
Cohesion: 0.05
Nodes (37): InvalidOperationException, IProgress, List, CancellationToken, List, ConcatPath, ICollection, DaVinciOutputEncoding (+29 more)

### Community 1 - "CombineFile"
Cohesion: 0.09
Nodes (14): CancellationTokenSource, IEnumerable, IReadOnlyList, NotifyCollectionChangedEventArgs, SelectionChangedEventArgs, IEnumerable, IReadOnlyList, List (+6 more)

### Community 2 - ".HasFilePayload"
Cohesion: 0.17
Nodes (8): HashSet, IDataTransfer, IReadOnlyList, Task, FileDropHelper, DragEventArgs, DragEventArgs, DragEventArgs

### Community 3 - "Task"
Cohesion: 0.29
Nodes (3): CancellationToken, List, Task

### Community 4 - "FFMpegUtils"
Cohesion: 0.14
Nodes (17): audio, height, JsonElement, Lazy, Action, CancellationToken, Dictionary, Process (+9 more)

### Community 5 - "CombineViewModel"
Cohesion: 0.04
Nodes (35): ConcurrentDictionary, IReadOnlyDictionary, AsyncRelayCommand, DateTime, LogOperationSource, ObservableCollection, RelayCommand, CombineViewModel (+27 more)

### Community 7 - "TrimViewModel"
Cohesion: 0.05
Nodes (40): AsyncRelayCommand, Dictionary, IReadOnlyList, LogOperationSource, ObservableCollection, RelayCommand, TimeSpan, TrimViewModel (+32 more)

### Community 8 - "ReplaceSegmentViewModel"
Cohesion: 0.07
Nodes (25): AsyncRelayCommand, IReadOnlyList, LogOperationSource, ObservableCollection, RelayCommand, Task, TimeSpan, ReplaceSegmentViewModel (+17 more)

### Community 9 - "AppUserSettings"
Cohesion: 0.13
Nodes (16): List, AppSettingsStore, Current, SettingsFilePath, AppUserSettings, DefaultOutputDirectory, DeleteTrimSegmentsAfterTrimAndCombine, OpenOutputFolderOnComplete (+8 more)

### Community 10 - "WizardView"
Cohesion: 0.11
Nodes (15): DispatcherTimer, EventArgs, IPointer, IReadOnlyList, List, ListBoxItem, Point, PointerCaptureLostEventArgs (+7 more)

### Community 11 - "Resolve MP4 Compatibility"
Cohesion: 0.22
Nodes (16): 1.mp4, 1_working.mp4, B-frames, Broken MP4 timeline, colr box, ctts box, DaVinci Resolve, Edit list (+8 more)

### Community 12 - "DrawTextPosition"
Cohesion: 0.11
Nodes (15): MP4ToolsLib.Tests, Fact, IReadOnlyList, DrawTextPositionOption, DisplayName, Value, DrawTextUtils, DrawTextPositionOptions (+7 more)

### Community 13 - "MP4Tools.csproj"
Cohesion: 0.09
Nodes (19): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, Avalonia (12.2.1), Avalonia.Desktop (12.2.1) (+11 more)

### Community 15 - "GenerateIntroViewModel"
Cohesion: 0.05
Nodes (34): AsyncRelayCommand, Bitmap, CancellationToken, CancellationTokenSource, IReadOnlyList, LogOperationSource, RelayCommand, Task (+26 more)

### Community 17 - "TimeRange"
Cohesion: 0.15
Nodes (8): INotifyPropertyChanged, IReadOnlyList, TimeRange, Hours, Minutes, Range, Seconds, TotalSeconds

### Community 19 - ".EstimateReplaceSegment"
Cohesion: 0.11
Nodes (12): CheckResult, EndSeconds, Estimate, IntroDurationSeconds, Task, DiskSpaceWarning, IEnumerable, CheckResult (+4 more)

### Community 21 - "RewriteIntroViewModel"
Cohesion: 0.08
Nodes (20): AsyncRelayCommand, DateTime, IReadOnlyList, LogOperationSource, Task, RewriteIntroViewModel, CanRewrite, EventDate (+12 more)

### Community 23 - "PendingIntroSpec"
Cohesion: 0.11
Nodes (15): PendingIntroSpec, BackgroundColor, Details, DetailsFontSize, DisplaySummary, DurationSeconds, HasContent, LineGap (+7 more)

### Community 24 - "CombineView"
Cohesion: 0.08
Nodes (19): KeyEventArgs, DispatcherTimer, EventArgs, IPointer, IReadOnlyList, List, ListBoxItem, Point (+11 more)

### Community 25 - "OptionsViewModel"
Cohesion: 0.13
Nodes (6): CancellationTokenSource, EventArgs, ObservableCollection, OptionsViewModel, SettingsFilePathDisplay, YouTubeAccounts

### Community 26 - "ExportReplaceSegmentState"
Cohesion: 0.11
Nodes (17): List, ExportReplaceSegmentRange, Label, PendingIntro, ReplaceWithText, Start, ExportReplaceSegmentState, DraftEnd (+9 more)

### Community 27 - "AudioEncodeViewModel"
Cohesion: 0.07
Nodes (21): AsyncRelayCommand, CancellationToken, IReadOnlyList, LogOperationSource, Task, AudioEncodeViewModel, AudioTargetOptions, EncodeCommand (+13 more)

### Community 28 - "StartStopRange"
Cohesion: 0.16
Nodes (9): StartStopRange, EndRange, EndRangeDisplay, HasEndBound, InputPath, Label, SelectedDrawTextPosition, SourceFileName (+1 more)

### Community 30 - "MP4ToolsLib"
Cohesion: 0.13
Nodes (4): MP4Tools.Services, MP4ToolsLib, FolderOpener, IntroFrameExtractor

### Community 31 - "LogViewModel"
Cohesion: 0.06
Nodes (27): LogOperationSource, AudioEncode, Combine, GenerateIntro, None, ReplaceSegment, RewriteIntro, Trim (+19 more)

### Community 33 - "MP4ViewModelBase"
Cohesion: 0.11
Nodes (14): IAsyncRelayCommand, CancellationToken, CancellationTokenSource, EventArgs, MP4ViewModelBase, CanClear, CanStop, ClearCommand (+6 more)

### Community 37 - "StreamProbeInfo"
Cohesion: 0.17
Nodes (11): StreamProbeInfo, BitDepth, ChannelLayout, Channels, CodecName, CodecType, FrameRate, Height (+3 more)

### Community 38 - "WizardViewModel"
Cohesion: 0.09
Nodes (12): Bitmap, CancellationToken, CancellationTokenSource, NotifyCollectionChangedEventArgs, PropertyChangedEventArgs, RelayCommand, Task, WizardViewModel (+4 more)

### Community 39 - "ReplaceSegmentRange"
Cohesion: 0.13
Nodes (9): Guid, PropertyChangedEventArgs, ReplaceSegmentRange, EndSeconds, HasReplacement, Id, IsValid, ReplacementStatus (+1 more)

### Community 40 - ".BuildAvaloniaApp"
Cohesion: 0.40
Nodes (3): AppBuilder, Program, STAThread

### Community 42 - "TrimWizardViewModel"
Cohesion: 0.07
Nodes (22): EditViewModel, AudioEncodeViewModel, ReplaceSegmentViewModel, RewriteIntroViewModel, MainWindowViewModel, CombineViewModel, EditViewModel, LogViewModel (+14 more)

### Community 44 - ".OnDrop"
Cohesion: 0.31
Nodes (4): DragEventArgs, List, RoutedEventArgs, GenerateIntroView

### Community 46 - "ExportPendingIntro"
Cohesion: 0.18
Nodes (11): ExportPendingIntro, BackgroundColor, Details, DetailsFontSize, DurationSeconds, LineGap, Subtitle, SubtitleFontSize (+3 more)

### Community 47 - "EncodingSettingsDto"
Cohesion: 0.18
Nodes (8): EncodingSettingsRuntime, Current, EncodingSettingsDto, AudioCodec, HardwareAcceleration, TrimAudioCodec, UseResolveSafeEncoding, VideoCodec

### Community 49 - "MP4Tools.ViewModels"
Cohesion: 0.23
Nodes (4): MP4Tools.ViewModels, MP4Tools.Views, MP4Tools, Logger

### Community 51 - "App.axaml.cs"
Cohesion: 0.25
Nodes (4): Application, App, MainWindow, Window

### Community 53 - "TrimView"
Cohesion: 0.23
Nodes (6): DataFormat, DragEventArgs, List, PointerPressedEventArgs, RoutedEventArgs, TrimView

### Community 57 - "AudioEncodeView"
Cohesion: 0.33
Nodes (4): DragEventArgs, List, RoutedEventArgs, AudioEncodeView

### Community 58 - ".UploadToYouTubeIfNeededAsync"
Cohesion: 0.12
Nodes (14): Channel, Action, CancellationToken, Task, YouTubeAccountService, YouTubeUploadResult, ErrorMessage, Success (+6 more)

### Community 60 - "ReplaceSegmentView"
Cohesion: 0.48
Nodes (3): List, RoutedEventArgs, ReplaceSegmentView

### Community 64 - "TrimWizardView"
Cohesion: 0.19
Nodes (8): Bitmap, CancellationTokenSource, Control, DataFormat, DragEventArgs, PointerEventArgs, PointerPressedEventArgs, TrimWizardView

### Community 69 - "YouTubeAccountSettings"
Cohesion: 0.15
Nodes (11): YouTubeAccountSettings, ChannelId, ChannelTitle, DisplayName, Id, IReadOnlyList, YouTubeSettingsRuntime, Accounts (+3 more)

### Community 73 - "UiBehaviorSettingsRuntime"
Cohesion: 0.33
Nodes (4): UiBehaviorSettingsRuntime, DeleteTrimSegmentsAfterTrimAndCombine, OpenOutputFolderOnComplete, WarnOnInsufficientDiskSpace

### Community 74 - "DefaultOutputPathRuntime"
Cohesion: 0.40
Nodes (3): DefaultOutputPathRuntime, BuiltinFallbackDirectory, Directory

### Community 75 - "YouTubeAccountOption"
Cohesion: 0.29
Nodes (4): YouTubeAccountOption, DisplayName, Id, None

### Community 80 - ".GetOrLoadRangeHoverPreviewsAsync"
Cohesion: 0.27
Nodes (4): End, Bitmap, CancellationTokenSource, Task

### Community 83 - "ExportTrimState"
Cohesion: 0.29
Nodes (5): JsonSerializerOptions, ExportTrimState, InputFile, OutputFolderName, StartStopRanges

### Community 84 - "ffmpeg commands"
Cohesion: 0.29
Nodes (6): Batch a folder, DaVinci Resolve audio remux (Linux), ffmpeg commands, Library entry points, Opus in MP4 (default — fast, Resolve Linux–friendly), PCM 16-bit in MOV (lossless audio)

### Community 85 - "Resolve-safe Trim (MPEG-TS roundtrip + Opus)"
Cohesion: 0.40
Nodes (4): ffmpeg passes, Library entry points, Resolve-safe Trim (MPEG-TS roundtrip + Opus), When it applies

### Community 86 - ".TrimAsync"
Cohesion: 0.22
Nodes (8): DurationLimit, Action, CancellationToken, Func, Task, DaVinciMpegTsRoundtrip, MpegTsVideoBitstream, SeekTimestamp

### Community 87 - "ViewLocator"
Cohesion: 0.33
Nodes (3): IDataTemplate, Control, ViewLocator

### Community 93 - ".RunAndLogFFMpegAsync"
Cohesion: 0.28
Nodes (3): Action, Process, Task

### Community 99 - "UserControl"
Cohesion: 0.24
Nodes (6): EditView, OptionsView, List, RoutedEventArgs, RewriteIntroView, UserControl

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
- **312 isolated node(s):** `None`, `Combine`, `Trim`, `RewriteIntro`, `GenerateIntro` (+307 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 482 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **8 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **What is the exact relationship between `DaVinci Resolve` and `Opus audio`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._
- **Why does `CombineViewModel` connect `CombineViewModel` to `.SetFile`, `CombineFile`, `.PrependIntroAsync`, `Task`, `WizardViewModel`, `ReplaceSegmentViewModel`, `TrimWizardViewModel`, `YouTubeAccountOption`, `WizardView`, `GenerateIntroViewModel`, `.RebuildEndSkipRangesAndClamp`, `TimeRange`, `CombineView`, `.UploadToYouTubeIfNeededAsync`, `YesNoConfirmWindow`, `MP4ToolsLib`, `LogViewModel`?**
  _High betweenness centrality (0.239) - this node is a cross-community bridge._
- **Why does `MP4ToolsLib` connect `MP4ToolsLib` to `.PrependIntroAsync`, `CombineFile`, `FFMpegUtils`, `StreamProbeInfo`, `DrawTextPosition`, `.ReadInputVideoBitDepthAsync`, `EncodingSettingsDto`, `GenerateIntroViewModel`, `MP4Tools.ViewModels`, `TimeRange`, `App.axaml.cs`, `.EstimateReplaceSegment`, `.TrimAsync`, `.UploadToYouTubeIfNeededAsync`, `AudioEncodeViewModel`?**
  _High betweenness centrality (0.136) - this node is a cross-community bridge._
- **Why does `OptionsViewModel` connect `OptionsViewModel` to `TrimWizardViewModel`, `YouTubeAccountSettings`, `MP4ToolsLib`, `.PersistSettings`?**
  _High betweenness centrality (0.097) - this node is a cross-community bridge._
- **What connects `None`, `Combine`, `Trim` to the rest of the system?**
  _312 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `.PrependIntroAsync` be split into smaller, more focused modules?**
  _Cohesion score 0.053838484546360914 - nodes in this community are weakly interconnected._
- **Should `CombineFile` be split into smaller, more focused modules?**
  _Cohesion score 0.08907563025210084 - nodes in this community are weakly interconnected._