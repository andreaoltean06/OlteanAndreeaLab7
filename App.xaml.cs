using OlteanAndreeaLab7.Data;

namespace OlteanAndreeaLab7;

public partial class App : Application
{
    static ShoppingListDatabase? database;

    public static ShoppingListDatabase Database
    {
        get
        {
            if (database == null)
            {
                database = new ShoppingListDatabase();
            }
            return database;
        }
    }

    public App()
    {
        InitializeComponent();

        MainPage = new AppShell();
    }
}