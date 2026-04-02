namespace ConsignmentCollector.Application.Interfaces;

/// <summary>
/// Abstraction over platform connectivity detection.
/// </summary>
public interface IConnectivityService
{
    bool IsConnected { get; }
    event EventHandler<bool> ConnectivityChanged;
}
