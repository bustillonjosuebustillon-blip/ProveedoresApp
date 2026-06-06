using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProveedoresApp.Models;
using ProveedoresApp.Services;
using System.Collections.ObjectModel;

namespace ProveedoresApp.ViewModels
{
    public partial class ProveedorViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private string nombre;

        [ObservableProperty]
        private string telefono;

        [ObservableProperty]
        private string correo;

        [ObservableProperty]
        private string direccion;

        [ObservableProperty]
        private Proveedor proveedorSeleccionado;

        public ObservableCollection<Proveedor> Proveedores { get; } = new();

        public ProveedorViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            CargarProveedoresCommand.Execute(null);
        }

        [RelayCommand]
        async Task CargarProveedores()
        {
            Proveedores.Clear();

            var lista = await _databaseService.GetProveedores();

            foreach (var item in lista)
            {
                Proveedores.Add(item);
            }
        }

        [RelayCommand]
        async Task AgregarProveedor()
        {
            var proveedor = new Proveedor
            {
                Nombre = Nombre,
                Telefono = Telefono,
                Correo = Correo,
                Direccion = Direccion
            };

            await _databaseService.AddProveedor(proveedor);

            LimpiarCampos();

            await CargarProveedores();
        }

        [RelayCommand]
        async Task EditarProveedor()
        {
            if (ProveedorSeleccionado == null)
                return;

            ProveedorSeleccionado.Nombre = Nombre;
            ProveedorSeleccionado.Telefono = Telefono;
            ProveedorSeleccionado.Correo = Correo;
            ProveedorSeleccionado.Direccion = Direccion;

            await _databaseService.UpdateProveedor(ProveedorSeleccionado);

            LimpiarCampos();

            await CargarProveedores();
        }

        [RelayCommand]
        async Task EliminarProveedor()
        {
            if (ProveedorSeleccionado == null)
                return;

            await _databaseService.DeleteProveedor(ProveedorSeleccionado);

            LimpiarCampos();

            await CargarProveedores();
        }

        partial void OnProveedorSeleccionadoChanged(Proveedor value)
        {
            if (value == null)
                return;

            Nombre = value.Nombre;
            Telefono = value.Telefono;
            Correo = value.Correo;
            Direccion = value.Direccion;
        }

        private void LimpiarCampos()
        {
            Nombre = "";
            Telefono = "";
            Correo = "";
            Direccion = "";

            ProveedorSeleccionado = null;
        }
    }
}