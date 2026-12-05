using EcoKids.Helpers;
using EcoKids.Models;
using EcoKids.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoKids.Controllers;

public class ParentController : Controller
{
    private readonly IParentService _parent;
    private readonly IJoueurService _joueurService;
    private readonly IMissionService _missionService;
    private readonly IBadgeService _badgeService;

    public ParentController(IParentService parent, IJoueurService joueurService,
                            IMissionService missionService, IBadgeService badgeService)
    {
        _parent = parent;
        _joueurService = joueurService;
        _missionService = missionService;
        _badgeService = badgeService;
    }

    [HttpGet]
    public IActionResult Acces()
    {
        if (_parent.EstConnecte()) return RedirectToAction(nameof(Index));
        return View(new CodeParentViewModel { EstCreation = !_parent.CodeDefini() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Acces(CodeParentViewModel vm)
    {
        vm.EstCreation = !_parent.CodeDefini();

        if (vm.EstCreation)
        {
            if (vm.Code != vm.Confirmation)
                ModelState.AddModelError(nameof(vm.Confirmation), "Les deux codes sont différents.");
            if (!ModelState.IsValid) return View(vm);

            _parent.DefinirCode(vm.Code);
            return RedirectToAction(nameof(Index));
        }

        if (_parent.EstBloque())
        {
            ModelState.AddModelError("", "Trop d'essais. Réessaie dans une minute.");
            return View(vm);
        }

        if (!ModelState.IsValid) return View(vm);

        if (!_parent.Verifier(vm.Code))
        {
            ModelState.AddModelError(nameof(vm.Code), "Code incorrect.");
            return View(vm);
        }

        _parent.Connecter();
        return RedirectToAction(nameof(Index));
    }

    [ParentAuth]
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Quitter()
    {
        _parent.Deconnecter();
        return RedirectToAction("Index", "Home");
    }
    [ParentAuth]
    [HttpGet]
    public IActionResult Parametres() => View(new ChangerCodeViewModel());

    [ParentAuth]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ChangerCode(ChangerCodeViewModel vm)
    {
        if (_parent.EstBloque())
            ModelState.AddModelError("", "Trop d'essais. Réessaie dans une minute.");

        if (vm.NouveauCode != vm.Confirmation)
            ModelState.AddModelError(nameof(vm.Confirmation), "Les deux codes sont différents.");

        if (ModelState.IsValid && !_parent.Verifier(vm.AncienCode))
            ModelState.AddModelError(nameof(vm.AncienCode), "Ancien code incorrect.");

        if (!ModelState.IsValid)
            return View("Parametres", vm);

        _parent.DefinirCode(vm.NouveauCode);
        TempData["Succes"] = "Ton code a été changé ✅";
        return RedirectToAction(nameof(Parametres));
    }

    [ParentAuth]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemettreAZero(string code)
    {
        if (_parent.EstBloque())
        {
            TempData["Erreur"] = "Trop d'essais. Réessaie dans une minute.";
            return RedirectToAction(nameof(Parametres));
        }

        if (string.IsNullOrWhiteSpace(code) || !_parent.Verifier(code))
        {
            TempData["Erreur"] = "Code incorrect : la progression n'a pas été effacée.";
            return RedirectToAction(nameof(Parametres));
        }

        _joueurService.Reinitialiser();   // supprime le joueur et, en cascade, sa progression
        _parent.Deconnecter();
        return RedirectToAction("Index", "Profil");
    }
}