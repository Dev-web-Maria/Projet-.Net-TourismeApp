using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TourismeApp.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }

        public string Nom { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Ici tu stockes un hash, pas le mot de passe en clair
        public string MotDePasseHash { get; set; } = string.Empty;

        [ValidateNever]
        public string Role { get; set; } = "Client";
    }
}
