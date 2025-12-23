using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TourismeApp.Models;
using TourismeApp.Services;

namespace TourismeApp.Controllers
{
    [Authorize(Roles = "Client")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public class PaiementsClientController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaiementsClientController(ApplicationDbContext context)
        {
            _context = context;
        }


        // FORMULAIRE PAIEMENT
        public async Task<IActionResult> Create(int reservationId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var reservation = await _context.Reservations
                .Include(r => r.OffreTouristique)
                .FirstOrDefaultAsync(r =>
                    r.Id == reservationId &&
                    r.ClientId == userId &&
                    r.Statut == "Confirmée");

            if (reservation == null)
                return Unauthorized();

            ViewBag.Reservation = reservation;
            return View("~/Views/Client/Paiements/Create.cshtml");
        }


        // POST PAIEMENT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int reservationId, string methode)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var reservation = await _context.Reservations
                .Include(r => r.Paiement)
                .FirstOrDefaultAsync(r =>
                    r.Id == reservationId &&
                    r.ClientId == userId &&
                    r.Statut == "Confirmée");

            if (reservation == null)
                return Unauthorized();

            // BLOQUER DOUBLE PAIEMENT
            if (reservation.Paiement != null)
            {
                TempData["ErreurPaiement"] = "Cette réservation est déjà payée.";
                return RedirectToAction("Index", "ClientReservations");
            }

            var paiement = new Paiement
            {
                ReservationId = reservation.Id,
                Methode = methode,
                Montant = reservation.PrixTotal,
                DatePaiement = DateTime.UtcNow,
                Statut = "Effectué"
            };

            // MàJ STATUT
            reservation.Statut = "Payée";

            _context.Paiements.Add(paiement);

            // CRÉATION FACTURE AUTOMATIQUE
            var facture = new Facture
            {
                ReservationId = reservation.Id,
                DateFacture = DateTime.UtcNow,
                Total = reservation.PrixTotal,
                NumeroFacture = $"FAC-{Guid.NewGuid().ToString()[..8].ToUpper()}"
            };

            _context.Factures.Add(facture);

            await _context.SaveChangesAsync();



            TempData["SuccessPaiement"] = "Paiement effectué avec succès !";

            return RedirectToAction("Index", "ClientReservations");
        }

    }

}
