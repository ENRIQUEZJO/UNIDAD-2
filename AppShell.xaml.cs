namespace AppRastreo;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(Views.HomePage), typeof(Views.HomePage));
        Routing.RegisterRoute(nameof(Views.HistorialPage), typeof(Views.HistorialPage));
        Routing.RegisterRoute(nameof(Views.UbicacionPage), typeof(Views.UbicacionPage));
        Routing.RegisterRoute(nameof(Views.RegistroPage), typeof(Views.RegistroPage));
    }
}
