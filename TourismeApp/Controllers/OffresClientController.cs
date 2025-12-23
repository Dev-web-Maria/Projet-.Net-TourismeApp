using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourismeApp.Models;

namespace TourismeApp.Controllers
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public class OffresClientController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OffresClientController(ApplicationDbContext context)
        {
            _context = context;
        }


        // LISTE DES OFFRES POUR LE CLIENT + FILTRES
        public async Task<IActionResult> Index(decimal? minPrix, decimal? maxPrix, string? destination, int? minNote)
        {
            var query = _context.Offres.AsQueryable();

            if (minPrix.HasValue)
            {
                query = query.Where(o => o.Prix >= minPrix.Value);
            }

            if (maxPrix.HasValue)
            {
                query = query.Where(o => o.Prix <= maxPrix.Value);
            }

            if (!string.IsNullOrWhiteSpace(destination))
            {
                query = query.Where(o => o.Destination.Contains(destination));
            }

            var offres = await query.ToListAsync();

            // Notes moyennes par offre
            var notesQuery = await _context.Commentaires
                .Where(c => c.Note > 0)
                .GroupBy(c => c.OffreTouristiqueId)
                .Select(g => new
                {
                    OffreId = g.Key,
                    Moyenne = g.Average(c => c.Note),
                    Count = g.Count()
                })
                .ToListAsync();

            var notesDict = notesQuery.ToDictionary(x => x.OffreId, x => x.Moyenne);
            var notesCountDict = notesQuery.ToDictionary(x => x.OffreId, x => x.Count);

            if (minNote.HasValue)
            {
                offres = offres
                    .Where(o => notesDict.ContainsKey(o.Id) && notesDict[o.Id] >= minNote.Value)
                    .ToList();
            }

            // Pour alimenter la liste déroulante des destinations distinctes
            var destinations = await _context.Offres
                .Select(o => o.Destination)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();

            ViewBag.MinPrix = minPrix;
            ViewBag.MaxPrix = maxPrix;
            ViewBag.DestinationFilter = destination;
            ViewBag.Destinations = destinations;
            ViewBag.MinNote = minNote;
            ViewBag.NotesMoyennes = notesDict;
            ViewBag.NotesCount = notesCountDict;

            return View("~/Views/Client/Offres/Index.cshtml", offres);
        }


        // DETAILS OFFRE POUR CLIENT
        public async Task<IActionResult> Details(int id)
        {
            var offre = await _context.Offres
                .Include(o => o.Commentaires)   
                .FirstOrDefaultAsync(o => o.Id == id);

            if (offre == null)
                return NotFound();

            // Calcul des places restantes
            var placesReservees = await _context.Reservations
                .Where(r => r.OffreTouristiqueId == id && r.Statut != "Annulée")
                .SumAsync(r => r.NombrePersonnes);
            
            ViewBag.PlacesRestantes = offre.NombrePlaces - placesReservees;
            ViewBag.PlacesMax = offre.NombrePlaces;

            // Note moyenne de l'offre
            var notes = offre.Commentaires?.Where(c => c.Note > 0).ToList() ?? new List<Commentaire>();
            ViewBag.NoteMoyenne = notes.Any() ? notes.Average(c => c.Note) : 0;
            ViewBag.NoteCount = notes.Count;

            return View("~/Views/Client/Offres/Details.cshtml", offre);
        }
    }
}
