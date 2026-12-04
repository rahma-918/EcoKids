using EcoKids.Data;
using EcoKids.Models;

namespace EcoKids.Services;

public interface IJoueurService
{
    Joueur Obtenir();
    void AjouterPoints(int points);
    void MettreAJourProfil(string nom, int age, string avatar);
    void Reinitialiser();
}

public class JoueurService : IJoueurService
{
    private const string CleCookie = "ecokids_joueur";
    private readonly EcoKidsContext _db;
    private readonly IHttpContextAccessor _http;
    private Joueur? _courant;   // évite de relire la base à chaque appel dans la même requête

    public JoueurService(EcoKidsContext db, IHttpContextAccessor http)
    {
        _db = db;
        _http = http;
    }

    public Joueur Obtenir()
    {
        if (_courant is not null) return _courant;

        var ctx = _http.HttpContext!;
        Joueur? joueur = null;

        if (int.TryParse(ctx.Request.Cookies[CleCookie], out var id))
            joueur = _db.Joueurs.Find(id);

        if (joueur is null)
        {
            joueur = new Joueur();
            _db.Joueurs.Add(joueur);
            _db.SaveChanges();

            ctx.Response.Cookies.Append(CleCookie, joueur.Id.ToString(), new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                HttpOnly = true,
                IsEssential = true
            });
        }

        _courant = joueur;
        return joueur;
    }

    public void AjouterPoints(int points)
    {
        if (points <= 0) return;
        var joueur = Obtenir();
        joueur.Points += points;
        _db.SaveChanges();
    }
    public void MettreAJourProfil(string nom, int age, string avatar)
    {
        var joueur = Obtenir();
        joueur.Nom = nom;
        joueur.Age = age;
        joueur.Avatar = avatar;
        joueur.ProfilCree = true;
        _db.SaveChanges();
    }

    public void Reinitialiser()
    {
        var joueur = Obtenir();
        _db.Joueurs.Remove(joueur);   // supprime aussi ses missions et totaux (cascade)
        _db.SaveChanges();
        _courant = null;
        _http.HttpContext!.Response.Cookies.Delete(CleCookie);
    }
}