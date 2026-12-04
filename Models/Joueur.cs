namespace EcoKids.Models;

public class Joueur
{
    public int Id { get; set; }
    public string Nom { get; set; } = "Petit écologiste";
    public int Age { get; set; } = 8;              // <- nouveau
    public string Avatar { get; set; } = "🐢";      // <- nouveau
    public bool ProfilCree { get; set; }
    public int Points { get; set; }
    public string? CodeParent { get; set; }

    // Propriétés calculées : sans `set`, EF Core ne les enregistre pas
    public int Niveau => Points / 100 + 1;
    public int PointsDansNiveau => Points % 100;
}