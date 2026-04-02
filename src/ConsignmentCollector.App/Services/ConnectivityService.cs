using ConsignmentCollector.Application.Interfaces;

namespace ConsignmentCollector.App.Services;

/// <summary>
/// Wraps MAUI <see cref="Connectivity"/> for the application layer.
/// </summary>
public sealed class ConnectivityService : IConnectivityService, IDisposable
{
    public bool IsConnected =>
        Connectivity.Current.NetworkAccess == NetworkAccess.Internet;

    public event EventHandler<bool>? ConnectivityChanged;

    public ConnectivityService()
    {
        Connectivity.Current.ConnectivityChanged += OnConnectivityChanged;
    }

    private void OnConnectivityChanged(object? sender, ConnectivityChangedEventArgs e)
    {
        var connected = e.NetworkAccess == NetworkAccess.Internet;
        ConnectivityChanged?.Invoke(this, connected);
    }

    public void Dispose()
    {
        Connectivity.Current.ConnectivityChanged -= OnConnectivityChanged;
    }
}
