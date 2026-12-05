namespace EcoKids.Models;

public class Activite
{
    public int Id { get; set; }
    public int JoueurId { get; set; } // Lie l'activité au joueur
    public DateTime Date { get; set; } = DateTime.Now;
    public string Type { get; set; } = ""; // Ex: "Tri", "Quiz"
    public bool Reussie { get; set; } // Vrai si le tri était bon ou si le quiz est réussi
    public string Details { get; set; } = ""; // Ex: "Bouteille en plastique" ou "Score: 4/5"
}