using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System.Security.Claims;
using TourismeApp.Models;

namespace TourismeApp.Controllers
{
    [Authorize(Roles = "Client")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public class ClientFacturesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientFacturesController(ApplicationDbContext context)
        {
            _context = context;
        }



        // TÉLÉCHARGER FACTURE CLIENT (PDF)
        public IActionResult Download(int reservationId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var facture = _context.Factures
                .Include(f => f.Reservation)
                    .ThenInclude(r => r.Client)
                .Include(f => f.Reservation.OffreTouristique)
                .FirstOrDefault(f =>
                    f.ReservationId == reservationId &&
                    f.Reservation.ClientId == userId &&
                    f.Reservation.Statut == "Payée");

            if (facture == null)
                return Unauthorized();

            var document = FacturePdfBuilder.Build(facture, HttpContext);

            return File(
                document.GeneratePdf(),
                "application/pdf",
                $"Facture_{facture.NumeroFacture}.pdf"
            );
        }
    }
}
