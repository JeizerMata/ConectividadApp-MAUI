using ConectividadApp.ViewModels;

namespace ConectividadApp.Views;

public partial class DetallePage : ContentPage
{
    public DetallePage(DetalleViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
