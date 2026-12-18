using CommunityToolkit.Mvvm.ComponentModel;
using MP4Tools.Services;

namespace MP4Tools.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
	public WizardViewModel WizardViewModel { get; }
	public TrimWizardViewModel TrimWizardViewModel { get; }
	public OptionsViewModel OptionsViewModel { get; }
	public EditViewModel EditViewModel { get; }
	public LogViewModel LogViewModel { get; }

	[ObservableProperty]
	private int _selectedTabIndex;

	public MainWindowViewModel(AppUserSettings settings)
	{
		WizardViewModel = new WizardViewModel();
		TrimWizardViewModel = new TrimWizardViewModel();
		OptionsViewModel = new OptionsViewModel(settings);
		EditViewModel = new EditViewModel(new CombineViewModel());
		LogViewModel = new LogViewModel(NavigateToLogSource);
	}

	private void NavigateToLogSource()
	{
		switch (LogOperationTracker.Current)
		{
			case LogOperationSource.Combine:
				SelectedTabIndex = 0;
				break;
			case LogOperationSource.Trim:
				SelectedTabIndex = 1;
				break;
			case LogOperationSource.AudioEncode:
				SelectedTabIndex = 2;
				EditViewModel.SelectedTabIndex = 0;
				break;
			case LogOperationSource.RewriteIntro:
				SelectedTabIndex = 2;
				EditViewModel.SelectedTabIndex = 1;
				break;
			case LogOperationSource.GenerateIntro:
			case LogOperationSource.ReplaceSegment:
				SelectedTabIndex = 2;
				EditViewModel.SelectedTabIndex = 2;
				break;
		}
	}
}
