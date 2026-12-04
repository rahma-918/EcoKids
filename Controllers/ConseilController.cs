using EcoKids.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoKids.Controllers;

public class ConseilController : Controller
{
    private readonly IConseilService _conseilService;

    public ConseilController(IConseilService conseilService) => _conseilService = conseilService;

    public IActionResult Index() => View(_conseilService.ObtenirConseilAleatoire());
}