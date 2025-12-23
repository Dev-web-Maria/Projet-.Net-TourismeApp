using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TourismeApp.Models;

namespace TourismeApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FacturesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FacturesController(ApplicationDbContext context)
        {
            _context = context;
        }


        // LISTE DES FACTURES
        public async Task<IActionResult> Index()
        {
            var factures = await _context.Factures
                .Include(f => f.Reservation)
                    .ThenInclude(r => r.Client)
                .Include(f => f.Reservation.OffreTouristique)
                .ToListAsync();

            return View("~/Views/Admin/Factures/Index.cshtml", factures);
        }


        // CREATE GET
        public IActionResult Create()
        {
            ViewBag.Reservations = _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.OffreTouristique)
                .ToList();

            return View("~/Views/Admin/Factures/Create.cshtml");
        }


        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Facture facture)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.OffreTouristique)
                .FirstOrDefaultAsync(r => r.Id == facture.ReservationId);

            if (reservation == null)
            {
                TempData["ErreurFacture"] = "Réservation introuvable.";
                return RedirectToAction(nameof(Create));
            }

            if (await _context.Factures.AnyAsync(f => f.ReservationId == facture.ReservationId))
            {
                TempData["ErreurFacture"] = "Cette réservation possède déjà une facture.";
                return RedirectToAction(nameof(Create));
            }

            facture.DateFacture = DateTime.UtcNow;
            facture.Total = reservation.PrixTotal;
            facture.NumeroFacture = $"FAC-{Guid.NewGuid().ToString()[..8].ToUpper()}";

            _context.Factures.Add(facture);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Facture créée avec succès !";
            return RedirectToAction(nameof(Index));
        }


        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var facture = await _context.Factures
                .Include(f => f.Reservation)
                    .ThenInclude(r => r.Client)
                .Include(f => f.Reservation.OffreTouristique)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (facture == null)
            {
                TempData["ErreurFacture"] = "Facture introuvable.";
                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/Admin/Factures/Details.cshtml", facture);
        }


        // DELETE GET
        public async Task<IActionResult> Delete(int id)
        {
            var facture = await _context.Factures
                .Include(f => f.Reservation)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (facture == null)
            {
                TempData["ErreurFacture"] = "Facture introuvable.";
                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/Admin/Factures/Delete.cshtml", facture);
        }



        // DELETE POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var facture = await _context.Factures.FindAsync(id);

            if (facture == null)
            {
                TempData["ErreurFacture"] = "Facture introuvable.";
                return RedirectToAction(nameof(Index));
            }

            _context.Factures.Remove(facture);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Facture supprimée.";
            return RedirectToAction(nameof(Index));
        }


        // GENERATION PDF 
        public IActionResult DownloadPdf(int id)
        {
            var facture = _context.Factures
                .Include(f => f.Reservation)
                    .ThenInclude(r => r.Client)
                .Include(f => f.Reservation.OffreTouristique)
                .FirstOrDefault(f => f.Id == id);

            if (facture == null)
                return NotFound();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(13).FontColor("#333"));

                    // ---------------- HEADER ----------------
                    page.Header().Column(col =>
                    {
                        col.Item().Text("AGENCE TOURISTIQUE")
                            .Bold().FontSize(20).FontColor("#C49A3B");

                        col.Item().Text("Facture officielle")
                            .FontSize(12).FontColor("#666");
                    });

                    // ---------------- CONTENT ----------------
                    page.Content().Column(col =>
                    {
                        col.Item().Text($"FACTURE N° {facture.NumeroFacture}")
                            .Bold().FontSize(22).FontColor("#C49A3B")
                            .AlignCenter();

                        col.Item().Text($"Date : {facture.DateFacture:dd/MM/yyyy}")
                            .AlignCenter();

                        col.Item().PaddingVertical(10).LineHorizontal(1).LineColor("#DDD");

                        // Informations client
                        col.Item().Text("Informations du client")
                            .Bold().FontSize(16).FontColor("#C49A3B");

                        col.Item().Text($"Nom : {facture.Reservation.Client.Nom}");
                        col.Item().Text($"Email : {facture.Reservation.Client.Email}");

                        col.Item().PaddingVertical(10);

                        // Informations offre
                        col.Item().Text("Détails de l’offre")
                            .Bold().FontSize(16).FontColor("#C49A3B");

                        col.Item().Text($"Titre : {facture.Reservation.OffreTouristique.Titre}");
                        col.Item().Text($"Destination : {facture.Reservation.OffreTouristique.Destination}");
                        col.Item().Text($"Personnes : {facture.Reservation.NombrePersonnes}");

                        col.Item().PaddingVertical(10);

                        // Tableau
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.ConstantColumn(120);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(TableCellStyle).Text("Description").Bold();
                                header.Cell().Element(TableCellStyle).Text("Montant").Bold();
                            });

                            table.Cell().Element(TableCellStyle)
                                .Text($"Offre : {facture.Reservation.OffreTouristique.Titre}");

                            table.Cell().Element(TableCellStyle)
                                .Text($"{facture.Total} DH");

                            table.Cell().Element(TableCellStyle).Text("Frais de service");
                            table.Cell().Element(TableCellStyle).Text("0 DH");
                        });

                        col.Item().PaddingVertical(10);

                        // TOTAL
                        col.Item().AlignRight().Column(tot =>
                        {
                            tot.Item().Text("TOTAL")
                                .FontSize(18).Bold().FontColor("#C49A3B");

                            tot.Item().Text($"{facture.Total} DH")
                                .FontSize(22).Bold().FontColor("#000");
                        });
                    });

                    // FOOTER
                    page.Footer()
                        .AlignCenter()
                        .Text("Merci pour votre confiance !")
                        .FontSize(12).FontColor("#999");
                });

                // STYLE POUR CELLULES
                IContainer TableCellStyle(IContainer container)
                {
                    return container.Padding(5)
                                   .BorderBottom(1)
                                   .BorderColor("#DDDDDD");
                }
            });

            var pdfBytes = document.GeneratePdf();
            return File(pdfBytes, "application/pdf", $"Facture_{facture.NumeroFacture}.pdf");
        }
    }
}
