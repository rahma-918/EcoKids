using EcoKids.Models;
using EcoKids.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoKids.Controllers;

public class TriController : Controller
{
    private readonly ITriService _triService;
    private readonly IJoueurService _joueurService; // On ajoute le service de Rahma

    // On injecte les deux services
    public TriController(ITriService triService, IJoueurService joueurService)
    {
        _triService = triService;
        _joueurService = joueurService;
    }

    public IActionResult Index() => View(_triService.ProchainDechet());

    [HttpPost]
    public IActionResult Trier(int dechetId, CategorieDechet choix)
    {
        var resultat = _triService.Trier(dechetId, choix);

        // On envoie les points au service de Rahma si c'est correct
        if (resultat.EstCorrect)
        {
            _joueurService.AjouterPoints(resultat.PointsGagnes);
        }

        return View("Resultat", resultat);
    }
}