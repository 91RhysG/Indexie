using Avalonia.Controls;
using Indexie.Services;
using Indexie.ViewModels;

namespace Indexie.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext = new MainWindowViewModel();
        NavigationService.Instance.NavigateTo<LandingPageViewModel>();
    }
}