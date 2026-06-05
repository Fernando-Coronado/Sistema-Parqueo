using System;
using System.Security.Cryptography;
using System.Text;
using SistemaParqueo.DAL.Models;
using SistemaParqueo.DAL.Repositories;

namespace SistemaParqueo.BLL.Services
{
    public class AuthService
    {
        private readonly UsuarioRepository _usuarioRepo;

        public AuthService(UsuarioRepository usuarioRepo)
        {
            _usuarioRepo = usuarioRepo;
        }

        // Regla: Validar login verificando contraseñas encriptadas
        public bool ValidarLogin(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            var usuario = _usuarioRepo.ObtenerPorUsername(username);
            if (usuario == null || usuario.Estado == 0) 
                return false; // Usuario no existe o está inactivo

            // Encriptamos la contraseña ingresada para ver si coincide con el Hash de la DB
            string hashIntento = EncriptarSHA256(password);
            return usuario.PasswordHash == hashIntento;
        }

        // Regla: Registrar un nuevo operador encriptando su password de forma segura
        public bool RegistrarOperador(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            var usuario = new Usuario
            {
                Username = username,
                PasswordHash = EncriptarSHA256(password),
                Estado = 1 // Activo por defecto
            };

            return _usuarioRepo.CrearUsuario(usuario);
        }

        // Algoritmo matemático seguro SHA-256
        private string EncriptarSHA256(string texto)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));
            var sb = new StringBuilder();
            foreach (var b in bytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
    }
}