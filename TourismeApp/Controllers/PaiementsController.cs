using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourismeApp.Models;

namespace TourismeApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PaiementsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaiementsController(ApplicationDbContext context)
        {
            _context = context;
        }


        // Helpers (ViewBag)
        private void LoadReservations()
        {
            ViewBag.Reservations = _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.OffreTouristique)
                .Where(r => r.Statut == "Confirmée") 
                .ToList();
        }

        private void LoadMethodes()
        {
            ViewBag.Methodes = new List<string>
            {
                "Carte",
                "PayPal",
                "Virement",
                "Espèces"
            };
        }

        private void LoadStatuts()
        {
            ViewBag.Statuts = new List<string>
            {
                "Payé",
                "Refusé"
            };
        }


        // INDEX
        public async Task<IActionResult> Index()
        {
            var paiements = await _context.Paiements
                .Include(p => p.Reservation)
                    .ThenInclude(r => r.Client)
                .Include(p => p.Reservation)
                    .ThenInclude(r => r.OffreTouristique)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();

            return View("~/Views/Admin/Paiements/Index.cshtml", paiements);
        }


        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var paiement = await _context.Paiements
                .Include(p => p.Reservation)
                    .ThenInclude(r => r.Client)
                .Include(p => p.Reservation)
                    .ThenInclude(r => r.OffreTouristique)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (paiement == null)
                return NotFound();

            return View("~/Views/Admin/Paiements/Details.cshtml", paiement);
        }


        // GERER FACTURE
        public async Task<IActionResult> GererFacture(int id)
        {
            var paiement = await _context.Paiements
                .Include(p => p.Reservation)
                    .ThenInclude(r => r.Client)
                .Include(p => p.Reservation)
                    .ThenInclude(r => r.OffreTouristique)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (paiement == null)
            {
                TempData["Erreur"] = "Paiement non trouvé.";
                return RedirectToAction(nameof(Index));
            }

            // Vérifier si une facture existe déjà pour cette réservation
            var factureExistante = await _context.Factures
                .FirstOrDefaultAsync(f => f.ReservationId == paiement.ReservationId);

            if (factureExistante != null)
            {
                // Rediriger vers la facture existante
                return RedirectToAction("Details", "Factures", new { id = factureExistante.Id });
            }

            // Créer une nouvelle facture
            var facture = new Facture
            {
                ReservationId = paiement.ReservationId,
                DateFacture = DateTime.UtcNow,
                Total = paiement.Montant,
                NumeroFacture = $"FAC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}"
            };

            _context.Factures.Add(facture);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Facture générée avec succès !";
            return RedirectToAction("Details", "Factures", new { id = facture.Id });
        }

    }
}
