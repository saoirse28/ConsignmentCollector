using ConsignmentCollector.Application.Interfaces;

namespace ConsignmentCollector.App.Services;

/// <summary>
/// Platform biometric authentication using .NET MAUI Essentials.
/// Supports fingerprint (Android) and Face ID / Touch ID (iOS/macOS).
/// </summary>
public sealed class BiometricService : IBiometricService
{
    public async Task<bool> IsAvailableAsync()
    {
        try
        {
            var status = await Microsoft.Maui.Authentication.Fingerprint
                .FingerprintAuthentication.Default
                .AuthenticateAsync(new Microsoft.Maui.Authentication.Fingerprint
                    .FingerprintAuthenticationRequestConfig("Verify identity")
                {
                    AllowPasswordAuth = true,
                    CancelTitle = "Cancel",
                });
            // If we got here without exception, biometric is available
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> AuthenticateAsync(string reason)
    {
        try
        {
            var request = new Microsoft.Maui.Authentication.Fingerprint
                .FingerprintAuthenticationRequestConfig(reason)
            {
                AllowPasswordAuth = true,
                CancelTitle = "Cancel",
                FallbackTitle = "Use PIN",
                NegativeButtonText = "Cancel",
            };

            var result = await Microsoft.Maui.Authentication.Fingerprint
                .FingerprintAuthentication.Default
                .AuthenticateAsync(request);

            return result == Microsoft.Maui.Authentication.Fingerprint
                .FingerprintAuthenticationResultStatus.Success;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
