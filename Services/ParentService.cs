using System.Security.Cryptography;
using EcoKids.Data;

namespace EcoKids.Services;

public interface IParentService
{
    bool CodeDefini();
    void DefinirCode(string code);
    bool Verifier(string code);
    bool EstBloque();
    bool EstConnecte();
    void Connecter();
    void Deconnecter();
}

public class ParentService : IParentService
{
    private const string CleConnecte = "parent_ok";
    private const string CleEchecs = "parent_echecs";
    private const string CleBlocage = "parent_blocage";
    private const int Iterations = 100_000;
    private const int EssaisMax = 5;

    private readonly EcoKidsContext _db;
    private readonly IJoueurService _joueurService;
    private readonly IHttpContextAccessor _http;

    public ParentService(EcoKidsContext db, IJoueurService joueurService, IHttpContextAccessor http)
    {
        _db = db;
        _joueurService = joueurService;
        _http = http;
    }

    private ISession Session => _http.HttpContext!.Session;

    public bool CodeDefini() => !string.IsNullOrEmpty(_joueurService.Obtenir().CodeParent);

    public void DefinirCode(string code)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(code, salt, Iterations, HashAlgorithmName.SHA256, 32);

        var joueur = _joueurService.Obtenir();
        joueur.CodeParent = $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        _db.SaveChanges();
        Connecter();
    }

    public bool Verifier(string code)
    {
        var stocke = _joueurService.Obtenir().CodeParent;
        if (string.IsNullOrEmpty(stocke)) return false;

        var parties = stocke.Split(':');
        var salt = Convert.FromBase64String(parties[0]);
        var attendu = Convert.FromBase64String(parties[1]);
        var hash = Rfc2898DeriveBytes.Pbkdf2(code, salt, Iterations, HashAlgorithmName.SHA256, 32);

        bool ok = CryptographicOperations.FixedTimeEquals(hash, attendu);

        if (ok)
        {
            Session.Remove(CleEchecs);
            return true;
        }

        // Protection contre les essais répétés : 5 erreurs = 1 minute de blocage
        int echecs = (Session.GetInt32(CleEchecs) ?? 0) + 1;
        if (echecs >= EssaisMax)
        {
            Session.SetString(CleBlocage, DateTime.UtcNow.AddMinutes(1).Ticks.ToString());
            echecs = 0;
        }
        Session.SetInt32(CleEchecs, echecs);
        return false;
    }

    public bool EstBloque() =>
        long.TryParse(Session.GetString(CleBlocage), out var ticks) && ticks > DateTime.UtcNow.Ticks;

    public bool EstConnecte() => Session.GetString(CleConnecte) == "1";
    public void Connecter() => Session.SetString(CleConnecte, "1");
    public void Deconnecter() => Session.Remove(CleConnecte);
}