namespace ConectividadApp.Services;

public class ConnectivityService
{
    public bool HayConexion()
    {
        return Connectivity.Current.NetworkAccess == NetworkAccess.Internet;
    }

    public event EventHandler<bool>? ConectividadCambio;

    public ConnectivityService()
    {
        Connectivity.Current.ConnectivityChanged += (s, e) =>
        {
            var conectado = e.NetworkAccess == NetworkAccess.Internet;
            ConectividadCambio?.Invoke(this, conectado);
        };
    }
}
