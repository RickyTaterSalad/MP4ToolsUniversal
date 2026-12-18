using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using MP4Tools.ViewModels;
using System.Collections.Generic;

using MP4Tools;

namespace MP4Tools.Views;

public partial class AudioEncodeView : UserControl
{
	public AudioEncodeView()
	{
		InitializeComponent();
	}

	private void OnDragOver(object sender, DragEventArgs e)
	{
		if (FileDropHelper.HasFilePayload(e.DataTransfer))
		{
			e.DragEffects = DragDropEffects.Copy;
			e.Handled = true;
		}
		else
		{
			e.DragEffects = DragDropEffects.None;
		}
	}

	private async void OnDrop(object sender, DragEventArgs e)
	{
		try
		{
		if (!FileDropHelper.HasFilePayload(e.DataTransfer) || DataContext is not AudioEncodeViewModel vm)
			return;

		var paths = await FileDropHelper.GetDroppedLocalPathsAsync(e.DataTransfer);
		foreach (var path in paths)
		{
			if (vm.AcceptDroppedPath(path))
			{
				e.Handled = true;
				return;
			}
		}
			}
		catch (Exception ex)
		{
			Logger.Log($"Drop failed: {ex.Message}");
		}
	}

	private static List<string> VideoBrowseGlobPatterns()
	{
		string[] bases = ["mp4", "mkv", "mov", "m4v"];
		var list = new List<string>(bases.Length * 2);
		foreach (var b in bases)
		{
			list.Add($"*.{b}");
			list.Add($"*.{b.ToUpperInvariant()}");
		}

		return list;
	}

	private async void BrowseFileButton_OnClick(object sender, RoutedEventArgs e)
	{
		var topLevel = TopLevel.GetTopLevel(this);
		var file = await topLevel!.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
		{
			Title = "Select video for Resolve audio remux",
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
			((MP4ViewModelBase)DataContext!).SetFileCommand.Execute(file[0].Path.LocalPath);
	}

	private async void BrowseFolderButton_OnClick(object sender, RoutedEventArgs e)
	{
		var topLevel = TopLevel.GetTopLevel(this);
		var folder = await topLevel!.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
		{
			Title = "Select folder of videos for Resolve audio remux",
			AllowMultiple = false,
		});

		if (folder.Count > 0)
			((MP4ViewModelBase)DataContext!).SetFileCommand.Execute(folder[0].Path.LocalPath);
	}
}
