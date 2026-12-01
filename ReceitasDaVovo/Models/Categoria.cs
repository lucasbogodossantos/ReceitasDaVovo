using SQLite;

namespace ReceitasDaVovo.Models;

public class Categoria
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;
}
