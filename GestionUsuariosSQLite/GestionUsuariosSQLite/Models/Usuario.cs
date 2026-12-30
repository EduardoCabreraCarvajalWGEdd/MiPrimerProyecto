using SQLite;

namespace GestionUsuariosSQLite.Models;

[Table("Usuarios")]
public class Usuario
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Nombre { get; set; } = string.Empty;

    [NotNull]
    public string Apellido { get; set; } = string.Empty;
}