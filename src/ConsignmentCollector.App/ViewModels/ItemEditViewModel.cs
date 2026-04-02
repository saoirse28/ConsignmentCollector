using System.Windows.Input;
using ConsignmentCollector.Application.DTOs;
using ConsignmentCollector.Application.Services;
using ConsignmentCollector.Domain.Enums;

namespace ConsignmentCollector.App.ViewModels;

/// <summary>
/// Create or edit a consignment item.
/// </summary>
[QueryProperty(nameof(ItemId), "id")]
public sealed class ItemEditViewModel : BaseViewModel
{
    private readonly ConsignmentItemService _itemService;
    private readonly ILogger<ItemEditViewModel> _logger;

    public ItemEditViewModel(ConsignmentItemService itemService, ILogger<ItemEditViewModel> logger)
    {
        _itemService = itemService;
        _logger = logger;
        Title = "New Item";

        SaveCommand = new Command(async () => await SaveAsync());
    }

    public ICommand SaveCommand { get; }

    private string _itemId = string.Empty;
    public string ItemId
    {
        get => _itemId;
        set => SetProperty(ref _itemId, value);
    }

    // --- Form fields ---
    private string _name = string.Empty;
    public string Name { get => _name; set => SetProperty(ref _name, value); }

    private string? _description;
    public string? Description { get => _description; set => SetProperty(ref _description, value); }

    private string? _sku;
    public string? Sku { get => _sku; set => SetProperty(ref _sku, value); }

    private string? _category;
    public string? Category { get => _category; set => SetProperty(ref _category, value); }

    private string? _brand;
    public string? Brand { get => _brand; set => SetProperty(ref _brand, value); }

    private string? _condition;
    public string? Condition { get => _condition; set => SetProperty(ref _condition, value); }

    private decimal _askingPrice;
    public decimal AskingPrice { get => _askingPrice; set => SetProperty(ref _askingPrice, value); }

    private decimal _minPrice;
    public decimal MinPrice { get => _minPrice; set => SetProperty(ref _minPrice, value); }

    private ItemStatus _status = ItemStatus.Draft;
    public ItemStatus Status { get => _status; set => SetProperty(ref _status, value); }

    private string _storeName = string.Empty;
    public string StoreName { get => _storeName; set => SetProperty(ref _storeName, value); }

    private string? _storeLocation;
    public string? StoreLocation { get => _storeLocation; set => SetProperty(ref _storeLocation, value); }

    private DateTime _dateConsigned = DateTime.UtcNow;
    public DateTime DateConsigned { get => _dateConsigned; set => SetProperty(ref _dateConsigned, value); }

    private DateTime? _expirationDate;
    public DateTime? ExpirationDate { get => _expirationDate; set => SetProperty(ref _expirationDate, value); }

    private string? _notes;
    public string? Notes { get => _notes; set => SetProperty(ref _notes, value); }

    public ItemStatus[] AvailableStatuses { get; } = Enum.GetValues<ItemStatus>();

    public async Task LoadAsync()
    {
        if (string.IsNullOrEmpty(ItemId)) return;

        await RunAsync(async () =>
        {
            var item = await _itemService.GetByIdAsync(Guid.Parse(ItemId));
            Name = item.Name;
            Description = item.Description;
            Sku = item.Sku;
            Category = item.Category;
            Brand = item.Brand;
            Condition = item.Condition;
            AskingPrice = item.AskingPrice;
            MinPrice = item.MinPrice;
            Status = item.Status;
            StoreName = item.StoreName;
            StoreLocation = item.StoreLocation;
            DateConsigned = item.DateConsigned;
            ExpirationDate = item.ExpirationDate;
            Notes = item.Notes;
            Title = $"Edit: {item.Name}";
            _logger.LogDebug("Loaded item for editing: {Id}", ItemId);
        });
    }

    private async Task SaveAsync()
    {
        await RunAsync(async () =>
        {
            var request = new UpsertItemRequest
            {
                Id = string.IsNullOrEmpty(ItemId) ? null : Guid.Parse(ItemId),
                Name = Name,
                Description = Description,
                Sku = Sku,
                Category = Category,
                Brand = Brand,
                Condition = Condition,
                AskingPrice = AskingPrice,
                MinPrice = MinPrice,
                Status = Status,
                StoreName = StoreName,
                StoreLocation = StoreLocation,
                DateConsigned = DateConsigned,
                ExpirationDate = ExpirationDate,
                Notes = Notes
            };

            await _itemService.UpsertAsync(request);
            _logger.LogInformation("Saved item {Name}", Name);
            await Shell.Current.GoToAsync("..");
        });
    }
}
