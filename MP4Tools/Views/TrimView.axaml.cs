using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using MP4Tools.ViewModels;
using MP4ToolsLib;
using System.Collections.Generic;

using MP4Tools;

namespace MP4Tools.Views;

public partial class TrimView : UserControl
{
	private static readonly DataFormat<StartStopRange> StartStopRangeFormat = DataFormat.CreateInProcessFormat<StartStopRange>("StartStopRange");

	public TrimView()
	{
		InitializeComponent();
	}
	private async void ImportButton_OnClick(object sender, RoutedEventArgs e)
	{
		var topLevel = TopLevel.GetTopLevel(this);
		var file = await topLevel!.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
		{
			Title = "Import Trim",
			AllowMultiple = false,
			FileTypeFilter
			= new List<FilePickerFileType>
			{
				new FilePickerFileType("JSON Files")
				{
					Patterns = new List<string> { "*.json" }
				}
		}
		});

		if (file.Count > 0)
		{
			((TrimViewModel)DataContext!).ImportTrimFile(file[0].Path.LocalPath);
		}

	}
	private async void ExportButton_OnClick(object sender, RoutedEventArgs e)

	{

		var topLevel = TopLevel.GetTopLevel(this);
		var file = await topLevel!.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
		{
			Title = "Select File",
			DefaultExtension = "json",
			SuggestedFileName = "TrimExport",
			FileTypeChoices = new List<FilePickerFileType>
			{
				new FilePickerFileType("JSON Files")
				{
					Patterns = new List<string> { "*.json" }
				}
			}
		});
		if (file != null)
		{
			((TrimViewModel)DataContext!).ExportState(file.Path.LocalPath);
		}
	}

	private void OnDragOver(object sender, DragEventArgs e)
	{
		if (FileDropHelper.HasFilePayload(e.DataTransfer))
		{
			e.DragEffects = DragDropEffects.Copy;
			e.Handled = true;
		}
		else if (e.DataTransfer.Contains(StartStopRangeFormat))
		{
			e.DragEffects = DragDropEffects.Move;
			e.Handled = true;
		}
		else
		{
			e.DragEffects = DragDropEffects.None;
		}
	}

	private async void OnListBoxItemPointerPressed(object sender, PointerPressedEventArgs e)
	{
		if (sender is Control control && control.DataContext is StartStopRange data)
		{
			var dragData = new DataTransfer();
			var dragItem = new DataTransferItem();
			dragItem.Set(StartStopRangeFormat, data);
			dragData.Add(dragItem);
			var result = await DragDrop.DoDragDropAsync(e, dragData, DragDropEffects.Move);
		}
	}

	private void OnListBoxItemDragOver(object sender, DragEventArgs e)
	{
		if (e.DataTransfer.Contains(StartStopRangeFormat))
		{
			e.DragEffects = DragDropEffects.Move;
		}
	}

	private async void OnListBoxItemDrop(object sender, DragEventArgs e)
	{
		if (sender is Control control && control.DataContext is StartStopRange targetData)
		{
			var sourceData = await ((IAsyncDataTransfer)e.DataTransfer).TryGetValueAsync(StartStopRangeFormat);
			if (sourceData != null && sourceData != targetData)
			{
				var vm = (TrimViewModel)DataContext!;
				var index = vm.TrimRanges.IndexOf(targetData);
				vm.TrimRanges.Remove(sourceData);
				vm.TrimRanges.Insert(index, sourceData);
				vm.SelectedStartStopRange = sourceData;
			}
		}
	}

	private async void OnDrop(object sender, DragEventArgs e)
	{
		try
		{
		if (!FileDropHelper.HasFilePayload(e.DataTransfer) || DataContext is not TrimViewModel vm)
			return;

		var paths = await FileDropHelper.GetDroppedLocalPathsAsync(e.DataTransfer);
		foreach (var path in paths)
		{
			if (!FileDropHelper.IsVideoFilePath(path))
				continue;

			if (vm.AcceptDroppedVideoFile(path))
			{
				e.Handled = true;
				break;
			}
		}
			}
		catch (Exception ex)
		{
			Logger.Log($"Drop failed: {ex.Message}");
		}
	}

	/// <summary>GTK/Linux file dialogs often treat globs as case-sensitive; list lower and upper suffixes.</summary>
	private static List<string> VideoBrowseGlobPatterns()
	{
		string[] bases =
		[
			"mp4", "mkv", "mov", "webm", "m4v", "ts", "mts", "m2ts",
			"avi", "wmv", "flv", "mpg", "mpeg",
		];
		var list = new List<string>(bases.Length * 2);
		foreach (var b in bases)
		{
			list.Add($"*.{b}");
			list.Add($"*.{b.ToUpperInvariant()}");
		}

		return list;
	}

	private async void BrowseButton_OnClick(object sender, RoutedEventArgs e)
	{
		var topLevel = TopLevel.GetTopLevel(this);
		var file = await topLevel!.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
		{
			Title = "Select video file to trim",
			AllowMultiple = false,
			FileTypeFilter = new List<FilePickerFileType>
			{
				new FilePickerFileType("Common video")
				{
					Patterns = VideoBrowseGlobPatterns(),
				},
				new FilePickerFileType("All files")
				{
					Patterns = ["*.*"],
				},
			},
		});

		if (file.Count > 0)
		{
			((MP4ViewModelBase)DataContext!).SetFileCommand.Execute(file[0].Path.LocalPath);
		}
	}
}
