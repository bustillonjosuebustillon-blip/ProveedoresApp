using SQLite;
using ProveedoresApp.Models;

namespace ProveedoresApp.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        public async Task Init()
        {
            if (_database != null)
                return;

            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "proveedores.db");

            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<Proveedor>();
        }

        public async Task<List<Proveedor>> GetProveedores()
        {
            await Init();
            return await _database.Table<Proveedor>().ToListAsync();
        }

        public async Task<int> AddProveedor(Proveedor proveedor)
        {
            await Init();
            return await _database.InsertAsync(proveedor);
        }

        public async Task<int> UpdateProveedor(Proveedor proveedor)
        {
            await Init();
            return await _database.UpdateAsync(proveedor);
        }

        public async Task<int> DeleteProveedor(Proveedor proveedor)
        {
            await Init();
            return await _database.DeleteAsync(proveedor);
        }
    }
}