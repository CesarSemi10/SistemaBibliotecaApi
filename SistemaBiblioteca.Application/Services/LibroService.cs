using Microsoft.Extensions.Caching.Memory;
using SistemaBiblioteca.Application.Interfaces;
using SistemaBiblioteca.Domain.Entities;

namespace SistemaBiblioteca.Application.Services
{
    public class LibroService
    {
        private readonly ILibroRepository _repo;
        private readonly IMemoryCache _cache;

        public LibroService(ILibroRepository repo, IMemoryCache cache)
        {
            _repo = repo;
            _cache = cache;
        }

        public async Task<List<Libro>> GetAll()
        {
            const string cacheKey = "libros_all";

            if (_cache.TryGetValue(cacheKey, out List<Libro>? libros))
            {
                return libros; // 🔥 devuelve desde cache
            }

            libros = await _repo.GetAll();

            var options = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(5)) // expira en 5 min
                .SetSlidingExpiration(TimeSpan.FromMinutes(2)); // se renueva si se usa

            _cache.Set(cacheKey, libros, options);

            return libros;
        }

        public Task<Libro?> GetById(Guid id) => _repo.GetById(id);

        public async Task Add(Libro libro)
        {
            await _repo.Add(libro);
            _cache.Remove("libros_all"); // 🔥 limpiar cache
        }

        public async Task Update(Libro libro)
        {
            await _repo.Update(libro);
            _cache.Remove("libros_all");
        }

        public async Task Delete(Guid id)
        {
            await _repo.Delete(id);
            _cache.Remove("libros_all");
        }
    }
}
