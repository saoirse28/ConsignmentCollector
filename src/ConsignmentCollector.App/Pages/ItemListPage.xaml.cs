using ConsignmentCollector.App.ViewModels;

namespace ConsignmentCollector.App.Pages;

public partial class ItemListPage : ContentPage
{
    private readonly ItemListViewModel _vm;

    public ItemListPage(ItemListViewModel vm)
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
