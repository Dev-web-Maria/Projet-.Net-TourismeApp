using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TourismeApp.Models;
using TourismeApp.Services;

namespace TourismeApp.Controllers
{
    public class AuthentificationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasherService _hasher;

        public AuthentificationController(
            ApplicationDbContext context,
            PasswordHasherService hasher)
        {
            _context = context;
            _hasher = hasher;
        }


        public async Task<IActionResult> CreateAdmin()
        {
            if (await _context.Utilisateurs.AnyAsync(u => u.Email == "admin@tourisme.com"))
                return Ok("Admin existe déjà");

            var admin = new Utilisateur
            {
                Nom = "Admin",
                Email = "admin@tourisme.com",
                Role = "Admin",
                   MotDePasseHash = _hasher.Hash("Admin@123")
            };

            _context.Utilisateurs.Add(admin);
            await _context.SaveChangesAsync();

            return Ok("Admin créé avec succès");
        }


        // LOGIN (GET)
        public IActionResult Login()
        {
            return View();
        }


        // LOGIN (POST)
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || !_hasher.Verify(password, user.MotDePasseHash))
            {
                ViewBag.Error = "Email ou mot de passe incorrect.";
                return View();
            }

            // Claims (session)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Nom),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            if (user.Role == "Admin")
                return RedirectToAction("Dashboard", "Admin");

            return RedirectToAction("Index", "OffresClient");
        }


        // REGISTER (GET)
        public IActionResult Register()
        {
            return View();
        }


        // REGISTER (POST)
        [HttpPost]
        public async Task<IActionResult> Register(string nom, string email, string password)
        {
            if (await _context.Utilisateurs.AnyAsync(u => u.Email == email))
            {
                ViewBag.Error = "Cet email est déjà utilisé.";
                return View();
            }

            var client = new Client
            {
                Nom = nom,
                Email = email,
                Role = "Client",
                MotDePasseHash = _hasher.Hash(password)
            };

            _context.Utilisateurs.Add(client);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }


        // LOGOUT
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Index", "Home");
        }


        // ACCES REFUSE
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
