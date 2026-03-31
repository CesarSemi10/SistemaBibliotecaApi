using SistemaBiblioteca.Application.DTOs;
using SistemaBiblioteca.Domain.Entities;
using SistemaBiblioteca.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca.Application.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _repo;

        public UsuarioService(IUsuarioRepository repo)
        {
            _repo = repo;
        }

        public async Task Registrar(RegisterDTO dto)
        {
            var existe = await _repo.GetByEmail(dto.Email);
            if (existe != null)
                throw new Exception("El usuario ya existe");

            var usuario = new Usuario
            {
                Id = Guid.NewGuid(),
                Nombre = dto.Nombre,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Rol = "Usuario"
            };

            await _repo.Add(usuario);
        }
    }
}
