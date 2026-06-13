namespace AppRastreo.Views;

public partial class HistorialPage : ContentPage
{
    public HistorialPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        collectionHistorial.ItemsSource =
            await App.Database.ObtenerHistorialAsync();
    }
}