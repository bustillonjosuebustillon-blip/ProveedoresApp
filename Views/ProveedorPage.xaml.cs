using ProveedoresApp.ViewModels;

namespace ProveedoresApp.Views;

public partial class ProveedorPage : ContentPage
{
    public ProveedorPage(ProveedorViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}