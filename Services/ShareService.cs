using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace AppRastreo.Services;

public class ShareService
{
    public async Task CompartirUbicacionAsync(
        double lat,
        double lon)
    {
        string url =
            $"https://maps.google.com/?q={lat},{lon}";

        await Share.Default.RequestAsync(
            new ShareTextRequest
            {
                Title = "Mi Ubicación",
                Text = url
            });
    }
}
