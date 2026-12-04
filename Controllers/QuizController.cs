using EcoKids.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoKids.Controllers;

public class QuizController : Controller
{
    private const int NombreQuestions = 5;
    private readonly IQuizService _quizService;
    private readonly IJoueurService _joueurService; // On ajoute le service de Rahma

    // On injecte les deux services
    public QuizController(IQuizService quizService, IJoueurService joueurService)
    {
        _quizService = quizService;
        _joueurService = joueurService;
    }

    public IActionResult Index() => View(_quizService.TirerQuestions(NombreQuestions));

    [HttpPost]
    public IActionResult Corriger(int[] questionIds, Dictionary<int, int> reponses)
    {
        var resultat = _quizService.Corriger(questionIds, reponses ?? new());

        // On envoie les points au service de Rahma
        if (resultat.PointsGagnes > 0)
        {
            _joueurService.AjouterPoints(resultat.PointsGagnes);
        }

        return View("Resultat", resultat);
    }
}