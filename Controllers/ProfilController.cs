using EcoKids.Models;
using Microsoft.AspNetCore.Mvc;

namespace EcoKids.Controllers;

public class ProfilController : Controller
{
    // Page pour afficher le formulaire
    public IActionResult Index()
    {
        // On utilise "NomJoueur" et la propriété "Nom"
        var nom = HttpContext.Session.GetString("NomJoueur");
        var joueur = new Joueur { Nom = nom ?? "Petit écologiste" };
        return View(joueur);
    }

    // Action quand on valide le formulaire
    [HttpPost]
    public IActionResult Enregistrer(Joueur joueur)
    {
        if (!string.IsNullOrWhiteSpace(joueur.Nom))
        {
            // On sauvegarde le nom dans la session
            HttpContext.Session.SetString("NomJoueur", joueur.Nom);

            // On initialise les points à 0 s'ils n'existent pas
            if (HttpContext.Session.GetInt32("PointsJoueur") == null)
            {
                HttpContext.Session.SetInt32("PointsJoueur", 0);
            }
        }
        return RedirectToAction("Index", "Home");
    }
}