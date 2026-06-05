using MySql.Data.MySqlClient; // O el proveedor de BD que estés usando (ej. EF Core)
using SistemaParqueo.DAL.Models;
using System;
using System.Collections.Generic;

namespace SistemaParqueo.DAL.Repositories
{
    public class TarifaRepository
    {
        private readonly string _connectionString;

        public TarifaRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // 1. Obtener todas las tarifas desde la Base de Datos
        public List<TipoCobroModel> ObtenerTodas()
        {
            var lista = new List<TipoCobroModel>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                // Ajusta los nombres de columnas a como estén exactamente en tu tabla 'TiposCobro'
                string query = "SELECT id, nombre_tipo, cantidad_cobro, estado FROM TiposCobro";
                using (var command = new MySqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new TipoCobroModel
                            {
                                Id = reader.GetInt32("id"),
                                NombreTipo = reader.GetString("nombre_tipo"),
                                CantidadCobro = reader.GetDecimal("cantidad_cobro"),
                                Estado = reader.GetInt32("estado") == 1
                            });
                        }
                    }
                }
            }
            return lista;
        }

        // 2. Insertar o Actualizar en la Base de Datos
        public bool Guardar(TipoCobroModel modelo)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                if (modelo.Id == 0) // NUEVO: Insertar tanto en TiposVehiculo como en TiposCobro si usas ambas
                {
                    string query = "INSERT INTO TiposCobro (nombre_tipo, cantidad_cobro, estado) VALUES (@nombre, @precio, 1)";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@nombre", modelo.NombreTipo);
                        command.Parameters.AddWithValue("@precio", modelo.CantidadCobro);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
                else // EDICIÓN: Actualizar precio
                {
                    string query = "UPDATE TiposCobro SET cantidad_cobro = @precio WHERE id = @id";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@precio", modelo.CantidadCobro);
                        command.Parameters.AddWithValue("@id", modelo.Id);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
        }

        // 3. Cambiar Estado (Activar/Desactivar)
        public bool CambiarEstado(int id, int nuevoEstado)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                string query = "UPDATE TiposCobro SET estado = @estado WHERE id = @id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@estado", nuevoEstado);
                    command.Parameters.AddWithValue("@id", id);
                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}