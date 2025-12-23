using System.ComponentModel.DataAnnotations;
using TourismeApp.Models;

public class Commentaire
{
    public int Id { get; set; }

    public string Auteur { get; set; }
    public string Texte { get; set; }

    [Range(1, 5)]
    public int Note { get; set; }

    public DateTime DateCommentaire { get; set; } = DateTime.UtcNow;

    public int OffreTouristiqueId { get; set; }
    public OffreTouristique OffreTouristique { get; set; }
}
