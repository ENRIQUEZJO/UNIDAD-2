
using SQLite;

namespace AppRastreo.Models;

public class Usuario
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    [Unique]
    public string Correo { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
