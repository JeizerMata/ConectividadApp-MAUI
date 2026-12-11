using System.Text.Json.Serialization;

namespace ConectividadApp.Models;

public class Producto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("title")]
    public string Titulo { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Descripcion { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public decimal Precio { get; set; }

    [JsonPropertyName("thumbnail")]
    public string Imagen { get; set; } = string.Empty;

    [JsonPropertyName("category")]
    public string Categoria { get; set; } = string.Empty;

    [JsonPropertyName("rating")]
    public double Rating { get; set; }

    public string PrecioFormateado => $"${Precio:F2}";
}

public class ProductoResponse
{
    [JsonPropertyName("products")]
    public List<Producto> Products { get; set; } = [];

    [JsonPropertyName("total")]
    public int Total { get; set; }
}
