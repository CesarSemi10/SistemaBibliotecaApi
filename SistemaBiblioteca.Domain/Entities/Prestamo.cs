using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca.Domain.Entities
{
    public class Prestamo
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public Guid LibroId { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public bool Devuelto { get; set; } = false;
        public DateTime? FechaDevolucion { get; set; }
        public Libro Libro { get; set; }
        public Usuario? Usuario { get; set; }
    }
}
