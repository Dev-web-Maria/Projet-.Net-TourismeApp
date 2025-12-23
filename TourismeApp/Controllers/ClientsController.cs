using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourismeApp.Models;

namespace TourismeApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ClientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientsController(ApplicationDbContext context)
        {
            _context = context;
        }


        // LISTE DES CLIENTS
        public async Task<IActionResult> Index()
        {
            var clients = await _context.Utilisateurs
                .OfType<Client>()
                .ToListAsync();

            return View("~/Views/Admin/Clients/Index.cshtml", clients);
        }


        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var client = await _context.Utilisateurs
                .OfType<Client>()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (client == null) return NotFound();

            return View("~/Views/Admin/Clients/Details.cshtml", client);
        }


        // CREATE (GET)
        public IActionResult Create()
        {
            return View("~/Views/Admin/Clients/Create.cshtml");
        }


        // CREATE (POST)
        [HttpPost]
        public async Task<IActionResult> Create(Client client)
        {
            client.Role = "Client";

            if (!ModelState.IsValid)
                return View("~/Views/Admin/Clients/Create.cshtml", client);

            _context.Set<Utilisateur>().Add(client);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // EDIT (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var client = await _context.Utilisateurs
                .OfType<Client>()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (client == null)
                return NotFound();

            return View("~/Views/Admin/Clients/Edit.cshtml", client);
        }


        // EDIT (POST)
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Client client)
        {
            if (id != client.Id)
                return NotFound();

            var existingClient = await _context.Utilisateurs
                .OfType<Client>()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (existingClient == null)
                return NotFound();

            // Mise à jour des champs
            existingClient.Nom = client.Nom;
            existingClient.Email = client.Email;
            existingClient.Telephone = client.Telephone;
            existingClient.Adresse = client.Adresse;

            // Mise à jour du mot de passe si fourni
            if (!string.IsNullOrEmpty(client.NouveauMotDePasse))
                existingClient.MotDePasseHash = client.NouveauMotDePasse;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // DELETE (GET)
        public async Task<IActionResult> Delete(int id)
        {
            var client = await _context.Utilisateurs
                .OfType<Client>()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (client == null)
                return NotFound();

            return View("~/Views/Admin/Clients/Delete.cshtml", client);
        }


        // DELETE (POST)
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = await _context.Utilisateurs
                .OfType<Client>()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (client != null)
            {
                // Supprimer d'abord les réservations liées au client
                var reservations = await _context.Reservations
                    .Where(r => r.ClientId == id)
                    .ToListAsync();
                
                _context.Reservations.RemoveRange(reservations);

                // Puis supprimer le client
                _context.Set<Utilisateur>().Remove(client);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Le client {client.Nom} a été supprimé avec succès.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
