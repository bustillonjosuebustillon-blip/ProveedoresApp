using ProveedoresApp;
using ProveedoresApp.Services;
using ProveedoresApp.ViewModels;
using ProveedoresApp.Views;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>();

        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<ProveedorViewModel>();
        builder.Services.AddSingleton<ProveedorPage>();

        return builder.Build();
    }
}