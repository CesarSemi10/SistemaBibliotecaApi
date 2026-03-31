using SistemaBiblioteca.Domain.Interfaces;

namespace SistemaBiblioteca.Application.Services
{
    public class AuthService
    {
        private readonly IUsuarioRepository _repo;
        private readonly IJwtService _jwt;

        public AuthService(IUsuarioRepository repo, IJwtService jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }

        public async Task<string> Login(string email, string password)
        {
            var user = await _repo.GetByEmail(email);
            if (user == null) throw new Exception("Usuario no encontrado");

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                throw new Exception("Credenciales inválidas");

            return _jwt.GenerateToken(user);
        }


    }
}
