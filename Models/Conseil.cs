namespace EcoKids.Models;

public class Conseil
{
    public int Id { get; init; }
    public string Texte { get; init; } = "";
    public string Emoji { get; init; } = "💡";
    public string Theme { get; init; } = ""; // Ex: Eau, Énergie, Déchets
}