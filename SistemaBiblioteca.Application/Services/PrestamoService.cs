using SistemaBiblioteca.Application.DTOs;
using SistemaBiblioteca.Application.Interfaces;
using SistemaBiblioteca.Domain.Entities;
using SistemaBiblioteca.Domain.Interfaces;

namespace SistemaBiblioteca.Application.Services
{
    public class PrestamoService
    {
        private readonly IPrestamoRepository _prestamoRepo;
        private readonly ILibroRepository _libroRepo;

        public PrestamoService(IPrestamoRepository prestamoRepo, ILibroRepository libroRepo)
        {
            _prestamoRepo = prestamoRepo;
            _libroRepo = libroRepo;
        }

        public async Task PrestarLibro(Guid usuarioId, Guid libroId)
        {
            var libro = await _libroRepo.GetById(libroId);

            if (libro == null)
                throw new Exception("Libro no existe");

            // ❌ Regla 1: sin stock
            if (libro.Stock <= 0)
                throw new Exception("No hay stock disponible");

            var prestamosUsuario = await _prestamoRepo.GetByUsuario(usuarioId);

            // ❌ Regla 2: máximo 3 libros
            if (prestamosUsuario.Count >= 3)
                throw new Exception("Límite de préstamos alcanzado");

            // ❌ Regla 3: ya tiene ese libro
            if (prestamosUsuario.Any(x => x.LibroId == libroId))
                throw new Exception("Ya tienes este libro");

            // ✅ Crear préstamo
            var prestamo = new Prestamo
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuarioId,
                LibroId = libroId,
                FechaPrestamo = DateTime.UtcNow
            };

            // 🔽 disminuir stock
            libro.Stock--;

            await _prestamoRepo.Add(prestamo);
            await _libroRepo.Update(libro);
        }

        public async Task DevolverLibro(Guid prestamoId)
        {
            var prestamo = await _prestamoRepo.GetById(prestamoId);

            if (prestamo == null)
                throw new Exception("Préstamo no existe");

            if (prestamo.Devuelto)
                throw new Exception("El libro ya fue devuelto");

            var libro = await _libroRepo.GetById(prestamo.LibroId);

            if (libro == null)
                throw new Exception("Libro no encontrado");

            // 🔄 marcar devolución
            prestamo.Devuelto = true;
            prestamo.FechaDevolucion = DateTime.UtcNow;

            // 🔼 aumentar stock
            libro.Stock++;

            await _prestamoRepo.Update(prestamo);
            await _libroRepo.Update(libro);
        }

        public async Task<List<HistorialDTO>> HistorialUsuario(Guid usuarioId)
        {
            var prestamos = await _prestamoRepo.GetHistorialByUsuario(usuarioId);

            return prestamos.Select(x => new HistorialDTO
            {
                Titulo = x.Libro.Titulo.ToString(),
                FechaPrestamo = x.FechaPrestamo,
                FechaDevolucion = x.FechaDevolucion,
                Devuelto = x.Devuelto
            }).ToList();
        }
    }
}
