namespace EcoKids.Models;

public class Joueur
{
    public string Nom { get; set; } = "Petit écologiste";
    public int Points { get; set; }

    public int Niveau => Points / 100 + 1;
    public int PointsDansNiveau => Points % 100;
}