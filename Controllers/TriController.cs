using EcoKids.Helpers;
using EcoKids.Models;
using EcoKids.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoKids.Controllers;

public class TriController : Controller
{
    private const string CleResultat = "tri_resultat";
    private const string CleMissions = "tri_missions";

    private readonly ITriService _triService;
    private readonly IJoueurService _joueurService;
    private readonly IMissionService _missionService;
    private readonly IActiviteService _activiteService;

    public TriController(ITriService triService, IJoueurService joueurService,
                         IMissionService missionService, IActiviteService activiteService)
    {
        _triService = triService;
        _joueurService = joueurService;
        _missionService = missionService;
        _activiteService = activiteService;
    }

    public IActionResult Index() => View(_triService.ProchainDechet());

    [HttpPost]
    public IActionResult Trier(int dechetId, CategorieDechet choix)
    {
        var resultat = _triService.Trier(dechetId, choix);

        // Journal d'activité (consulté par le parent)
        _activiteService.Enregistrer(
            "Tri",
            resultat.EstCorrect,
            $"{resultat.Dechet.Nom} → {resultat.ChoixJoueur.Libelle()}");

        _joueurService.AjouterPoints(resultat.PointsGagnes);

        var missions = new List<Mission>();
        if (resultat.EstCorrect)
            missions = _missionService.EnregistrerEvenement(TypeEvenement.TriReussi);

        HttpContext.Session.SetJson(CleResultat, resultat);
        HttpContext.Session.SetJson(CleMissions, missions);

        return RedirectToAction(nameof(Resultat));   // le "Redirect" du PRG
    }

    [HttpGet]
    public IActionResult Resultat()
    {
        var resultat = HttpContext.Session.GetJson<ResultatTri>(CleResultat);
        if (resultat is null)
            return RedirectToAction(nameof(Index));   // accès direct sans avoir joué

        // Les missions accomplies ne sont annoncées qu'une fois : on les retire après lecture
        ViewBag.MissionsAccomplies = HttpContext.Session.GetJson<List<Mission>>(CleMissions) ?? new List<Mission>();
        HttpContext.Session.Remove(CleMissions);

        return View(resultat);
    }
}