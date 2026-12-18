# Graph Report - MP4ToolsUniversal  (2026-12-18)

## Corpus Check
- 82 files · ~38,094 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 1246 nodes · 2519 edges · 60 communities (52 shown, 7 thin omitted)
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 82 edges (avg confidence: 0.84)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `34ffa82b`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- .PrependIntroAsync
- .OnInputPathSet
- .HasFilePayload
- .CombineInternal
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
- .InsertVideoAtFront
- GenerateIntroViewModel
- .OnPropertyChanged
- TimeRange
- MainWindowViewModel
- .ApplyAsync
- UserControl
- RewriteIntroViewModel
- PendingIntroSpec
- EventInfoDefaultsWindow
- OptionsViewModel
- ExportReplaceSegmentState
- AudioEncodeViewModel
- StartStopRange
- .ScheduleEdgeDurationRefresh
- MP4ToolsLib
- LogViewModel
- .OpenContainingFolderIfExists
- MP4ViewModelBase
- WizardViewModel
- ReplaceSegmentRange
- TrimWizardViewModel
- .OnDrop
- ExportPendingIntro
- YouTubeSettingsRuntime
- .Log
- MP4Tools.ViewModels
- App
- .RebuildDraftTimePickersAndClamp
- AudioEncodeView
- .UploadToYouTubeIfNeededAsync
- ReplaceSegmentView
- TrimWizardView
- YouTubeAccountSettings
- UiBehaviorSettingsRuntime
- DefaultOutputPathRuntime
- YouTubeAccountOption
- .GetOrLoadRangeHoverPreviewsAsync
- ExportTrimState
- ffmpeg commands
- Resolve-safe Trim (MPEG-TS roundtrip + Opus)
- .TrimAsync
- YesNoConfirmWindow
- RewriteIntroView
- MP4ToolsUniversal

## God Nodes (most connected - your core abstractions)
1. `CombineViewModel` - 113 edges
2. `TrimViewModel` - 86 edges
3. `ReplaceSegmentViewModel` - 56 edges
4. `GenerateIntroViewModel` - 45 edges
5. `MP4ToolsLib` - 45 edges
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

## Communities (60 total, 7 thin omitted)

### Community 0 - ".PrependIntroAsync"
Cohesion: 0.06
Nodes (31): InvalidOperationException, IProgress, TimeSpan, ICollection, DaVinciOutputEncoding, IEnumerable, FfmpegArguments, FfmpegCommandLine (+23 more)

### Community 1 - ".OnInputPathSet"
Cohesion: 0.14
Nodes (6): IEnumerable, IReadOnlyList, List, CombineFileSortMode, Creation, FileName

### Community 2 - ".HasFilePayload"
Cohesion: 0.17
Nodes (8): HashSet, IDataTransfer, IReadOnlyList, Task, FileDropHelper, DragEventArgs, DragEventArgs, DragEventArgs

### Community 3 - ".CombineInternal"
Cohesion: 0.14
Nodes (4): IReadOnlyDictionary, CancellationToken, List, Task

### Community 4 - "FFMpegUtils"
Cohesion: 0.15
Nodes (17): audio, height, JsonElement, Lazy, Action, CancellationToken, Dictionary, Process (+9 more)

### Community 5 - "CombineViewModel"
Cohesion: 0.05
Nodes (34): ConcurrentDictionary, AsyncRelayCommand, DateTime, LogOperationSource, ObservableCollection, RelayCommand, CombineViewModel, CanCombine (+26 more)

### Community 7 - "TrimViewModel"
Cohesion: 0.05
Nodes (38): AsyncRelayCommand, Dictionary, IReadOnlyList, LogOperationSource, ObservableCollection, RelayCommand, TrimViewModel, AddTimeRangeCommand (+30 more)

### Community 8 - "ReplaceSegmentViewModel"
Cohesion: 0.07
Nodes (26): AsyncRelayCommand, IReadOnlyList, List, LogOperationSource, ObservableCollection, RelayCommand, Task, TimeSpan (+18 more)

### Community 9 - "AppUserSettings"
Cohesion: 0.14
Nodes (16): List, AppSettingsStore, Current, SettingsFilePath, AppUserSettings, DefaultOutputDirectory, DeleteTrimSegmentsAfterTrimAndCombine, OpenOutputFolderOnComplete (+8 more)

### Community 10 - "WizardView"
Cohesion: 0.10
Nodes (18): DispatcherTimer, IPointer, ListBoxItem, EventArgs, IReadOnlyList, List, PointerEventArgs, PointerPressedEventArgs (+10 more)

### Community 11 - "Resolve MP4 Compatibility"
Cohesion: 0.22
Nodes (16): 1.mp4, 1_working.mp4, B-frames, Broken MP4 timeline, colr box, ctts box, DaVinci Resolve, Edit list (+8 more)

### Community 12 - "DrawTextPosition"
Cohesion: 0.09
Nodes (12): MP4ToolsLib.Tests, Fact, ConcatPath, DrawTextUtils, DateTime, FileUtils, DrawTextPosition, BottomLeft (+4 more)

