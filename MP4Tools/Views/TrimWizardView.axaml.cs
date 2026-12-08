using Avalonia.Controls;
using Avalonia.Input;
using MP4Tools.ViewModels;
using MP4ToolsLib;

namespace MP4Tools.Views;

public partial class TrimWizardView : UserControl
{
	private static readonly DataFormat<StartStopRange> StartStopRangeFormat =
		DataFormat.CreateInProcessFormat<StartStopRange>("TrimWizardStartStopRange");

	public TrimWizardView()
	{
		InitializeComponent();
	}

	private TrimWizardViewModel GetWizard() => DataContext as TrimWizardViewModel;

	private TrimViewModel GetTrim() => GetWizard()?.Trim;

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

	private async void OnDrop(object sender, DragEventArgs e)
	{
		if (!FileDropHelper.HasFilePayload(e.DataTransfer) || GetWizard() is not { } wizard)
			return;

		var paths = await FileDropHelper.GetDroppedLocalPathsAsync(e.DataTransfer);
		foreach (var path in paths)
		{
			if (!FileDropHelper.IsVideoFilePath(path) && !CombineFile.IsSupportedVideoFile(path))
				continue;

			if (wizard.ReplaceInputVideo(path))
			{
				e.Handled = true;
				break;
			}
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
			await DragDrop.DoDragDropAsync(e, dragData, DragDropEffects.Move);
		}
	}

	private void OnListBoxItemDragOver(object sender, DragEventArgs e)
	{
		if (e.DataTransfer.Contains(StartStopRangeFormat))
		{
			e.DragEffects = DragDropEffects.Move;
			e.Handled = true;
		}
	}

	private async void OnListBoxItemDrop(object sender, DragEventArgs e)
	{
		if (sender is not Control control || control.DataContext is not StartStopRange targetData)
			return;
		if (GetTrim() is not { } vm)
			return;

		var sourceData = await ((IAsyncDataTransfer)e.DataTransfer).TryGetValueAsync(StartStopRangeFormat);
		if (sourceData == null || ReferenceEquals(sourceData, targetData))
			return;

		var index = vm.TrimRanges.IndexOf(targetData);
		if (index < 0)
			return;

		vm.TrimRanges.Remove(sourceData);
		if (index > vm.TrimRanges.Count)
			index = vm.TrimRanges.Count;
		vm.TrimRanges.Insert(index, sourceData);
		vm.SelectedStartStopRange = sourceData;
		e.Handled = true;
	}
}
