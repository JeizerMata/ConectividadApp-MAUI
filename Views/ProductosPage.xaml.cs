using ConectividadApp.ViewModels;

namespace ConectividadApp.Views;

public partial class ProductosPage : ContentPage
{
    private readonly ProductosViewModel _vm;

    public ProductosPage(ProductosViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_vm.Productos.Count == 0)
            _vm.CargarProductosCommand.Execute(null);
    }
}
