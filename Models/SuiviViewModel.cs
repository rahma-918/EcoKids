namespace EcoKids.Models;

public class SuiviViewModel
{
    public Joueur Joueur { get; init; } = null!;
    public List<MissionAvecProgression> Missions { get; init; } = new();
    public List<BadgeAvecEtat> Badges { get; init; } = new();
    public Dictionary<TypeEvenement, int> Totaux { get; init; } = new();

    public int Total(TypeEvenement type) => Totaux.TryGetValue(type, out var v) ? v : 0;
}