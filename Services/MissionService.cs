using System.Text.Json;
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
    private const string CleSession = "missions";
    private const string CleTotaux = "totaux";
    private readonly IHttpContextAccessor _http;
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

    public MissionService(IHttpContextAccessor http, IJoueurService joueurService)
    {
        _http = http;
        _joueurService = joueurService;
    }

    private ISession Session => _http.HttpContext!.Session;

    public List<MissionAvecProgression> ObtenirMissions()
    {
        var progressions = Charger();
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
        var totaux = ObtenirTotaux();
        totaux[type] = totaux.GetValueOrDefault(type) + quantite;
        Session.SetString(CleTotaux, JsonSerializer.Serialize(totaux));

        var progressions = Charger();

        foreach (var mission in Catalogue.Where(m => m.Type == type))
        {
            if (!progressions.TryGetValue(mission.Id, out var p))
            {
                p = new ProgressionMission { MissionId = mission.Id };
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

        Sauvegarder(progressions);
        return accomplies;
    }

    private Dictionary<int, ProgressionMission> Charger()
    {
        var json = Session.GetString(CleSession);
        return json is null
            ? new Dictionary<int, ProgressionMission>()
            : JsonSerializer.Deserialize<Dictionary<int, ProgressionMission>>(json) ?? new();
    }
    public Dictionary<TypeEvenement, int> ObtenirTotaux()
    {
        var json = Session.GetString(CleTotaux);
        return json is null
            ? new Dictionary<TypeEvenement, int>()
            : JsonSerializer.Deserialize<Dictionary<TypeEvenement, int>>(json) ?? new();
    }

    private void Sauvegarder(Dictionary<int, ProgressionMission> progressions) =>
        Session.SetString(CleSession, JsonSerializer.Serialize(progressions));
}