using SistemaBiblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca.Domain.Interfaces
{
    public interface IPrestamoRepository
    {
        Task<List<Prestamo>> GetByUsuario(Guid usuarioId);
        Task Add(Prestamo prestamo);
        Task<Prestamo?> GetById(Guid id);
        Task Update(Prestamo prestamo);
        Task<List<Prestamo>> GetHistorialByUsuario(Guid usuarioId);
    }
}