### Community 13 - "MP4Tools.csproj"
Cohesion: 0.09
Nodes (19): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, Avalonia (12.2.1), Avalonia.Desktop (12.2.1) (+11 more)

### Community 15 - "GenerateIntroViewModel"
Cohesion: 0.05
Nodes (34): AsyncRelayCommand, Bitmap, CancellationToken, CancellationTokenSource, IReadOnlyList, LogOperationSource, RelayCommand, Task (+26 more)

### Community 17 - "TimeRange"
Cohesion: 0.15
Nodes (8): INotifyPropertyChanged, IReadOnlyList, TimeRange, Hours, Minutes, Range, Seconds, TotalSeconds

### Community 18 - "MainWindowViewModel"
Cohesion: 0.14
Nodes (11): EditViewModel, AudioEncodeViewModel, ReplaceSegmentViewModel, RewriteIntroViewModel, MainWindowViewModel, EditViewModel, LogViewModel, OptionsViewModel (+3 more)

### Community 19 - ".ApplyAsync"
Cohesion: 0.08
Nodes (14): CheckResult, EndSeconds, Estimate, IntroDurationSeconds, Task, DiskSpaceWarning, IEnumerable, CheckResult (+6 more)

### Community 20 - "UserControl"
Cohesion: 0.17
Nodes (6): EditView, EventArgs, LogView, OptionsView, UserControl, VisualTreeAttachmentEventArgs

### Community 21 - "RewriteIntroViewModel"
Cohesion: 0.08
Nodes (20): AsyncRelayCommand, DateTime, IReadOnlyList, LogOperationSource, Task, RewriteIntroViewModel, CanRewrite, EventDate (+12 more)

### Community 23 - "PendingIntroSpec"
Cohesion: 0.11
Nodes (15): PendingIntroSpec, BackgroundColor, Details, DetailsFontSize, DisplaySummary, DurationSeconds, HasContent, LineGap (+7 more)

### Community 24 - "EventInfoDefaultsWindow"
Cohesion: 0.23
Nodes (5): KeyEventArgs, RoutedEventArgs, SelectionChangedEventArgs, EventInfoDefaultsWindow, TappedEventArgs

### Community 25 - "OptionsViewModel"
Cohesion: 0.16
Nodes (5): CancellationTokenSource, ObservableCollection, OptionsViewModel, SettingsFilePathDisplay, YouTubeAccounts

### Community 26 - "ExportReplaceSegmentState"
Cohesion: 0.11
Nodes (17): List, ExportReplaceSegmentRange, End, Label, PendingIntro, ReplaceWithText, ExportReplaceSegmentState, DraftEnd (+9 more)

### Community 27 - "AudioEncodeViewModel"
Cohesion: 0.07
Nodes (21): AsyncRelayCommand, CancellationToken, IReadOnlyList, LogOperationSource, Task, AudioEncodeViewModel, AudioTargetOptions, EncodeCommand (+13 more)

### Community 28 - "StartStopRange"
Cohesion: 0.16
Nodes (9): StartStopRange, EndRange, EndRangeDisplay, HasEndBound, InputPath, Label, SelectedDrawTextPosition, SourceFileName (+1 more)

### Community 30 - "MP4ToolsLib"
Cohesion: 0.18
Nodes (3): MP4Tools.Services, MP4ToolsLib, IntroFrameExtractor

### Community 31 - "LogViewModel"
Cohesion: 0.07
Nodes (24): LogOperationSource, AudioEncode, Combine, GenerateIntro, None, ReplaceSegment, RewriteIntro, Trim (+16 more)

### Community 33 - "MP4ViewModelBase"
Cohesion: 0.05
Nodes (30): IAsyncRelayCommand, Action, CancellationToken, CancellationTokenSource, EventArgs, Process, RelayCommand, Task (+22 more)

### Community 38 - "WizardViewModel"
Cohesion: 0.09
Nodes (12): Bitmap, CancellationToken, CancellationTokenSource, NotifyCollectionChangedEventArgs, PropertyChangedEventArgs, RelayCommand, Task, WizardViewModel (+4 more)

### Community 39 - "ReplaceSegmentRange"
Cohesion: 0.15
Nodes (9): Guid, PropertyChangedEventArgs, ReplaceSegmentRange, EndSeconds, HasReplacement, Id, IsValid, ReplacementStatus (+1 more)

### Community 42 - "TrimWizardViewModel"
Cohesion: 0.13
Nodes (8): NotifyCollectionChangedEventArgs, PropertyChangedEventArgs, RelayCommand, TrimWizardViewModel, NextCommand, PreviousCommand, RestartCommand, Trim

### Community 44 - ".OnDrop"
Cohesion: 0.31
Nodes (4): DragEventArgs, List, RoutedEventArgs, GenerateIntroView

### Community 46 - "ExportPendingIntro"
Cohesion: 0.18
Nodes (11): ExportPendingIntro, BackgroundColor, Details, DetailsFontSize, DurationSeconds, LineGap, Subtitle, SubtitleFontSize (+3 more)

