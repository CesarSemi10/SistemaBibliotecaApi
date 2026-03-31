using SistemaBiblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca.Application.Interfaces
{
    public interface ILibroRepository
    {
        Task<List<Libro>> GetAll();
        Task<Libro?> GetById(Guid id);
        Task Add(Libro libro);
        Task Update(Libro libro);
        Task Delete(Guid id);
    }
}
