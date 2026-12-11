using ConectividadApp.Views;

namespace ConectividadApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("detalle", typeof(DetallePage));
    }
}
