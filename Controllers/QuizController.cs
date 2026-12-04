using EcoKids.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoKids.Controllers;

public class QuizController : Controller
{
    private const int NombreQuestions = 5;
    private readonly IQuizService _quizService;
    private readonly IJoueurService _joueurService;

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
        _joueurService.AjouterPoints(resultat.PointsGagnes);   // nouveau
        return View("Resultat", resultat);
    }
}