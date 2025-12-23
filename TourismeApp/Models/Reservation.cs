using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourismeApp.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        [Required]
        public DateTime DateReservation { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime DateDebutSejour { get; set; }

        [Required]
        public DateTime DateFinSejour { get; set; }

        [Required]
        [Range(1, 100)]
        public int NombrePersonnes { get; set; }


        [Required]
        [Range(0, 100000000)]
        public decimal PrixTotal { get; set; }

        [Required]
        [StringLength(20)]
        public string Statut { get; set; } = "En attente";

        [Required]
        public int ClientId { get; set; }
        public Client? Client { get; set; }

        [Required]
        public int OffreTouristiqueId { get; set; }
        public OffreTouristique? OffreTouristique { get; set; }

        public Paiement? Paiement { get; set; }


        [NotMapped]
        public int DureeSejour
        {
            get
            {
                if (DateFinSejour <= DateDebutSejour)
                    return 1;

                return Math.Max(1, (int)(DateFinSejour - DateDebutSejour).TotalDays);
            }
        }

        [NotMapped]
        public bool SejourTermine => DateFinSejour < DateTime.UtcNow;
    }
}
