using SQLite;

namespace ReceitasDaVovo.Models;

public class Receita
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    // Um ingrediente por linha
    public string Ingredientes { get; set; } = string.Empty;

    public string ModoPreparo { get; set; } = string.Empty;

    public int TempoPreparoMinutos { get; set; }

    public int Porcoes { get; set; }

    // "Fácil", "Médio" ou "Difícil"
    public string Dificuldade { get; set; } = "Fácil";

    public int CategoriaId { get; set; }

    public bool Favorita { get; set; }

    public string? FotoCaminho { get; set; }

    // Apenas para a interface (não vão para o banco)
    [Ignore]
    public string Icone { get; set; } = "🍽️";

    [Ignore]
    public string Resumo => $"{TempoPreparoMinutos} min · {Dificuldade.ToLowerInvariant()}";

    [Ignore]
    public bool TemFoto => !string.IsNullOrEmpty(FotoCaminho) && File.Exists(FotoCaminho);

    [Ignore]
    public bool SemFoto => !TemFoto;
}
