using AppRastreo.Data;

namespace AppRastreo;

public partial class App : Application
{
    public static AppDatabase Database { get; private set; }

    public App()
    {
        InitializeComponent();

        string dbPath =
            Path.Combine(
                FileSystem.AppDataDirectory,
                "AppRastreo.db3");

        Database = new AppDatabase(dbPath);

        MainPage =
            new NavigationPage(
                new Views.LoginPage());
    }
}