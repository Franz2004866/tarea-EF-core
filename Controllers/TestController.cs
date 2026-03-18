using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using pw2_clase5.Data;
using pw2_clase5.Models;
using pw2_clase5.Request;
using System.Security.Claims;

namespace pw2_clase5.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TestController(ApplicationDbContext context)
        {
            _context = context;
        }

        //Endpoint Público (sin JWT requerido)
        [HttpGet("public")]
        [AllowAnonymous]
        public IActionResult Public()
        {
            return Ok(new { message = "Acceso público permitido", timestamp = DateTime.UtcNow });
        }

        //Endpoint Protegido (JWT válido)
        [HttpGet("protected")]
        [Authorize]
        public IActionResult Protected()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = User.FindFirst("preferred_username")?.Value ?? "Unknown";
            var roles = User.FindAll(ClaimTypes.Role);

            return Ok(new
            {
                message = "Acceso autorizado",
                userId = userId,
                username = username,
                roles = roles.Select(r => r.Value),
                timestamp = DateTime.UtcNow
            });
        }

        //Endpoint sin Token JWT (401 Unauthorized)
        [HttpGet("unauthorized")]
        [Authorize]
#pragma warning disable CS0114 // Member hides inherited member; missing override keyword
        public IActionResult Unauthorized()
#pragma warning restore CS0114 // Member hides inherited member; missing override keyword
        {
            return Ok(new { message = "No llegará aquí sin JWT" });
        }

        //Endpoint - Solo Admins (403 Forbidden para el resto) 
        [HttpGet("admin")]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult AdminOnly()
        {
            var username = User.FindFirst("preferred_username")?.Value;
            return Ok(new { message = $"Área administrativa - {username}", timestamp = DateTime.UtcNow });
        }

        //Endpoint para guardar Usuario en BBDD
        [HttpPost("save-user")]
        [Authorize]
        public async Task<IActionResult> SaveUser([FromBody] CreateUserRequest request)
        {
            var user = new User
            {
                Username = request.Username,
                Email = request.Email
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        //Obtener Usuario por ID
        [HttpGet("user/{id}")]
        [Authorize]
        public async Task<IActionResult> GetUser(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }
    }
}
