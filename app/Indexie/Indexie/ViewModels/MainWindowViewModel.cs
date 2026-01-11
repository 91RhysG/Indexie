using System.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Indexie.Interfaces;
using Indexie.Services;

namespace Indexie.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly INavigationService _navService;
    public ViewModelBase? CurrentViewModel => _navService.CurrentViewModel;
    public IRelayCommand NavigateToLandingCommand { get; }
    public IRelayCommand NavigateToSecondCommand { get; }

    public MainWindowViewModel()
    {
        _navService = NavigationService.Instance;
        NavigateToLandingCommand = new RelayCommand(() => _navService.NavigateTo<LandingPageViewModel>());
        NavigateToSecondCommand = new RelayCommand(() => _navService.NavigateTo<SecondViewModel>());

        if (_navService is INotifyPropertyChanged notify)
        {
            notify.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_navService.CurrentViewModel))
                {
                    OnPropertyChanged(nameof(CurrentViewModel));
                }
            };
        }
    }
}