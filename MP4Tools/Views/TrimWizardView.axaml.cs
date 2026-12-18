using System;
using System.Threading;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using MP4Tools.ViewModels;
using MP4ToolsLib;

using MP4Tools;

namespace MP4Tools.Views;

public partial class TrimWizardView : UserControl
{
	private static readonly DataFormat<StartStopRange> StartStopRangeFormat =
		DataFormat.CreateInProcessFormat<StartStopRange>("TrimWizardStartStopRange");

	private CancellationTokenSource _hoverTipCts;
	private Control _hoverTipTarget;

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
		try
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
		catch (Exception ex)
		{
			Logger.Log($"Drop failed: {ex.Message}");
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

	private async void OnTrimRangePointerEntered(object sender, PointerEventArgs e)
	{
		if (sender is not Control control || control.DataContext is not StartStopRange range)
			return;
		if (GetTrim() is not { } trim)
			return;

		_hoverTipCts?.Cancel();
		_hoverTipCts?.Dispose();
		var cts = new CancellationTokenSource();
		_hoverTipCts = cts;
		_hoverTipTarget = control;

		var startText = range.StartRange?.ToString() ?? "00:00:00";
		var endText = range.EndRangeDisplay;
		ToolTip.SetTip(control, BuildHoverTipContent(null, null, startText, endText, "Loading frames…"));

		try
		{
			var loaded = await trim.GetOrLoadRangeHoverPreviewsAsync(range, cts.Token).ConfigureAwait(true);
			if (cts.IsCancellationRequested || !ReferenceEquals(_hoverTipTarget, control))
				return;

			if (loaded == null)
			{
				ToolTip.SetTip(control, BuildHoverTipContent(null, null, startText, endText, "Preview unavailable"));
				return;
			}

			ToolTip.SetTip(control, BuildHoverTipContent(loaded.Value.Start, loaded.Value.End, startText, endText, null));
		}
		catch (OperationCanceledException)
		{
			// superseded
		}
		catch (Exception)
		{
			if (!cts.IsCancellationRequested && ReferenceEquals(_hoverTipTarget, control))
				ToolTip.SetTip(control, BuildHoverTipContent(null, null, startText, endText, "Preview failed"));
		}
	}

	private void OnTrimRangePointerExited(object sender, PointerEventArgs e)
	{
		if (!ReferenceEquals(sender, _hoverTipTarget))
			return;

		_hoverTipCts?.Cancel();
		_hoverTipTarget = null;
	}

	private static Control BuildHoverTipContent(
		Bitmap startImage,
		Bitmap endImage,
		string startText,
		string endText,
		string status)
	{
		var root = new StackPanel
		{
			Orientation = Orientation.Vertical,
			Spacing = 8,
			MaxWidth = 720,
		};

		if (!string.IsNullOrWhiteSpace(status))
		{
			root.Children.Add(new TextBlock
			{
				Text = status,
				Opacity = 0.7,
				FontSize = 12,
			});
		}

		var row = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 12,
		};

		row.Children.Add(BuildHoverThumbColumn("Start", startText, startImage));
		row.Children.Add(BuildHoverThumbColumn("End", endText, endImage));
		root.Children.Add(row);
		return root;
	}

	private static Control BuildHoverThumbColumn(string title, string timeText, Bitmap image)
	{
		var column = new StackPanel
		{
			Orientation = Orientation.Vertical,
			Spacing = 4,
			Width = 320,
		};

		column.Children.Add(new TextBlock
		{
			Text = title,
			FontSize = 11,
			Opacity = 0.7,
		});
		column.Children.Add(new TextBlock
		{
			Text = timeText ?? string.Empty,
			FontFamily = new FontFamily("Consolas, monospace"),
			FontSize = 12,
			Opacity = 0.9,
		});

		var frame = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(0x18, 0, 0, 0)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(0x33, 0xFF, 0xFF, 0xFF)),
			BorderThickness = new Avalonia.Thickness(1),
			CornerRadius = new Avalonia.CornerRadius(4),
			Padding = new Avalonia.Thickness(4),
			MinHeight = 140,
			Child = image == null
				? new TextBlock
				{
					Text = "—",
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center,
					Opacity = 0.4,
				}
				: new Image
				{
					Source = image,
					Stretch = Stretch.Uniform,
					MaxHeight = 200,
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center,
				},
		};
		column.Children.Add(frame);
		return column;
	}
}
