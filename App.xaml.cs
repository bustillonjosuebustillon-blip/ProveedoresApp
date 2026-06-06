using ProveedoresApp.Views;

namespace ProveedoresApp;

public partial class App : Application
{
    public App(ProveedorPage page)
    {
        InitializeComponent();

        MainPage = new NavigationPage(page);
    }
}