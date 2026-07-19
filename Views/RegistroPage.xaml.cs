using System.Text.RegularExpressions;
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
        if (!ValidarCampos())
            return;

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

    private bool ValidarCampos()
    {
        bool esValido = true;

        // Validar nombre vacío
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            MostrarError(lblErrorNombre, "El nombre es obligatorio");
            esValido = false;
        }
        else
        {
            OcultarError(lblErrorNombre);
        }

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
        // Validar longitud mínima
        else if (txtPassword.Text.Length < 6)
        {
            MostrarError(lblErrorPassword, "La contraseña debe tener al menos 6 caracteres");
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
}