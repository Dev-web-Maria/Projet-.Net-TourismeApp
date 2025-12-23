using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourismeApp.Models
{
    public class OffreTouristique
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Titre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Destination { get; set; } = string.Empty;

        public string? Description { get; set; }


        [Required]
        [Range(1, 100000)]
        public decimal Prix { get; set; }

        [Required]
        [Range(1, 10000)]
        public int NombrePlaces { get; set; }


        [Required]
        public DateTime DateDebut { get; set; }

        [Required]
        public DateTime DateFin { get; set; }

        public List<Commentaire> Commentaires { get; set; } = new();

        public string? ImageUrl { get; set; }


        [NotMapped]
        public int Duree
        {
            get
            {
                if (DateDebut == default || DateFin == default)
                    return 0;

                return Math.Max(1, (int)(DateFin - DateDebut).TotalDays);
            }
        }
    }
}
