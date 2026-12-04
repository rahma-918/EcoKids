using EcoKids.Models;
using EcoKids.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoKids.Controllers;

public class SuiviController : Controller
{
    private readonly IJoueurService _joueurService;
    private readonly IMissionService _missionService;
    private readonly IBadgeService _badgeService;

    public SuiviController(IJoueurService joueurService, IMissionService missionService, IBadgeService badgeService)
    {
        _joueurService = joueurService;
        _missionService = missionService;
        _badgeService = badgeService;
    }

    public IActionResult Index()
    {
        var vm = new SuiviViewModel
        {
            Joueur = _joueurService.Obtenir(),
            Missions = _missionService.ObtenirMissions(),
            Badges = _badgeService.ObtenirBadges(),
            Totaux = _missionService.ObtenirTotaux()
        };
        return View(vm);
    }
}