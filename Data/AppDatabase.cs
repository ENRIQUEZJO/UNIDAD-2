using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SQLite;
using AppRastreo.Models;

namespace AppRastreo.Data;

public class AppDatabase
{
    private readonly SQLiteAsyncConnection _database;

    public AppDatabase(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);

        _database.CreateTableAsync<Usuario>().Wait();
        _database.CreateTableAsync<HistorialUbicacion>().Wait();
    }

    // Usuarios

    public Task<int> RegistrarUsuarioAsync(Usuario usuario)
    {
        return _database.InsertAsync(usuario);
    }

    public Task<List<Usuario>> ObtenerUsuariosAsync()
    {
        return _database.Table<Usuario>().ToListAsync();
    }

    public Task<Usuario> LoginAsync(string correo, string password)
    {
        return _database.Table<Usuario>()
            .FirstOrDefaultAsync(x =>
                x.Correo == correo &&
                x.Password == password);
    }

    // Historial

    public Task<int> GuardarUbicacionAsync(HistorialUbicacion ubicacion)
    {
        return _database.InsertAsync(ubicacion);
    }

    public Task<List<HistorialUbicacion>> ObtenerHistorialAsync()
    {
        return _database.Table<HistorialUbicacion>()
            .OrderByDescending(x => x.Fecha)
            .ToListAsync();
    }
}