### Community 47 - "YouTubeSettingsRuntime"
Cohesion: 0.12
Nodes (12): EncodingSettingsRuntime, Current, IReadOnlyList, YouTubeSettingsRuntime, Accounts, ClientSecretsPath, DefaultClientSecretsPath, TokenStoreDirectory (+4 more)

### Community 48 - ".Log"
Cohesion: 0.17
Nodes (4): ConcurrentQueue, Exception, CancellationTokenSource, Task

### Community 49 - "MP4Tools.ViewModels"
Cohesion: 0.28
Nodes (4): MP4Tools.ViewModels, MP4Tools.Views, MP4Tools, Logger

### Community 51 - "App"
Cohesion: 0.17
Nodes (7): AppBuilder, Application, App, Program, MainWindow, STAThread, Window

### Community 57 - "AudioEncodeView"
Cohesion: 0.29
Nodes (4): DragEventArgs, List, RoutedEventArgs, AudioEncodeView

### Community 58 - ".UploadToYouTubeIfNeededAsync"
Cohesion: 0.12
Nodes (14): Channel, Action, CancellationToken, Task, YouTubeAccountService, YouTubeUploadResult, ErrorMessage, Success (+6 more)

### Community 60 - "ReplaceSegmentView"
Cohesion: 0.48
Nodes (3): List, RoutedEventArgs, ReplaceSegmentView

### Community 64 - "TrimWizardView"
Cohesion: 0.17
Nodes (9): Control, DataFormat, TrimWizardViewModel, Bitmap, CancellationTokenSource, DragEventArgs, PointerEventArgs, PointerPressedEventArgs (+1 more)

### Community 69 - "YouTubeAccountSettings"
Cohesion: 0.20
Nodes (6): YouTubeAccountSettings, ChannelId, ChannelTitle, DisplayName, Id, EventArgs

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
Cohesion: 0.29
Nodes (3): Start, Bitmap, CancellationToken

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
Cohesion: 0.31
Nodes (7): DurationLimit, Func, Action, CancellationToken, Task, DaVinciMpegTsRoundtrip, SeekTimestamp

### Community 99 - "RewriteIntroView"
Cohesion: 0.53
Nodes (3): List, RoutedEventArgs, RewriteIntroView

### Community 102 - "MP4ToolsUniversal"
Cohesion: 0.40
Nodes (4): Build, MP4ToolsUniversal, Safety notes, Tests

## Ambiguous Edges - Review These
- `DaVinci Resolve` → `Opus audio`  [AMBIGUOUS]
  MP4Tools/Notes/1_vs_1_working_analysis.md · relation: conceptually_related_to

## Knowledge Gaps
- **304 isolated node(s):** `None`, `Combine`, `Trim`, `RewriteIntro`, `GenerateIntro` (+299 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 457 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **7 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **What is the exact relationship between `DaVinci Resolve` and `Opus audio`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._
- **Why does `CombineViewModel` connect `CombineViewModel` to `MP4ViewModelBase`, `.OnInputPathSet`, `.CombineInternal`, `WizardViewModel`, `ReplaceSegmentViewModel`, `WizardView`, `YouTubeAccountOption`, `.InsertVideoAtFront`, `GenerateIntroViewModel`, `.OnPropertyChanged`, `MP4Tools.ViewModels`, `TimeRange`, `.ApplyAsync`, `.UploadToYouTubeIfNeededAsync`, `YesNoConfirmWindow`, `.ScheduleEdgeDurationRefresh`, `LogViewModel`?**
  _High betweenness centrality (0.210) - this node is a cross-community bridge._
- **Why does `MP4ToolsLib` connect `MP4ToolsLib` to `.PrependIntroAsync`, `.OnInputPathSet`, `MP4ViewModelBase`, `DrawTextPosition`, `YouTubeSettingsRuntime`, `GenerateIntroViewModel`, `MP4Tools.ViewModels`, `TimeRange`, `.ApplyAsync`, `.TrimAsync`, `.UploadToYouTubeIfNeededAsync`, `AudioEncodeViewModel`?**
  _High betweenness centrality (0.106) - this node is a cross-community bridge._
- **Why does `TrimViewModel` connect `TrimViewModel` to `.PrependIntroAsync`, `MP4ViewModelBase`, `TrimWizardView`, `TrimWizardViewModel`, `.GetOrLoadRangeHoverPreviewsAsync`, `.Log`, `.OnPropertyChanged`, `ExportTrimState`, `TimeRange`, `.RebuildDraftTimePickersAndClamp`, `ExportReplaceSegmentState`, `StartStopRange`, `MP4ToolsLib`, `LogViewModel`?**
  _High betweenness centrality (0.102) - this node is a cross-community bridge._
- **What connects `None`, `Combine`, `Trim` to the rest of the system?**
  _304 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `.PrependIntroAsync` be split into smaller, more focused modules?**
  _Cohesion score 0.057777777777777775 - nodes in this community are weakly interconnected._
- **Should `.OnInputPathSet` be split into smaller, more focused modules?**
  _Cohesion score 0.13970588235294118 - nodes in this community are weakly interconnected._