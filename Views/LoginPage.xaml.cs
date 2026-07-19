using System.Text.RegularExpressions;

namespace AppRastreo.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void BtnLogin_Clicked(object sender, EventArgs e)
    {
        if (!ValidarCampos())
            return;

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

    private bool ValidarCampos()
    {
        bool esValido = true;

        // Validar correo vacío
        if (string.IsNullOrWhiteSpace(txtCorreo.Text))
        {
            MostrarError(lblErrorCorreo, "El correo es obligatorio");
            esValido = false;
        }
        // Validar formato de correo
        else if (!EsCorreoValido(txtCorreo.Text))
        {
            MostrarError(lblErrorCorreo, "El formato del correo no es válido");
            esValido = false;
        }
        else
        {
            OcultarError(lblErrorCorreo);
        }

        // Validar contraseña vacía
        if (string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            MostrarError(lblErrorPassword, "La contraseña es obligatoria");
            esValido = false;
        }
        else
        {
            OcultarError(lblErrorPassword);
        }

        return esValido;
    }

    private bool EsCorreoValido(string correo)
    {
        string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(correo, patron);
    }

    private void MostrarError(Label label, string mensaje)
    {
        label.Text = mensaje;
        label.IsVisible = true;
    }

    private void OcultarError(Label label)
    {
        label.IsVisible = false;
    }

    private async void BtnRegistro_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegistroPage());
    }
}