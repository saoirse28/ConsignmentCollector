using ConsignmentCollector.App.ViewModels;

namespace ConsignmentCollector.App.Pages;

public partial class ItemDetailPage : ContentPage
{
    private readonly ItemDetailViewModel _vm;

    public ItemDetailPage(ItemDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}
