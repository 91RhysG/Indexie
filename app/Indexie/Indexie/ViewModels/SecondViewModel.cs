using CommunityToolkit.Mvvm.Input;
using Indexie.Interfaces;
using Indexie.Services;

namespace Indexie.ViewModels;

public partial class SecondViewModel : ViewModelBase
{
    public IRelayCommand GoTo { get; }

    public SecondViewModel()
    {
        INavigationService navService = NavigationService.Instance;
        GoTo = new RelayCommand(() => navService.NavigateTo<LandingPageViewModel>());
    }
}