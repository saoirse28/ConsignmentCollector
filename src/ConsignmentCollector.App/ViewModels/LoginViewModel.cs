using System.Windows.Input;
using ConsignmentCollector.Application.Interfaces;

namespace ConsignmentCollector.App.ViewModels;

/// <summary>
/// Handles biometric authentication gate.
/// </summary>
public sealed class LoginViewModel : BaseViewModel
{
    private readonly IBiometricService _biometric;
    private readonly ILogger<LoginViewModel> _logger;

    public LoginViewModel(IBiometricService biometric, ILogger<LoginViewModel> logger)
    {
        _biometric = biometric;
        _logger = logger;
        Title = "Unlock";

        AuthenticateCommand = new Command(async () => await AuthenticateAsync());
    }

    public ICommand AuthenticateCommand { get; }

    private string? _statusMessage;
    public string? StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public async Task AuthenticateAsync()
    {
        await RunAsync(async () =>
        {
            StatusMessage = "Verifying identity...";
            _logger.LogDebug("Biometric authentication requested");

            var success = await _biometric.AuthenticateAsync("Unlock Consignment Collector");

            if (success)
            {
                _logger.LogInformation("Authentication succeeded");
                await Shell.Current.GoToAsync("//items");
            }
            else
            {
                _logger.LogWarning("Authentication failed");
                StatusMessage = "Authentication failed. Try again.";
            }
        });
    }
}
