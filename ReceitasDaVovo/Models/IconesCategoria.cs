namespace ReceitasDaVovo.Models;

public static class IconesCategoria
{
    public static string Para(string? nomeCategoria) =>
        nomeCategoria?.Trim().ToLowerInvariant() switch
        {
            "doces" => "🍰",
            "salgados" => "🍲",
            "bebidas" => "🥤",
            _ => "🍽️",
        };
}
