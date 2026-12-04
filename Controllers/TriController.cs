using EcoKids.Models;
using EcoKids.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoKids.Controllers;

public class TriController : Controller
{
    private readonly ITriService _triService;
    private readonly IJoueurService _joueurService;
    private readonly IMissionService _missionService;

    public TriController(ITriService triService, IJoueurService joueurService, IMissionService missionService)
    {
        _triService = triService;
        _joueurService = joueurService;
        _missionService = missionService;
    }

    public IActionResult Index() => View(_triService.ProchainDechet());

    [HttpPost]
    public IActionResult Trier(int dechetId, CategorieDechet choix)
    {
        var resultat = _triService.Trier(dechetId, choix);

        if (resultat.EstCorrect)
        {
            _joueurService.AjouterPoints(resultat.PointsGagnes);
            ViewBag.MissionsAccomplies = _missionService.EnregistrerEvenement(TypeEvenement.TriReussi);
        }

        return View("Resultat", resultat);
    }
}