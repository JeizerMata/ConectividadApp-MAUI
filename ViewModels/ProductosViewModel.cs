using System.Collections.ObjectModel;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConectividadApp.Models;
using ConectividadApp.Services;

namespace ConectividadApp.ViewModels;

public partial class ProductosViewModel : ObservableObject
{
    private readonly ApiService _api;
    private readonly ConnectivityService _connectivity;

    public ProductosViewModel(ApiService api, ConnectivityService connectivity)
    {
        _api = api;
        _connectivity = connectivity;

        _connectivity.ConectividadCambio += (s, conectado) =>
        {
            SinConexion = !conectado;
            if (conectado && Productos.Count == 0)
                CargarProductosCommand.Execute(null);
        };

        SinConexion = !_connectivity.HayConexion();
    }

    public ObservableCollection<Producto> Productos { get; } = [];

    [ObservableProperty]
    private bool _estaCargando;

    [ObservableProperty]
    private bool _sinConexion;

    [ObservableProperty]
    private bool _hayError;

    [ObservableProperty]
    private string _mensajeError = string.Empty;

    [RelayCommand]
    private async Task CargarProductos()
    {
        HayError = false;
        MensajeError = string.Empty;
        EstaCargando = true;

        try
        {
            var productos = await _api.ObtenerProductosAsync();
            Productos.Clear();
            foreach (var p in productos)
                Productos.Add(p);

            var toast = Toast.Make($"Se cargaron {productos.Count} productos", ToastDuration.Short);
            await toast.Show();
        }
        catch (InvalidOperationException ex)
        {
            HayError = true;
            MensajeError = ex.Message;
        }
        catch (TaskCanceledException ex)
        {
            HayError = true;
            MensajeError = ex.Message;
        }
        catch (HttpRequestException ex)
        {
            HayError = true;
            MensajeError = ex.Message;
        }
        catch (Exception ex)
        {
            HayError = true;
            MensajeError = $"Error inesperado: {ex.Message}";
        }
        finally
        {
            EstaCargando = false;
        }
    }

    [RelayCommand]
    private async Task VerDetalle(Producto producto)
    {
        await Shell.Current.GoToAsync($"detalle?id={producto.Id}");
    }
}
