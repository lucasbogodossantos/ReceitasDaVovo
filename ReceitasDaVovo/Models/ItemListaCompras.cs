using SQLite;

namespace ReceitasDaVovo.Models;

public class ItemListaCompras
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    // Ex.: "Hortifruti", "Mercearia", "Laticínios"
    public string Categoria { get; set; } = string.Empty;

    public bool Marcado { get; set; }

    // Receita que originou este item (opcional)
    public int? ReceitaOrigemId { get; set; }
}
