using Indexie.ViewModels;

namespace Indexie.Services;

public static class ServiceManager
{
    public static void InitServices()
    {
        InitNavService();
    }

    private static void InitNavService()
    {
        var navService = NavigationService.Instance;
        navService.RegisterViewModel<LandingPageViewModel>(nav => new LandingPageViewModel());
        navService.RegisterViewModel<SecondViewModel>(nav => new SecondViewModel());
    }
}