namespace EcoKids.Models;

// Statistiques : combien de fois un joueur a fait chaque type d'action
public class TotalEvenement
{
    public int JoueurId { get; set; }
    public TypeEvenement Type { get; set; }
    public int Valeur { get; set; }
}