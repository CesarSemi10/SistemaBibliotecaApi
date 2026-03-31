using Microsoft.EntityFrameworkCore;
using SistemaBiblioteca.Domain.Entities;
using SistemaBiblioteca.Domain.Interfaces;
using SistemaBiblioteca.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> GetByEmail(string email)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task Add(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
        }
    }
}
