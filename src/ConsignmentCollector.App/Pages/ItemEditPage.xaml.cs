using ConsignmentCollector.App.ViewModels;

namespace ConsignmentCollector.App.Pages;

public partial class ItemEditPage : ContentPage
{
    private readonly ItemEditViewModel _vm;

    public ItemEditPage(ItemEditViewModel vm)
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
