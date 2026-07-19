using AppRastreo.Services;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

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
            // =========================================================================
            // 4. NUEVO CÓDIGO: ACTUALIZAR EL MAPA VISUAL
            // =========================================================================

            // Creamos la ubicación compatible con el mapa
            Location posicionMapa = new Location(_latitud, _longitud);

            // Movemos la cámara del mapa hacia tus coordenadas con un radio de 500 metros
            mapaUsuario.MoveToRegion(MapSpan.FromCenterAndRadius(posicionMapa, Distance.FromMeters(500)));

            // Limpiamos pines anteriores para que no se llene el mapa si presionas el botón muchas veces
            mapaUsuario.Pins.Clear();

            // Creamos el nuevo marcador
            var pinUbicacion = new Pin
            {
                Label = "Ubicación Actual",
                Address = $"Lat: {_latitud:F4}, Lon: {_longitud:F4}",
                Type = PinType.Place,
                Location = posicionMapa
            };

            // Añadimos el pin al mapa
            mapaUsuario.Pins.Add(pinUbicacion);

            // =========================================================================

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