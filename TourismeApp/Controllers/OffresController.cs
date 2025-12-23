using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourismeApp.Models;
using TourismeApp.Services;

namespace TourismeApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OffresController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public OffresController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }


        // LISTE DES OFFRES
        public async Task<IActionResult> Index(string? search)
        {
            var offres = _context.Offres.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                offres = offres.Where(o => o.Titre.ToLower().Contains(search));
            }

            return View("~/Views/Admin/Offres/Index.cshtml", await offres.ToListAsync());
        }

        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var offre = await _context.Offres.FindAsync(id);
            if (offre == null) return NotFound();

            return View("~/Views/Admin/Offres/Details.cshtml", offre);
        }

        // CREATE (GET)
        public IActionResult Create()
        {
            return View("~/Views/Admin/Offres/Create.cshtml");
        }

        // CREATE (POST)
        // Prix = PRIX / PERSONNE / JOUR
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OffreTouristique offre, IFormFile? ImageFile)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Admin/Offres/Create.cshtml", offre);

            // Sécurité métier
            if (offre.Prix <= 0)
            {
                ModelState.AddModelError("Prix", "Le prix par personne et par jour doit être supérieur à 0.");
                return View("~/Views/Admin/Offres/Create.cshtml", offre);
            }

            // Dates par défaut si non fournies
            if (offre.DateDebut == default)
                offre.DateDebut = DateTime.UtcNow;

            if (offre.DateFin == default || offre.DateFin <= offre.DateDebut)
                offre.DateFin = offre.DateDebut.AddMonths(1);

            // UTC
            offre.DateDebut = DateTime.SpecifyKind(offre.DateDebut, DateTimeKind.Utc);
            offre.DateFin = DateTime.SpecifyKind(offre.DateFin, DateTimeKind.Utc);

            // IMAGE 
            if (ImageFile != null && ImageFile.Length > 0)
            {
                string folder = Path.Combine(_env.WebRootPath, "images/offres");
                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await ImageFile.CopyToAsync(stream);

                offre.ImageUrl = "/images/offres/" + fileName;
            }

            _context.Offres.Add(offre);
            await _context.SaveChangesAsync();



            return RedirectToAction(nameof(Index));
        }


        // EDIT (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var offre = await _context.Offres.FindAsync(id);
            if (offre == null) return NotFound();

            return View("~/Views/Admin/Offres/Edit.cshtml", offre);
        }


        // EDIT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(OffreTouristique offre, IFormFile? ImageFile)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Admin/Offres/Edit.cshtml", offre);

            var oldOffre = await _context.Offres.FindAsync(offre.Id);
            if (oldOffre == null) return NotFound();

            if (offre.Prix <= 0)
            {
                ModelState.AddModelError("Prix", "Le prix par personne et par jour doit être supérieur à 0.");
                return View("~/Views/Admin/Offres/Edit.cshtml", offre);
            }

            // Mise à jour champs
            oldOffre.Titre = offre.Titre;
            oldOffre.Destination = offre.Destination;
            oldOffre.Description = offre.Description;
            oldOffre.Prix = offre.Prix; 
            oldOffre.NombrePlaces = offre.NombrePlaces;

            oldOffre.DateDebut = DateTime.SpecifyKind(offre.DateDebut, DateTimeKind.Utc);
            oldOffre.DateFin = DateTime.SpecifyKind(offre.DateFin, DateTimeKind.Utc);

            // ================= IMAGE =================
            if (ImageFile != null && ImageFile.Length > 0)
            {
                if (!string.IsNullOrEmpty(oldOffre.ImageUrl))
                {
                    string oldPath = Path.Combine(_env.WebRootPath, oldOffre.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                string folder = Path.Combine(_env.WebRootPath, "images/offres");
                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await ImageFile.CopyToAsync(stream);

                oldOffre.ImageUrl = "/images/offres/" + fileName;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        // DELETE (GET)
        public async Task<IActionResult> Delete(int id)
        {
            var offre = await _context.Offres.FindAsync(id);
            if (offre == null) return NotFound();

            return View("~/Views/Admin/Offres/Delete.cshtml", offre);
        }


        // DELETE (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var offre = await _context.Offres.FindAsync(id);
            if (offre == null) return NotFound();

            if (!string.IsNullOrEmpty(offre.ImageUrl))
            {
                string imagePath = Path.Combine(_env.WebRootPath, offre.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                    System.IO.File.Delete(imagePath);
            }

            _context.Offres.Remove(offre);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
