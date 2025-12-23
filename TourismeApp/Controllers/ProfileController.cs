using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TourismeApp.Models;

namespace TourismeApp.Controllers
{
    [Authorize(Roles = "Client")]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }


        // INDEX: Afficher le profil
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var client = await _context.Clients.FindAsync(userId);
            if (client == null)
                return NotFound();

            return View("~/Views/Client/Profile/Index.cshtml", client);
        }


        // EDIT (GET): Formulaire de modification
        public async Task<IActionResult> Edit()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var client = await _context.Clients.FindAsync(userId);
            if (client == null)
                return NotFound();

            return View("~/Views/Client/Profile/Edit.cshtml", client);
        }


        // EDIT (POST): Enregistrer les modifications
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Client model)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var client = await _context.Clients.FindAsync(userId);
            if (client == null)
                return NotFound();

            // Mise à jour des champs modifiables
            client.Telephone = model.Telephone;
            client.Adresse = model.Adresse;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Votre profil a été mis à jour avec succès !";
            return RedirectToAction(nameof(Index));
        }
    }
}
