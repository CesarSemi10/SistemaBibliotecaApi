using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaBiblioteca.Application.Services;
using System.Security.Claims;

namespace SistemaBiblioteca.Api.Controllers
{
    [ApiController]
    [Route("api/prestamos")]
    public class PrestamosController : ControllerBase
    {
        private readonly PrestamoService _service;

        public PrestamosController(PrestamoService service)
        {
            _service = service;
        }

        [HttpPost("{libroId}")]
        [Authorize]
        public async Task<IActionResult> Prestar(Guid libroId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            await _service.PrestarLibro(Guid.Parse(userId), libroId);

            return Ok(new { mensaje = "Libro prestado correctamente" });
        }

        [HttpPost("devolver/{prestamoId}")]
        [Authorize]
        public async Task<IActionResult> Devolver(Guid prestamoId)
        {
            await _service.DevolverLibro(prestamoId);

            return Ok(new { mensaje = "Libro devuelto correctamente" });
        }

        [HttpGet("historial")]
        [Authorize]
        public async Task<IActionResult> Historial()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            var historial = await _service.HistorialUsuario(Guid.Parse(userId));

            return Ok(historial);
        }
    }
}
