using Microsoft.EntityFrameworkCore;
using SistemaBiblioteca.Domain.Entities;
using SistemaBiblioteca.Domain.Interfaces;
using SistemaBiblioteca.Infrastructure.Persistence;

namespace SistemaBiblioteca.Infrastructure.Repositories
{
    public class PrestamoRepository : IPrestamoRepository
    {
        private readonly AppDbContext _context;

        public PrestamoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Prestamo>> GetByUsuario(Guid usuarioId)
        {
            return await _context.Prestamos
                .Where(x => x.UsuarioId == usuarioId && !x.Devuelto)
                .ToListAsync();
        }

        public async Task Add(Prestamo prestamo)
        {
            _context.Prestamos.Add(prestamo);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Prestamo prestamo)
        {
            _context.Prestamos.Update(prestamo);
            await _context.SaveChangesAsync();
        }

        public async Task<Prestamo?> GetById(Guid id)
        {
            return await _context.Prestamos.FindAsync(id);
        }

        public async Task<List<Prestamo>> GetHistorialByUsuario(Guid usuarioId)
        {
            return await _context.Prestamos
                .Include(x => x.Libro) // 🔥 SOLUCIÓN
                .Where(x => x.UsuarioId == usuarioId)
                .OrderByDescending(x => x.FechaPrestamo)
                .ToListAsync();
        }
    }
}
