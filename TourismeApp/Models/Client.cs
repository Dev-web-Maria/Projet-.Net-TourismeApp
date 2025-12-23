using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourismeApp.Models
{
    public class Client : Utilisateur 
    {
        public string? Telephone { get; set; }
        public string? Adresse { get; set; }

        [NotMapped]
        public string? NouveauMotDePasse { get; set; }
    }
}
