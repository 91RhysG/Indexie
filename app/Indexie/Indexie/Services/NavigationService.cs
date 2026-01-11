using System;
using System.Collections.Generic;
using System.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Indexie.Interfaces;
using Indexie.ViewModels;

namespace Indexie.Services;

public class NavigationService : ObservableObject, INavigationService
{
    private NavigationService()
    {
    }

    public static NavigationService Instance { get; } = new NavigationService();

    private ViewModelBase? _currentViewModel;
    private Dictionary<Type, Func<INavigationService, ViewModelBase>> _viewModelFactories = new();


    public void RegisterViewModel<TViewModel>(Func<INavigationService, TViewModel> factory)
        where TViewModel : ViewModelBase
    {
        _viewModelFactories[typeof(TViewModel)] = navService => factory(navService)!;
    }

    public void NavigateTo<TViewModel>() where TViewModel : ViewModelBase
    {
        if (_viewModelFactories.TryGetValue(typeof(TViewModel), out var factory))
        {
            var viewModel = factory(this);
            CurrentViewModel = viewModel;
        }

        else
        {
            throw new InvalidOperationException($"ViewModel of type {typeof(TViewModel)} is not registered.");
        }
    }

    public ViewModelBase? CurrentViewModel
    {
        get => _currentViewModel;
        private set => this.SetProperty(ref _currentViewModel, value);
    }
}