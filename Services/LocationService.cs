using AppRastreo.Models;

namespace AppRastreo.Services;

public class LocationService
{
    public async Task<Location?> ObtenerUbicacionAsync()
    {
        try
        {
            var request = new GeolocationRequest(
                GeolocationAccuracy.Best,
                TimeSpan.FromSeconds(30));

            var ubicacion =
                await Geolocation.Default.GetLocationAsync(request);

            return ubicacion;
        }
        catch (FeatureNotSupportedException)
        {
            throw new Exception("El GPS no es compatible con este dispositivo.");
        }
        catch (FeatureNotEnabledException)
        {
            throw new Exception("El GPS está desactivado. Actívalo en la configuración del dispositivo.");
        }
        catch (PermissionException)
        {
            throw new Exception("No se otorgaron los permisos de ubicación.");
        }
        catch (Exception ex)
        {
            throw new Exception($"Error obteniendo ubicación: {ex.Message}");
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