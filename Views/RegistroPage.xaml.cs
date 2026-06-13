using AppRastreo.Models;

namespace AppRastreo.Views;

public partial class RegistroPage : ContentPage
{
    public RegistroPage()
    {
        InitializeComponent();
    }

    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        try
        {
            Usuario usuario = new()
            {
                Nombre = txtNombre.Text,
                Correo = txtCorreo.Text,
                Password = txtPassword.Text
            };

            await App.Database.RegistrarUsuarioAsync(usuario);

            await DisplayAlert(
                "Correcto",
                "Usuario registrado",
                "Aceptar");

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Error",
                ex.Message,
                "Aceptar");
        }
    }
}