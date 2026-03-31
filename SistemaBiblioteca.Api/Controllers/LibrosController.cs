using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaBiblioteca.Application.Services;
using SistemaBiblioteca.Domain.Entities;

namespace SistemaBiblioteca.Api.Controllers
{
    [ApiController]
    [Route("api/libros")]
    public class LibrosCrudController : ControllerBase
    {
        private readonly LibroService _service;

        public LibrosCrudController(LibroService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Get()
            => Ok(await _service.GetAll());

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(Guid id)
            => Ok(await _service.GetById(id));

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Libro libro)
        {
            await _service.Add(libro);
            return Ok(libro);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(Libro libro)
        {
            await _service.Update(libro);
            return Ok(libro);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.Delete(id);
            return Ok();
        }
    }
}
