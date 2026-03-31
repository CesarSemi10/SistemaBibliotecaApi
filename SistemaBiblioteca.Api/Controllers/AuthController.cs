using Microsoft.AspNetCore.Mvc;
using SistemaBiblioteca.Application.DTOs;
using SistemaBiblioteca.Application.Services;

namespace SistemaBiblioteca.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _auth;
        private readonly UsuarioService _service;

        public AuthController(AuthService auth, UsuarioService usuarioService)
        {
            _auth = auth;
            _service = usuarioService;

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var token = await _auth.Login(dto.Email, dto.Password);
            return Ok(new { token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            await _service.Registrar(dto);
            return Ok(new { mensaje = "Usuario registrado correctamente" });
        }
    }
}
