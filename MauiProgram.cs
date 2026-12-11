using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using ConectividadApp.Services;
using ConectividadApp.ViewModels;
using ConectividadApp.Views;

namespace ConectividadApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<ConnectivityService>();
        builder.Services.AddSingleton<ApiService>();
        builder.Services.AddTransient<ProductosViewModel>();
        builder.Services.AddTransient<DetalleViewModel>();
        builder.Services.AddTransient<ProductosPage>();
        builder.Services.AddTransient<DetallePage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
