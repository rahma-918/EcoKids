using EcoKids.Data;
using EcoKids.Models;

namespace EcoKids.Services;

public interface IMissionService
{
    List<MissionAvecProgression> ObtenirMissions();
    List<Mission> EnregistrerEvenement(TypeEvenement type, int quantite = 1);
    Dictionary<TypeEvenement, int> ObtenirTotaux();
}

public class MissionService : IMissionService
{
    private readonly EcoKidsContext _db;
    private readonly IJoueurService _joueurService;

    private static readonly List<Mission> Catalogue = new()
    {
        new() { Id = 1, Emoji = "♻️", Titre = "Apprenti trieur",
                Description = "Trie correctement 5 déchets.",
                Type = TypeEvenement.TriReussi, Objectif = 5, RecompensePoints = 20 },

        new() { Id = 2, Emoji = "🏅", Titre = "Trieur expert",
                Description = "Trie correctement 15 déchets.",
                Type = TypeEvenement.TriReussi, Objectif = 15, RecompensePoints = 50 },

        new() { Id = 3, Emoji = "🧠", Titre = "Premier quiz",
                Description = "Termine un quiz.",
                Type = TypeEvenement.QuizTermine, Objectif = 1, RecompensePoints = 10 },

        new() { Id = 4, Emoji = "🌟", Titre = "Sans faute !",
                Description = "Réussis un quiz avec toutes les bonnes réponses.",
                Type = TypeEvenement.QuizParfait, Objectif = 1, RecompensePoints = 30 },

        new() { Id = 5, Emoji = "🌿", Titre = "Cerveau vert",
                Description = "Donne 10 bonnes réponses aux quiz.",
                Type = TypeEvenement.BonneReponseQuiz, Objectif = 10, RecompensePoints = 30 },
    };

    public MissionService(EcoKidsContext db, IJoueurService joueurService)
    {
        _db = db;
        _joueurService = joueurService;
    }

    public List<MissionAvecProgression> ObtenirMissions()
    {
        var joueurId = _joueurService.Obtenir().Id;
        var progressions = _db.Progressions
            .Where(p => p.JoueurId == joueurId)
            .ToDictionary(p => p.MissionId);

        return Catalogue.Select(m =>
        {
            progressions.TryGetValue(m.Id, out var p);
            return new MissionAvecProgression
            {
                Mission = m,
                Valeur = p?.Valeur ?? 0,
                EstAccomplie = p?.EstAccomplie ?? false
            };
        }).ToList();
    }

    public List<Mission> EnregistrerEvenement(TypeEvenement type, int quantite = 1)
    {
        var accomplies = new List<Mission>();
        if (quantite <= 0) return accomplies;

        var joueurId = _joueurService.Obtenir().Id;

        // 1) Statistiques
        var total = _db.Totaux.Find(joueurId, type);
        if (total is null)
        {
            total = new TotalEvenement { JoueurId = joueurId, Type = type };
            _db.Totaux.Add(total);
        }
        total.Valeur += quantite;

        // 2) Progression des missions concernées
        var progressions = _db.Progressions
            .Where(p => p.JoueurId == joueurId)
            .ToDictionary(p => p.MissionId);

        foreach (var mission in Catalogue.Where(m => m.Type == type))
        {
            if (!progressions.TryGetValue(mission.Id, out var p))
            {
                p = new ProgressionMission { JoueurId = joueurId, MissionId = mission.Id };
                _db.Progressions.Add(p);
                progressions[mission.Id] = p;
            }

            if (p.EstAccomplie) continue;

            p.Valeur = Math.Min(mission.Objectif, p.Valeur + quantite);

            if (p.Valeur >= mission.Objectif)
            {
                p.EstAccomplie = true;
                _joueurService.AjouterPoints(mission.RecompensePoints);
                accomplies.Add(mission);
            }
        }

        _db.SaveChanges();
        return accomplies;
    }

    public Dictionary<TypeEvenement, int> ObtenirTotaux()
    {
        var joueurId = _joueurService.Obtenir().Id;
        return _db.Totaux
            .Where(t => t.JoueurId == joueurId)
            .ToDictionary(t => t.Type, t => t.Valeur);
    }
}