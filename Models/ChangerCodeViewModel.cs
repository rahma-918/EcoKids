using System.ComponentModel.DataAnnotations;

namespace EcoKids.Models;

public class ChangerCodeViewModel
{
    [Required(ErrorMessage = "Saisis l'ancien code.")]
    public string AncienCode { get; set; } = "";

    [Required(ErrorMessage = "Saisis le nouveau code.")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "Le code doit contenir exactement 4 chiffres.")]
    public string NouveauCode { get; set; } = "";

    [Required(ErrorMessage = "Confirme le nouveau code.")]
    public string Confirmation { get; set; } = "";
}