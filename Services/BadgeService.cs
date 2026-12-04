using EcoKids.Models;

namespace EcoKids.Services;

public interface IBadgeService
{
    List<BadgeAvecEtat> ObtenirBadges();
}

public class BadgeService : IBadgeService
{
    private readonly IJoueurService _joueurService;
    private readonly IMissionService _missionService;

    private static readonly List<Badge> Catalogue = new()
    {
        new() { Id = 1, Emoji = "🌱", Nom = "Petite graine",
                Description = "Gagne tes premiers points.",
                Condition = e => e.Points >= 10 },

        new() { Id = 2, Emoji = "♻️", Nom = "Maître du tri",
                Description = "Trie correctement 10 déchets.",
                Condition = e => e.Total(TypeEvenement.TriReussi) >= 10 },

        new() { Id = 3, Emoji = "🧠", Nom = "Savant vert",
                Description = "Termine 3 quiz.",
                Condition = e => e.Total(TypeEvenement.QuizTermine) >= 3 },

        new() { Id = 4, Emoji = "🎯", Nom = "Chasseur de missions",
                Description = "Accomplis 3 missions.",
                Condition = e => e.MissionsAccomplies >= 3 },

        new() { Id = 5, Emoji = "🚀", Nom = "Niveau 3",
                Description = "Atteins le niveau 3.",
                Condition = e => e.Niveau >= 3 },

        new() { Id = 6, Emoji = "👑", Nom = "Champion de la planète",
                Description = "Accomplis toutes les missions.",
                Condition = e => e.MissionsTotal > 0 && e.MissionsAccomplies == e.MissionsTotal },
    };

    public BadgeService(IJoueurService joueurService, IMissionService missionService)
    {
        _joueurService = joueurService;
        _missionService = missionService;
    }

    public List<BadgeAvecEtat> ObtenirBadges()
    {
        var joueur = _joueurService.Obtenir();
        var missions = _missionService.ObtenirMissions();

        var etat = new EtatJoueur
        {
            Points = joueur.Points,
            Niveau = joueur.Niveau,
            MissionsAccomplies = missions.Count(m => m.EstAccomplie),
            MissionsTotal = missions.Count,
            Totaux = _missionService.ObtenirTotaux()
        };

        return Catalogue
            .Select(b => new BadgeAvecEtat { Badge = b, EstDebloque = b.Condition(etat) })
            .ToList();
    }
}