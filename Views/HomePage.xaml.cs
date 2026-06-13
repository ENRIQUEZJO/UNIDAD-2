namespace AppRastreo.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private async void BtnUbicacion_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new UbicacionPage());
    }

    private async void BtnHistorial_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new HistorialPage());
    }

    private async void BtnCompartir_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Información",
            "Primero obtenga su ubicación actual.",
            "Aceptar");
    }

    private async void BtnCerrarSesion_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new LoginPage());
    }
}