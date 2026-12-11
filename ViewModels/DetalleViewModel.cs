using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConectividadApp.Models;
using ConectividadApp.Services;

namespace ConectividadApp.ViewModels;

[QueryProperty(nameof(ProductoId), "id")]
public partial class DetalleViewModel : ObservableObject
{
    private readonly ApiService _api;

    public DetalleViewModel(ApiService api)
    {
        _api = api;
    }

    [ObservableProperty]
    private int _productoId;

    [ObservableProperty]
    private Producto? _producto;

    [ObservableProperty]
    private bool _estaCargando;

    [ObservableProperty]
    private bool _hayError;

    [ObservableProperty]
    private string _mensajeError = string.Empty;

    partial void OnProductoIdChanged(int value)
    {
        if (value > 0)
            CargarDetalleCommand.Execute(null);
    }

    [RelayCommand]
    private async Task CargarDetalle()
    {
        HayError = false;
        EstaCargando = true;

        try
        {
            Producto = await _api.ObtenerProductoAsync(ProductoId);

            var snackbar = Snackbar.Make($"Producto '{Producto?.Titulo}' cargado", actionButtonText: "OK", duration: TimeSpan.FromSeconds(3));
            await snackbar.Show();
        }
        catch (Exception ex)
        {
            HayError = true;
            MensajeError = ex.Message;
        }
        finally
        {
            EstaCargando = false;
        }
    }
}
