using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourismeApp.Models;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace TourismeApp.Controllers
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Route("admin/dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            // Récupérer les statistiques de base
            var stats = new AdminDashboardViewModel
            {
                TotalReservations = await _context.Reservations.CountAsync(),
                TotalRevenue = await _context.Paiements.SumAsync(p => p.Montant),
                ActiveOffers = await _context.Offres.CountAsync(),
                TotalUsers = await _context.Utilisateurs.CountAsync(),
                
                // Top 5 des offres 
                TopOffres = await _context.Offres
                    .Take(5)
                    .Select(o => new TopOffreViewModel
                    {
                        Id = o.Id,
                        Titre = o.Titre,
                        NombreReservations = 0, 
                        RevenueTotal = 0 
                    })
                    .ToListAsync(),

                // Dernières réservations
                DernieresReservations = await _context.Reservations
                    .Include(r => r.Client)
                    .Include(r => r.OffreTouristique)
                    .OrderByDescending(r => r.DateReservation)
                    .Take(5)
                    .Select(r => new DerniereReservationViewModel
                    {
                        Id = r.Id,
                        Client = r.Client != null ? r.Client.Nom : "Client inconnu",
                        Offre = r.OffreTouristique != null ? r.OffreTouristique.Titre : "Offre inconnue",
                        DateReservation = r.DateReservation,
                        Montant = r.PrixTotal,
                        Statut = r.Statut
                    })
                    .ToListAsync(),

                // Villes les plus réservées avec montants totaux
                VillesPlusReservees = await _context.Reservations
                    .Include(r => r.OffreTouristique)
                    .Include(r => r.Paiement)
                    .Where(r => r.OffreTouristique != null)
                    .GroupBy(r => r.OffreTouristique.Destination)
                    .Select(g => new VilleReservationViewModel
                    {
                        Ville = g.Key,
                        NombreReservations = g.Count(),
                        MontantTotal = g.Sum(r => r.Paiement != null ? r.Paiement.Montant : 0)
                    })
                    .OrderByDescending(v => v.NombreReservations)
                    .Take(5)
                    .ToListAsync()
            };

            return View("~/Views/Admin/Dashboard/Index.cshtml", stats);
        }
    }

    public class AdminDashboardViewModel
    {
        public int TotalReservations { get; set; }
        public decimal TotalRevenue { get; set; }
        public int ActiveOffers { get; set; }
        public int TotalUsers { get; set; }
        public List<TopOffreViewModel> TopOffres { get; set; }
        public List<DerniereReservationViewModel> DernieresReservations { get; set; }
        public List<VilleReservationViewModel> VillesPlusReservees { get; set; }
    }

    public class VilleReservationViewModel
    {
        public string Ville { get; set; }
        public int NombreReservations { get; set; }
        public decimal MontantTotal { get; set; }
    }

    public class TopOffreViewModel
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public int NombreReservations { get; set; }
        public decimal RevenueTotal { get; set; }
    }

    public class DerniereReservationViewModel
    {
        public int Id { get; set; }
        public string Client { get; set; }
        public string Offre { get; set; }
        public DateTime DateReservation { get; set; }
        public decimal Montant { get; set; }
        public string Statut { get; set; }
    }
}
