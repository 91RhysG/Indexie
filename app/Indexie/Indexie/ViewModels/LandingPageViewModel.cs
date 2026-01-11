using CommunityToolkit.Mvvm.Input;
using Indexie.Interfaces;
using Indexie.Services;

namespace Indexie.ViewModels;

public partial class LandingPageViewModel : ViewModelBase
{
    public IRelayCommand GoTo { get; }

    public LandingPageViewModel()
    {
        INavigationService _navService = NavigationService.Instance;
        GoTo = new RelayCommand(() => _navService.NavigateTo<SecondViewModel>());
    }
}