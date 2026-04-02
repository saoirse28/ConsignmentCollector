using System.Windows.Input;
using ConsignmentCollector.Application.DTOs;
using ConsignmentCollector.Application.Services;

namespace ConsignmentCollector.App.ViewModels;

/// <summary>
/// Read-only view of a single consignment item.
/// </summary>
[QueryProperty(nameof(ItemId), "id")]
public sealed class ItemDetailViewModel : BaseViewModel
{
    private readonly ConsignmentItemService _itemService;
    private readonly ILogger<ItemDetailViewModel> _logger;

    public ItemDetailViewModel(ConsignmentItemService itemService, ILogger<ItemDetailViewModel> logger)
    {
        _itemService = itemService;
        _logger = logger;
        Title = "Item Details";

        EditCommand = new Command(async () => await GoToEditAsync());
        DeleteCommand = new Command(async () => await DeleteAsync());
        MarkSoldCommand = new Command(async () => await MarkSoldAsync());
    }

    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand MarkSoldCommand { get; }

    private string _itemId = string.Empty;
    public string ItemId
    {
        get => _itemId;
        set => SetProperty(ref _itemId, value);
    }

    private ConsignmentItemDto? _item;
    public ConsignmentItemDto? Item
    {
        get => _item;
        set => SetProperty(ref _item, value);
    }

    public async Task LoadAsync()
    {
        if (string.IsNullOrEmpty(ItemId)) return;

        await RunAsync(async () =>
        {
            Item = await _itemService.GetByIdAsync(Guid.Parse(ItemId));
            Title = Item.Name;
            _logger.LogDebug("Loaded item {Id}", ItemId);
        });
    }

    private async Task GoToEditAsync()
    {
        if (Item is null) return;
        await Shell.Current.GoToAsync($"//item/edit?id={Item.Id}");
    }

    private async Task DeleteAsync()
    {
        if (Item is null) return;

        var confirm = await Shell.Current.DisplayAlert(
            "Delete Item",
            $"Are you sure you want to delete \"{Item.Name}\"?",
            "Delete", "Cancel");

        if (!confirm) return;

        await RunAsync(async () =>
        {
            await _itemService.DeleteAsync(Item.Id);
            _logger.LogInformation("Deleted item {Id}", Item.Id);
            await Shell.Current.GoToAsync("..");
        });
    }

    private async Task MarkSoldAsync()
    {
        if (Item is null) return;

        var priceStr = await Shell.Current.DisplayPromptAsync(
            "Mark as Sold",
            $"Enter the sale price for \"{Item.Name}\":",
            "OK", "Cancel",
            keyboard: Keyboard.Numeric);

        if (priceStr is null || !decimal.TryParse(priceStr, out var price)) return;

        await RunAsync(async () =>
        {
            await _itemService.MarkSoldAsync(Item.Id, price);
            _logger.LogInformation("Marked item {Id} sold at {Price}", Item.Id, price);
            await LoadAsync();
        });
    }
}
