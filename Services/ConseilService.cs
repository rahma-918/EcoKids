using EcoKids.Models;

namespace EcoKids.Services;

public interface IConseilService
{
    Conseil ObtenirConseilAleatoire();
}

public class ConseilService : IConseilService
{
    private readonly List<Conseil> _conseils = new()
    {
        new() { Id = 1, Texte = "Ferme le robinet quand tu te brosses les dents.", Emoji = "🚰", Theme = "Eau" },
        new() { Id = 2, Texte = "Éteins la lumière quand tu quittes une pièce.", Emoji = "💡", Theme = "Énergie" },
        new() { Id = 3, Texte = "Utilise les deux faces d'une feuille pour dessiner.", Emoji = "📄", Theme = "Papier" },
        new() { Id = 4, Texte = "Prends une douche courte plutôt qu'un bain.", Emoji = "🚿", Theme = "Eau" },
        new() { Id = 5, Texte = "Mets tes déchets dans la bonne poubelle de tri.", Emoji = "♻️", Theme = "Déchets" },
        new() { Id = 6, Texte = "Éteins la télévision quand tu ne la regardes plus.", Emoji = "📺", Theme = "Énergie" },
        new() { Id = 7, Texte = "Utilise un sac en tissu pour faire les courses.", Emoji = "🛍️", Theme = "Déchets" }
    };

    public Conseil ObtenirConseilAleatoire() =>
        _conseils[Random.Shared.Next(_conseils.Count)];
}