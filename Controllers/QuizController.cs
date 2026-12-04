using EcoKids.Models;
using EcoKids.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoKids.Controllers;

public class QuizController : Controller
{
    private const int NombreQuestions = 5;
    private readonly IQuizService _quizService;
    private readonly IJoueurService _joueurService;
    private readonly IMissionService _missionService;

    public QuizController(IQuizService quizService, IJoueurService joueurService, IMissionService missionService)
    {
        _quizService = quizService;
        _joueurService = joueurService;
        _missionService = missionService;
    }

    public IActionResult Index() => View(_quizService.TirerQuestions(NombreQuestions));

    [HttpPost]
    public IActionResult Corriger(int[] questionIds, Dictionary<int, int> reponses)
    {
        var resultat = _quizService.Corriger(questionIds, reponses ?? new());

        // Vos points
        if (resultat.PointsGagnes > 0)
        {
            _joueurService.AjouterPoints(resultat.PointsGagnes);
        }

        // Les missions de Rahma
        var accomplies = new List<Mission>();
        accomplies.AddRange(_missionService.EnregistrerEvenement(TypeEvenement.QuizTermine));
        accomplies.AddRange(_missionService.EnregistrerEvenement(TypeEvenement.BonneReponseQuiz, resultat.Score));
        if (resultat.Score == resultat.Total)
            accomplies.AddRange(_missionService.EnregistrerEvenement(TypeEvenement.QuizParfait));

        ViewBag.MissionsAccomplies = accomplies;

        return View("Resultat", resultat);
    }
}