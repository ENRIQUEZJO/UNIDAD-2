using AppRastreo.Models;

namespace AppRastreo.Services;

public class LocationService
{
    public async Task<Location?> ObtenerUbicacionAsync()
    {
        try
        {
            // Intentar obtener la última ubicación conocida
            var ultimaUbicacion =
                await Geolocation.Default.GetLastKnownLocationAsync();

            if (ultimaUbicacion != null)
                return ultimaUbicacion;

            // Obtener ubicación actual
            var request = new GeolocationRequest(
                GeolocationAccuracy.Best,
                TimeSpan.FromSeconds(30));

            var ubicacion =
                await Geolocation.Default.GetLocationAsync(request);

            return ubicacion;
        }
        catch (Exception ex)
        {
            throw new Exception(
                $"Error obteniendo ubicación: {ex.Message}");
        }
    }

    public async Task GuardarUbicacionAsync(
        double latitud,
        double longitud)
    {
        await App.Database.GuardarUbicacionAsync(
            new HistorialUbicacion
            {
                Latitud = latitud,
                Longitud = longitud,
                Fecha = DateTime.Now
            });
    }
}