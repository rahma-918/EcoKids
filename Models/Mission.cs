namespace EcoKids.Models;

public class Mission
{
    public int Id { get; init; }
    public string Emoji { get; init; } = "";
    public string Titre { get; init; } = "";
    public string Description { get; init; } = "";
    public TypeEvenement Type { get; init; }
    public int Objectif { get; init; }
    public int RecompensePoints { get; init; }
}

// Ce qui est sauvegardé en session pour chaque mission
public class ProgressionMission
{
    public int JoueurId { get; set; }
    public int MissionId { get; set; }
    public int Valeur { get; set; }
    public bool EstAccomplie { get; set; }
}

// Ce qui est affiché dans la page "Missions"
public class MissionAvecProgression
{
    public Mission Mission { get; init; } = null!;
    public int Valeur { get; init; }
    public bool EstAccomplie { get; init; }
    public int Pourcentage => Mission.Objectif == 0 ? 0 : Valeur * 100 / Mission.Objectif;
}