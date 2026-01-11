using System;
using Avalonia.Controls;
using Indexie.ViewModels;

namespace Indexie.Interfaces;

public interface INavigationService
{
    public void NavigateTo<TViewModel>() where TViewModel : ViewModelBase;

    public void RegisterViewModel<TViewModel>(Func<INavigationService, TViewModel> factory)
        where TViewModel : ViewModelBase;

    ViewModelBase? CurrentViewModel { get; }
}