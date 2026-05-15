using Lab_3_mobile.Data;
using Lab_3_mobile.Views;

namespace Lab_3_mobile;

public partial class App : Application
{
    private static IServiceProvider? _services;

    public App(IServiceProvider services, AirlineDbContext context)
    {
        InitializeComponent();
        _services = services;

        // Створює БД і таблиці при першому запуску
        context.Database.EnsureCreated();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var listPage = _services!.GetRequiredService<AircraftListPage>();
        var navPage = new NavigationPage(listPage)
        {
            BarBackgroundColor = Color.FromArgb("#1A237E"),
            BarTextColor = Colors.White
        };
        return new Window(navPage);
    }

    public static T GetService<T>() where T : notnull
        => _services!.GetRequiredService<T>();
}
