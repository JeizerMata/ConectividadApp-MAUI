using System.Net.Http.Json;
using ConectividadApp.Models;

namespace ConectividadApp.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly ConnectivityService _connectivity;

    public ApiService(ConnectivityService connectivity)
    {
        _connectivity = connectivity;
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://dummyjson.com/"),
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

    public async Task<List<Producto>> ObtenerProductosAsync()
    {
        if (!_connectivity.HayConexion())
            throw new InvalidOperationException("No hay conexión a internet. Verifica tu conexión e intenta de nuevo.");

        try
        {
            var response = await _httpClient.GetAsync("products?limit=20");

            if (!response.IsSuccessStatusCode)
            {
                var statusCode = (int)response.StatusCode;
                throw new HttpRequestException($"Error del servidor (código {statusCode}). Intenta más tarde.");
            }

            var data = await response.Content.ReadFromJsonAsync<ProductoResponse>();
            return data?.Products ?? [];
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (TaskCanceledException)
        {
            throw new TaskCanceledException("La solicitud tardó demasiado (tiempo de espera agotado). Verifica tu conexión e intenta de nuevo.");
        }
        catch (HttpRequestException ex) when (ex.Message.StartsWith("Error del servidor"))
        {
            throw;
        }
        catch (HttpRequestException)
        {
            throw new HttpRequestException("Error de comunicación con el servidor. Verifica tu conexión e intenta de nuevo.");
        }
    }

    public async Task<Producto?> ObtenerProductoAsync(int id)
    {
        if (!_connectivity.HayConexion())
            throw new InvalidOperationException("No hay conexión a internet.");

        try
        {
            var response = await _httpClient.GetAsync($"products/{id}");

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Error del servidor (código {(int)response.StatusCode}).");

            return await response.Content.ReadFromJsonAsync<Producto>();
        }
        catch (TaskCanceledException)
        {
            throw new TaskCanceledException("Tiempo de espera agotado.");
        }
    }
}
