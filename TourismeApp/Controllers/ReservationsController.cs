using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourismeApp.Models;
using TourismeApp.Services;

namespace TourismeApp.Controllers
{
    [Authorize(Roles = "Admin")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservationsController(ApplicationDbContext context)
        {
            _context = context;
        }


        // LISTE ADMIN
        public async Task<IActionResult> Index()
        {
            var reservations = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.OffreTouristique)
                .OrderByDescending(r => r.DateReservation)
                .ToListAsync();

            return View("~/Views/Admin/Reservations/Index.cshtml", reservations);
        }


        // CONFIRMER
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmer(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null)
                return NotFound();

            // BLOQUER SI DÉJÀ PAYÉE
            if (reservation.Statut == "Payée")
            {
                TempData["Erreur"] = "❌ Impossible de modifier une réservation déjà payée.";
                return RedirectToAction(nameof(Index));
            }

            reservation.Statut = "Confirmée";
            await _context.SaveChangesAsync();



            TempData["Success"] = "Réservation confirmée.";
            return RedirectToAction(nameof(Index));
        }


        // ANNULER
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null)
                return NotFound();

            // BLOQUER SI DÉJÀ PAYÉE
            if (reservation.Statut == "Payée")
            {
                TempData["Erreur"] = "❌ Impossible d’annuler une réservation déjà payée.";
                return RedirectToAction(nameof(Index));
            }

            reservation.Statut = "Annulée";
            await _context.SaveChangesAsync();

            TempData["Success"] = "Réservation annulée.";
            return RedirectToAction(nameof(Index));
        }


        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.OffreTouristique)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
                return NotFound();

            return View("~/Views/Admin/Reservations/Details.cshtml", reservation);
        }
    }
}