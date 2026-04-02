namespace ConsignmentCollector.Application.Interfaces;

/// <summary>
/// Platform biometric authentication abstraction.
/// </summary>
public interface IBiometricService
{
    Task<bool> IsAvailableAsync();
    Task<bool> AuthenticateAsync(string reason);
}
