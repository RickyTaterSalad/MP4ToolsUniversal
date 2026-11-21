using CommunityToolkit.Mvvm.ComponentModel;

namespace MP4Tools.ViewModels;

public partial class EditViewModel : ViewModelBase
{
	public AudioEncodeViewModel AudioEncodeViewModel { get; }
	public RewriteIntroViewModel RewriteIntroViewModel { get; }
	public ReplaceSegmentViewModel ReplaceSegmentViewModel { get; }

	[ObservableProperty]
	private int _selectedTabIndex;

	public EditViewModel(CombineViewModel combineViewModel)
	{
		AudioEncodeViewModel = new AudioEncodeViewModel();
		RewriteIntroViewModel = new RewriteIntroViewModel();
		ReplaceSegmentViewModel = new ReplaceSegmentViewModel(combineViewModel);
	}
}
