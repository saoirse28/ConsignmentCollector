using ConsignmentCollector.App.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace ConsignmentCollector.App;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Start at the login page (biometric gate)
        var loginPage = Handler!.MauiContext!.Services.GetRequiredService<LoginPage>();
        return new Window(new NavigationPage(loginPage));
    }
}
