using Microsoft.EntityFrameworkCore;
using SistemaBiblioteca.Application.Interfaces;
using SistemaBiblioteca.Domain.Entities;
using SistemaBiblioteca.Infrastructure.Persistence;

namespace SistemaBiblioteca.Infrastructure.Repositories
{
    public class LibroRepository : ILibroRepository
    {
        private readonly AppDbContext _context;

        public LibroRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Libro>> GetAll()
            => await _context.Libros.ToListAsync();

        public async Task<Libro?> GetById(Guid id)
            => await _context.Libros.FindAsync(id);

        public async Task Add(Libro libro)
        {
            _context.Libros.Add(libro);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Libro libro)
        {
            _context.Libros.Update(libro);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro != null)
            {
                _context.Libros.Remove(libro);
                await _context.SaveChangesAsync();
            }
        }
    }
}
