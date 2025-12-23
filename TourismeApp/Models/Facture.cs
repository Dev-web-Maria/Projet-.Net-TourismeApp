using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourismeApp.Models
{
    public class Facture
    {
        public int Id { get; set; }

        [Required]
        public string NumeroFacture { get; set; } = string.Empty;

        [Required]
        public DateTime DateFacture { get; set; } = DateTime.UtcNow;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        [Required]
        public int ReservationId { get; set; }

        public Reservation? Reservation { get; set; }
    }
}
