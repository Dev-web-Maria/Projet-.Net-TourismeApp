using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourismeApp.Models;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace TourismeApp.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Client")]
    public class CommentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{offreId}")]
        public async Task<IActionResult> GetComment(int offreId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var auteur = User.Identity?.Name ?? "Client";

            var comment = await _context.Commentaires
                .Where(c => c.OffreTouristiqueId == offreId && 
                           c.Auteur == auteur)
                .OrderByDescending(c => c.DateCommentaire)
                .Select(c => new 
                { 
                    c.Id,
                    c.Texte,
                    c.Note,
                    c.DateCommentaire
                })
                .FirstOrDefaultAsync();

            if (comment == null)
                return NotFound();

            return Ok(comment);
        }
    }
}
