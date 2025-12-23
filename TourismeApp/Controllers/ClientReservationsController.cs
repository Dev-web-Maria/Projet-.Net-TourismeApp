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
    public class ClientReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientReservationsController(ApplicationDbContext context)
        {
            _context = context;


        }


        // CALCUL DES PLACES RESTANTES
        private async Task<int> GetPlacesRestantes(int offreId)
        {
            var offre = await _context.Offres.FindAsync(offreId);
            if (offre == null) return 0;

            var placesReservees = await _context.Reservations
                .Where(r => r.OffreTouristiqueId == offreId && r.Statut != "Annulée")
                .SumAsync(r => r.NombrePersonnes);

            return offre.NombrePlaces - placesReservees;
        }



        // CREATE (GET)
        public async Task<IActionResult> Create(int offreId)
        {
            var offre = await _context.Offres.FindAsync(offreId);
            if (offre == null) return NotFound();

            ViewBag.PlacesRestantes = await GetPlacesRestantes(offreId);
            ViewBag.PlacesMax = offre.NombrePlaces;

            var reservation = new Reservation
            {
                OffreTouristiqueId = offreId,
                OffreTouristique = offre,
                DateDebutSejour = DateTime.UtcNow.Date,
                DateFinSejour = DateTime.UtcNow.Date.AddDays(1),
                NombrePersonnes = 1
            };

            return View("~/Views/Client/Reservations/Create.cshtml", reservation);
        }



        // CREATE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Reservation reservation)
        {
            var offre = await _context.Offres.FindAsync(reservation.OffreTouristiqueId);
            if (offre == null) return NotFound();

            var placesRestantes = await GetPlacesRestantes(reservation.OffreTouristiqueId);

            // Places insuffisantes
            if (reservation.NombrePersonnes > placesRestantes)
            {
                ViewBag.PlacesRestantes = placesRestantes;
                ViewBag.PlacesMax = offre.NombrePlaces;
                ViewBag.Error = $"Il ne reste que {placesRestantes} place(s).";
                reservation.OffreTouristique = offre;
                return View("~/Views/Client/Reservations/Create.cshtml", reservation);
            }

            // Dates invalides
            if (reservation.DateFinSejour <= reservation.DateDebutSejour)
            {
                ViewBag.Error = "La date de fin doit être postérieure à la date de début.";
                reservation.OffreTouristique = offre;
                return View("~/Views/Client/Reservations/Create.cshtml", reservation);
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            reservation.ClientId = userId;
            reservation.DateReservation = DateTime.UtcNow;
            reservation.Statut = "En attente";

            // Sécuriser UTC
            reservation.DateDebutSejour = DateTime.SpecifyKind(reservation.DateDebutSejour, DateTimeKind.Utc);
            reservation.DateFinSejour = DateTime.SpecifyKind(reservation.DateFinSejour, DateTimeKind.Utc);

            // CALCUL DE PRIX FINAL (LOGIQUE CORRIGÉE)
            reservation.PrixTotal = PrixCalculator.CalculerPrixTotal(
                offre.Prix,                   
                reservation.NombrePersonnes,
                reservation.DateDebutSejour,
                reservation.DateFinSejour
            );

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // INDEX — MES RÉSERVATIONS
        public async Task<IActionResult> Index(string? statut)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var query = _context.Reservations
                .Include(r => r.OffreTouristique)
                .Include(r => r.Paiement)
                .Where(r => r.ClientId == userId);

            if (!string.IsNullOrEmpty(statut) && statut != "Tous")
                query = query.Where(r => r.Statut == statut);

            var reservations = await query
                .OrderByDescending(r => r.DateReservation)
                .ToListAsync();

            ViewBag.StatutFilter = statut ?? "Tous";

            ViewBag.UserComments = await _context.Commentaires
                .Where(c => c.Auteur == User.Identity!.Name)
                .Select(c => c.OffreTouristiqueId)
                .ToListAsync();

            return View("~/Views/Client/Reservations/Index.cshtml", reservations);
        }


        // ANNULER RÉSERVATION
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return NotFound();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (reservation.ClientId != userId) return Unauthorized();

            reservation.Statut = "Annulée";
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



        // COMMENTAIRE APRÈS SÉJOUR
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int reservationId, string texte, int note)
        {
            var reservation = await _context.Reservations
                .Include(r => r.OffreTouristique)
                .FirstOrDefaultAsync(r => r.Id == reservationId);

            if (reservation == null || reservation.Statut != "Payée")
            {
                TempData["CommentError"] = "Action non autorisée.";
                return RedirectToAction(nameof(Index));
            }

            if (reservation.DateFinSejour > DateTime.UtcNow)
            {
                TempData["CommentError"] = "Le séjour n'est pas encore terminé.";
                return RedirectToAction(nameof(Index));
            }

            if (note < 1 || note > 5 || string.IsNullOrWhiteSpace(texte))
            {
                TempData["CommentError"] = "Commentaire invalide.";
                return RedirectToAction(nameof(Index));
            }

            var auteur = User.Identity!.Name!;

            var existe = await _context.Commentaires.AnyAsync(c =>
                c.OffreTouristiqueId == reservation.OffreTouristiqueId &&
                c.Auteur == auteur);

            if (existe)
            {
                TempData["CommentError"] = "Vous avez déjà commenté cette offre.";
                return RedirectToAction(nameof(Index));
            }

            _context.Commentaires.Add(new Commentaire
            {
                Auteur = auteur,
                Texte = texte.Trim(),
                Note = note,
                OffreTouristiqueId = reservation.OffreTouristiqueId,
                DateCommentaire = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            TempData["CommentSuccess"] = $"Merci pour votre retour ! Votre commentaire a été enregistré : \"{texte.Trim()}\" avec une note de {note}/5";
            return RedirectToAction(nameof(Index));
        }
    }
}
