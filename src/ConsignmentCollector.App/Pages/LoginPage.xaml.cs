using ConsignmentCollector.App.ViewModels;

namespace ConsignmentCollector.App.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Auto-trigger biometric on appear
        if (BindingContext is LoginViewModel vm)
            await vm.AuthenticateAsync();
    }
}
