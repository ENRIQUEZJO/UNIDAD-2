namespace AppRastreo.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void BtnLogin_Clicked(object sender, EventArgs e)
    {
        var usuario = await App.Database.LoginAsync(
            txtCorreo.Text,
            txtPassword.Text);

        if (usuario != null)
        {
            await Navigation.PushAsync(new HomePage());
        }
        else
        {
            await DisplayAlert(
                "Error",
                "Usuario o contraseña incorrectos",
                "Aceptar");
        }
    }

    private async void BtnRegistro_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegistroPage());
    }
}