using EcoKids.Helpers;
using EcoKids.Models;
using EcoKids.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoKids.Controllers;

public class QuizController : Controller
{
    private const int NombreQuestions = 5;
    private const string CleResultat = "quiz_resultat";
    private const string CleMissions = "quiz_missions";

    private readonly IQuizService _quizService;
    private readonly IJoueurService _joueurService;
    private readonly IMissionService _missionService;
    private readonly IActiviteService _activiteService; // TON AJOUT

    public QuizController(IQuizService quizService, IJoueurService joueurService, IMissionService missionService, IActiviteService activiteService)
    {
        _quizService = quizService;
        _joueurService = joueurService;
        _missionService = missionService;
        _activiteService = activiteService; // TON AJOUT
    }

    public IActionResult Index() => View(_quizService.TirerQuestions(NombreQuestions));

    [HttpPost]
    public IActionResult Corriger(int[] questionIds, Dictionary<int, int> reponses)
    {
        var resultat = _quizService.Corriger(questionIds, reponses ?? new());
        _joueurService.AjouterPoints(resultat.PointsGagnes);

        var accomplies = new List<Mission>();
        accomplies.AddRange(_missionService.EnregistrerEvenement(TypeEvenement.QuizTermine));
        accomplies.AddRange(_missionService.EnregistrerEvenement(TypeEvenement.BonneReponseQuiz, resultat.Score));
        if (resultat.Score == resultat.Total)
            accomplies.AddRange(_missionService.EnregistrerEvenement(TypeEvenement.QuizParfait));

        // --- TON AJOUT ICI : Enregistrer l'activité ---
        bool estReussi = resultat.Score >= (resultat.Total / 2.0);
        _activiteService.Enregistrer("Quiz", estReussi, $"Score : {resultat.Score}/{resultat.Total}");

        HttpContext.Session.SetJson(CleResultat, resultat);
        HttpContext.Session.SetJson(CleMissions, accomplies);

        return RedirectToAction(nameof(Resultat));
    }

    [HttpGet]
    public IActionResult Resultat()
    {
        var resultat = HttpContext.Session.GetJson<ResultatQuiz>(CleResultat);
        if (resultat is null)
            return RedirectToAction(nameof(Index));

        ViewBag.MissionsAccomplies = HttpContext.Session.GetJson<List<Mission>>(CleMissions) ?? new List<Mission>();
        HttpContext.Session.Remove(CleMissions);

        return View(resultat);
    }
}