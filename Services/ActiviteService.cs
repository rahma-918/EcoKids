using EcoKids.Data;
using EcoKids.Models;

namespace EcoKids.Services;

public interface IActiviteService
{
    void Enregistrer(string type, bool reussie, string details);
    List<Activite> ObtenirJournal(int joueurId, int limite = 20);
    double ObtenirTauxReussite(int joueurId, string type);
}

public class ActiviteService : IActiviteService
{
    private readonly EcoKidsContext _db;
    private readonly IJoueurService _joueurService;

    public ActiviteService(EcoKidsContext db, IJoueurService joueurService)
    {
        _db = db;
        _joueurService = joueurService;
    }

    public void Enregistrer(string type, bool reussie, string details)
    {
        var joueur = _joueurService.Obtenir();
        if (joueur == null || joueur.Id == 0) return; // Sécurité si le joueur n'est pas encore en base

        var activite = new Activite
        {
            JoueurId = joueur.Id,
            Type = type,
            Reussie = reussie,
            Details = details,
            Date = DateTime.Now
        };

        _db.Activites.Add(activite);
        _db.SaveChanges();
    }

    public List<Activite> ObtenirJournal(int joueurId, int limite = 20)
    {
        return _db.Activites
            .Where(a => a.JoueurId == joueurId)
            .OrderByDescending(a => a.Date)
            .Take(limite)
            .ToList();
    }

    public double ObtenirTauxReussite(int joueurId, string type)
    {
        var activites = _db.Activites.Where(a => a.JoueurId == joueurId && a.Type == type).ToList();
        if (!activites.Any()) return 0;

        int reussies = activites.Count(a => a.Reussie);
        return Math.Round((double)reussies / activites.Count * 100, 1);
    }
}