using System;
using System.Collections.Generic;
using MySqlConnector;
using SistemaParqueo.DAL.Models;

namespace SistemaParqueo.DAL.Repositories
{
    public class UsuarioRepository
    {
        private readonly ConexionDB _conexionDB;

        public UsuarioRepository(ConexionDB conexionDB)
        {
            _conexionDB = conexionDB;
        }

        // 1. Buscar usuario por username (Esencial para el Login encriptado)
        public Usuario? ObtenerPorUsername(string username)
        {
            using var conexion = _conexionDB.ObtenerConexion();
            string query = "SELECT id, username, password_hash, estado FROM Usuarios WHERE username = @username LIMIT 1;";
            
            using var comando = new MySqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@username", username);

            using var lector = comando.ExecuteReader();
            if (lector.Read())
            {
                return new Usuario
                {
                    Id = lector.GetInt32("id"),
                    Username = lector.GetString("username"),
                    PasswordHash = lector.GetString("password_hash"),
                    Estado = lector.GetInt32("estado")
                };
            }
            return null;
        }

        // 2. Crear nuevo usuario (Para el registro del Login)
        public bool CrearUsuario(Usuario usuario)
        {
            using var conexion = _conexionDB.ObtenerConexion();
            string query = "INSERT INTO Usuarios (username, password_hash, estado) VALUES (@username, @password, @estado);";

            using var comando = new MySqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@username", usuario.Username);
            comando.Parameters.AddWithValue("@password", usuario.PasswordHash);
            comando.Parameters.AddWithValue("@estado", usuario.Estado);

            return comando.ExecuteNonQuery() > 0;
        }

        // ==========================================================
        // NUEVOS MÉTODOS ADICIONALES PARA EL CRUD COMPLETO DEL PDF
        // ==========================================================

        // 3. Listar todos los usuarios para la tabla de mantenimiento
        public List<Usuario> ObtenerTodos()
        {
            var lista = new List<Usuario>();
            using var conexion = _conexionDB.ObtenerConexion();
            string query = "SELECT id, username, estado FROM Usuarios ORDER BY id DESC;";

            using var comando = new MySqlCommand(query, conexion);
            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new Usuario
                {
                    Id = lector.GetInt32("id"),
                    Username = lector.GetString("username"),
                    Estado = lector.GetInt32("estado")
                });
            }
            return lista;
        }

        // 4. Actualizar estado o nombre de usuario
        public bool ActualizarUsuario(Usuario usuario)
        {
            using var conexion = _conexionDB.ObtenerConexion();
            string query = "UPDATE Usuarios SET username = @username, estado = @estado WHERE id = @id;";

            using var comando = new MySqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@username", usuario.Username);
            comando.Parameters.AddWithValue("@estado", usuario.Estado);
            comando.Parameters.AddWithValue("@id", usuario.Id);

            return comando.ExecuteNonQuery() > 0;
        }

        // 5. Eliminar usuario de la base de datos
        public bool EliminarUsuario(int id)
        {
            using var conexion = _conexionDB.ObtenerConexion();
            string query = "DELETE FROM Usuarios WHERE id = @id;";

            using var comando = new MySqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@id", id);

            return comando.ExecuteNonQuery() > 0;
        }
    }
}