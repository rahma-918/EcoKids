using EcoKids.Models;
using EcoKids.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoKids.Controllers;

public class ProfilController : Controller
{
    private readonly IJoueurService _joueurService;

    public ProfilController(IJoueurService joueurService) => _joueurService = joueurService;

    [HttpGet]
    public IActionResult Index()
    {
        var j = _joueurService.Obtenir();
        return View(new ProfilViewModel
        {
            Nom = j.ProfilCree ? j.Nom : "",
            Age = j.Age,
            Avatar = j.Avatar,
            EstCreation = !j.ProfilCree
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(ProfilViewModel vm)
    {
        vm.EstCreation = !_joueurService.Obtenir().ProfilCree;

        if (!ProfilViewModel.Avatars.Contains(vm.Avatar))
            ModelState.AddModelError(nameof(vm.Avatar), "Choisis un avatar !");

        if (!ModelState.IsValid)
            return View(vm);

        _joueurService.MettreAJourProfil(vm.Nom.Trim(), vm.Age, vm.Avatar);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Recommencer()
    {
        _joueurService.Reinitialiser();
        return RedirectToAction("Index", "Home");
    }
}