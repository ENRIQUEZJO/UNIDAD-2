using AppRastreo.Services;

namespace AppRastreo.Views;

public partial class UbicacionPage : ContentPage
{
    private readonly LocationService _locationService;
    private readonly ShareService _shareService;

    private double _latitud;
    private double _longitud;

    public UbicacionPage()
    {
        InitializeComponent();

        _locationService = new LocationService();
        _shareService = new ShareService();
    }

    private async void BtnUbicacion_Clicked(
        object sender,
        EventArgs e)
    {
        try
        {
            var permiso =
                await Permissions.RequestAsync<
                Permissions.LocationWhenInUse>();

            if (permiso != PermissionStatus.Granted)
            {
                await DisplayAlert(
                    "Permiso requerido",
                    "Debe aceptar el permiso de ubicación.",
                    "Aceptar");

                return;
            }

            var location =
                await _locationService.ObtenerUbicacionAsync();

            if (location == null)
            {
                await DisplayAlert(
                    "Error",
                    "No se pudo obtener ubicación.",
                    "Aceptar");

                return;
            }

            _latitud = location.Latitude;
            _longitud = location.Longitude;

            lblLatitud.Text =
                $"Latitud: {_latitud:F6}";

            lblLongitud.Text =
                $"Longitud: {_longitud:F6}";

            lblFecha.Text =
                $"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";

            await _locationService.GuardarUbicacionAsync(
                _latitud,
                _longitud);

            await DisplayAlert(
                "Éxito",
                "Ubicación obtenida correctamente.",
                "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Error",
                ex.ToString(),
                "Aceptar");
        }
    }

    private async void BtnCompartir_Clicked(
        object sender,
        EventArgs e)
    {
        if (_latitud == 0 && _longitud == 0)
        {
            await DisplayAlert(
                "Aviso",
                "Primero debe obtener una ubicación.",
                "Aceptar");

            return;
        }

        await _shareService.CompartirUbicacionAsync(
            _latitud,
            _longitud);
    }
}