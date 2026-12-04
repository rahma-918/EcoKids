using System.ComponentModel.DataAnnotations;

namespace EcoKids.Models;

public class ProfilViewModel
{
    [Required(ErrorMessage = "Écris ton prénom !")]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "Ton prénom doit avoir entre 2 et 20 lettres.")]
    public string Nom { get; set; } = "";

    [Range(4, 14, ErrorMessage = "Ton âge doit être entre 4 et 14 ans.")]
    public int Age { get; set; } = 8;

    public string Avatar { get; set; } = "🐢";

    public bool EstCreation { get; set; }

    public static readonly string[] Avatars =
        { "🐢", "🦊", "🐼", "🐸", "🦉", "🐝", "🐬", "🦋" };
}