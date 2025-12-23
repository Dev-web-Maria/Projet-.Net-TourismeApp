namespace TourismeApp.Models
{
    public class Paiement
    {
        public int Id { get; set; }

        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; } = null!;

        public decimal Montant { get; set; }

        public string Methode { get; set; } = string.Empty;

        public DateTime DatePaiement { get; set; }

        public string Statut { get; set; } = "Effectué";
    }
}
