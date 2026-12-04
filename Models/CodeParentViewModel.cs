using System.ComponentModel.DataAnnotations;

namespace EcoKids.Models;

public class CodeParentViewModel
{
    [Required(ErrorMessage = "Saisis le code.")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "Le code doit contenir exactement 4 chiffres.")]
    public string Code { get; set; } = "";

    public string? Confirmation { get; set; }   // utilisée seulement à la création

    public bool EstCreation { get; set; }
}