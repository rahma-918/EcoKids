using EcoKids.Models;
using EcoKids.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoKids.Controllers;

public class TriController : Controller
{
    private readonly ITriService _triService;
    private readonly IJoueurService _joueurService;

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
        _joueurService.AjouterPoints(resultat.PointsGagnes);
        return View("Resultat", resultat);
    }
}