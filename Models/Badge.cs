namespace EcoKids.Models;

// Photo de l'état du joueur, sur laquelle les conditions des badges sont évaluées
public class EtatJoueur
{
    public int Points { get; init; }
    public int Niveau { get; init; }
    public int MissionsAccomplies { get; init; }
    public int MissionsTotal { get; init; }
    public Dictionary<TypeEvenement, int> Totaux { get; init; } = new();

    public int Total(TypeEvenement type) => Totaux.TryGetValue(type, out var v) ? v : 0;
}

public class Badge
{
    public int Id { get; init; }
    public string Emoji { get; init; } = "";
    public string Nom { get; init; } = "";
    public string Description { get; init; } = "";
    public Func<EtatJoueur, bool> Condition { get; init; } = _ => false;
}

public class BadgeAvecEtat
{
    public Badge Badge { get; init; } = null!;
    public bool EstDebloque { get; init; }
}