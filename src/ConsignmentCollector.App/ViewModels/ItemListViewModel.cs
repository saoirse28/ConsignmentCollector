using System.Collections.ObjectModel;
using System.Windows.Input;
using ConsignmentCollector.Application.DTOs;
using ConsignmentCollector.Application.Interfaces;
using ConsignmentCollector.Application.Services;

namespace ConsignmentCollector.App.ViewModels;

/// <summary>
/// Displays the user's consignment items with search and sync controls.
/// </summary>
public sealed class ItemListViewModel : BaseViewModel
{
    private readonly ConsignmentItemService _itemService;
    private readonly ISyncService _syncService;
    private readonly IConnectivityService _connectivity;
    private readonly ILogger<ItemListViewModel> _logger;

    public ItemListViewModel(
        ConsignmentItemService itemService,
        ISyncService syncService,
        IConnectivityService connectivity,
        ILogger<ItemListViewModel> logger)
    {
        _itemService = itemService;
        _syncService = syncService;
        _connectivity = connectivity;
        _logger = logger;

        Title = "My Items";
        Items = new ObservableCollection<ConsignmentItemDto>();

        LoadCommand = new Command(async () => await LoadAsync());
        SearchCommand = new Command<string>(async q => await SearchAsync(q));
        SyncCommand = new Command(async () => await SyncAsync());
        AddCommand = new Command(async () => await GoToAddAsync());
        ItemTappedCommand = new Command<ConsignmentItemDto>(async item => await GoToDetailAsync(item));
    }

    public ObservableCollection<ConsignmentItemDto> Items { get; }

    public ICommand LoadCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand SyncCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand ItemTappedCommand { get; }

    private int _pendingSyncCount;
    public int PendingSyncCount
    {
        get => _pendingSyncCount;
        set => SetProperty(ref _pendingSyncCount, value);
    }

    private bool _isOnline;
    public bool IsOnline
    {
        get => _isOnline;
        set => SetProperty(ref _isOnline, value);
    }

    private string? _syncStatus;
    public string? SyncStatus
    {
        get => _syncStatus;
        set => SetProperty(ref _syncStatus, value);
    }

    private decimal _totalValue;
    public decimal TotalValue
    {
        get => _totalValue;
        set => SetProperty(ref _totalValue, value);
    }

    public async Task LoadAsync()
    {
        await RunAsync(async () =>
        {
            IsOnline = _connectivity.IsConnected;
            PendingSyncCount = await _syncService.GetPendingChangesCountAsync();

            var items = await _itemService.GetAllAsync();
            Items.Clear();
            foreach (var item in items)
                Items.Add(item);

            TotalValue = items.Sum(i => i.AskingPrice);
            _logger.LogDebug("Loaded {Count} items, total value: {Value}", Items.Count, TotalValue);
        });
    }

    private async Task SearchAsync(string? query)
    {
        await RunAsync(async () =>
        {
            var results = string.IsNullOrWhiteSpace(query)
                ? await _itemService.GetAllAsync()
                : await _itemService.SearchAsync(query);

            Items.Clear();
            foreach (var item in results)
                Items.Add(item);

            TotalValue = Items.Sum(i => i.AskingPrice);
        });
    }

    private async Task SyncAsync()
    {
        await RunAsync(async () =>
        {
            SyncStatus = "Syncing...";
            var result = await _syncService.SyncAsync();

            SyncStatus = result.Success
                ? $"✓ Pushed {result.Pushed}, pulled {result.Pulled}"
                : $"✗ {result.ErrorMessage}";

            PendingSyncCount = await _syncService.GetPendingChangesCountAsync();

            // Reload to reflect sync changes
            await LoadAsync();
        });
    }

    private async Task GoToAddAsync()
    {
        await Shell.Current.GoToAsync("//item/edit");
    }

    private async Task GoToDetailAsync(ConsignmentItemDto item)
    {
        await Shell.Current.GoToAsync($"//item/detail?id={item.Id}");
    }
}
