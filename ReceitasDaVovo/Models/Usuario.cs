using SQLite;

namespace ReceitasDaVovo.Models;

public class Usuario
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    // Sempre salvo em minúsculas
    [Unique]
    public string Email { get; set; } = string.Empty;

    // A senha nunca é guardada: só o hash (PBKDF2) e o salt, em Base64
    public string SenhaHash { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;

    // Apenas a conta de administrador tem acesso ao painel das tabelas
    public bool EhAdmin { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.Now;
}
