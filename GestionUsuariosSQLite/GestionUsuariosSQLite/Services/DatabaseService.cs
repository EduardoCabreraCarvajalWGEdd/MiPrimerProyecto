using SQLite;
using GestionUsuariosSQLite.Models;

namespace GestionUsuariosSQLite.Services;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _database;

    public DatabaseService()
    {
        string ruta = Path.Combine(
            FileSystem.AppDataDirectory,
            "Usuarios.db3"
        );

        _database = new SQLiteAsyncConnection(ruta);
    }

    public async Task InicializarAsync()
    {
        await _database.CreateTableAsync<Usuario>();
    }

    public Task<int> AgregarAsync(Usuario usuario)
    {
        return _database.InsertAsync(usuario);
    }

    public Task<List<Usuario>> ObtenerTodosAsync()
    {
        return _database.Table<Usuario>().ToListAsync();
    }

    public Task<int> ActualizarAsync(Usuario usuario)
    {
        return _database.UpdateAsync(usuario);
    }

    public Task<int> EliminarAsync(Usuario usuario)
    {
        return _database.DeleteAsync(usuario);
    }
}