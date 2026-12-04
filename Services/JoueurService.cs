using System.Text.Json;
using EcoKids.Models;

namespace EcoKids.Services;

public interface IJoueurService
{
    Joueur Obtenir();
    void AjouterPoints(int points);
    void Reinitialiser();
}

public class JoueurService : IJoueurService
{
    private const string CleSession = "joueur";
    private readonly IHttpContextAccessor _http;

    public JoueurService(IHttpContextAccessor http) => _http = http;

    private ISession Session => _http.HttpContext!.Session;

    public Joueur Obtenir()
    {
        var json = Session.GetString(CleSession);
        return json is null
            ? new Joueur()
            : JsonSerializer.Deserialize<Joueur>(json) ?? new Joueur();
    }

    public void AjouterPoints(int points)
    {
        if (points <= 0) return;
        var joueur = Obtenir();
        joueur.Points += points;
        Sauvegarder(joueur);
    }

    public void Reinitialiser() => Session.Remove(CleSession);

    private void Sauvegarder(Joueur joueur) =>
        Session.SetString(CleSession, JsonSerializer.Serialize(joueur));
}