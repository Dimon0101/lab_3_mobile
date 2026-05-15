using Lab_3_mobile.Data;
using Lab_3_mobile.Repositories;
using Lab_3_mobile.ViewModels;
using Lab_3_mobile.Views;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Hosting;

namespace Lab_3_mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // ── Database ──
        builder.Services.AddDbContext<AirlineDbContext>();

        // ── Repositories ──
        builder.Services.AddScoped<IAircraftRepository, AircraftRepository>();

        // ── ViewModels ──
        builder.Services.AddTransient<AircraftListViewModel>();
        builder.Services.AddTransient<AircraftDetailViewModel>();

        // ── Pages ──
        builder.Services.AddTransient<AircraftListPage>();
        builder.Services.AddTransient<AircraftDetailPage>();

        // ── App ──
        builder.Services.AddSingleton<App>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
