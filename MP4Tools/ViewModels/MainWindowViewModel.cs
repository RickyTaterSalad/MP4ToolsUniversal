using CommunityToolkit.Mvvm.ComponentModel;
using MP4Tools.Services;

namespace MP4Tools.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
	public WizardViewModel WizardViewModel { get; }
	public CombineViewModel CombineViewModel { get; }
	public TrimWizardViewModel TrimWizardViewModel { get; }
	public TrimViewModel TrimViewModel { get; }
	public OptionsViewModel OptionsViewModel { get; }
	public EditViewModel EditViewModel { get; }
	public AiViewModel AiViewModel { get; }
	public LogViewModel LogViewModel { get; }

	[ObservableProperty]
	private int _selectedTabIndex;

	public MainWindowViewModel(AppUserSettings settings)
	{
		WizardViewModel = new WizardViewModel();
		CombineViewModel = new CombineViewModel();
		TrimWizardViewModel = new TrimWizardViewModel();
		TrimViewModel = TrimWizardViewModel.Trim;
		OptionsViewModel = new OptionsViewModel(settings);
		EditViewModel = new EditViewModel(CombineViewModel);
		AiViewModel = new AiViewModel();
		LogViewModel = new LogViewModel(NavigateToLogSource);
	}

	private void NavigateToLogSource()
	{
		switch (LogOperationTracker.Current)
		{
			case LogOperationSource.Combine:
				// Combine tab is hidden; Wizard owns the combine pipeline.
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
			case LogOperationSource.InningDetector:
				// AI tab is hidden; keep sub-tab selection for when it returns.
				AiViewModel.SelectedTabIndex = 0;
				break;
			case LogOperationSource.LrfInningDetector:
				AiViewModel.SelectedTabIndex = 1;
				break;
		}
	}
}
