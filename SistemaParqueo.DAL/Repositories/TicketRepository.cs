using System;
using System.Collections.Generic;
using MySqlConnector;
using SistemaParqueo.DAL.Models;

namespace SistemaParqueo.DAL.Repositories
{
    public class TicketRepository
    {
        private readonly ConexionDB _conexionDB;

        public TicketRepository(ConexionDB conexionDB)
        {
            _conexionDB = conexionDB;
        }

        // 1. Registrar entrada de un vehículo (Generación de Ticket)
        public bool RegistrarEntrada(Ticket ticket)
        {
            using var conexion = _conexionDB.ObtenerConexion();
            string query = @"INSERT INTO Tickets (codigo_unico, placa_vehiculo, fecha_entrada, hora_entrada, estado, tipo_vehiculo_id, tipo_cobro_id) 
                             VALUES (@codigo, @placa, @fechaIn, @horaIn, 'Activo', @tipoV, @tipoC);";

            using var comando = new MySqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@codigo", ticket.CodigoUnico);
            comando.Parameters.AddWithValue("@placa", ticket.PlacaVehiculo.ToUpper());
            comando.Parameters.AddWithValue("@fechaIn", ticket.FechaEntrada.ToString("yyyy-MM-dd"));
            comando.Parameters.AddWithValue("@horaIn", ticket.HoraEntrada);
            comando.Parameters.AddWithValue("@tipoV", ticket.TipoVehiculoId);
            comando.Parameters.AddWithValue("@tipoC", ticket.TipoCobroId);

            return comando.ExecuteNonQuery() > 0;
        }

        // 2. Buscar ticket activo por su código único (Para la pantalla de Cobro)
        public Ticket? ObtenerActivoPorCodigo(string codigo)
        {
            using var conexion = _conexionDB.ObtenerConexion();
            string query = "SELECT * FROM Tickets WHERE codigo_unico = @codigo AND estado = 'Activo' LIMIT 1;";

            using var comando = new MySqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@codigo", codigo);

            using var lector = comando.ExecuteReader();
            if (lector.Read())
            {
                return new Ticket
                {
                    Id = lector.GetInt32("id"),
                    CodigoUnico = lector.GetString("codigo_unico"),
                    PlacaVehiculo = lector.GetString("placa_vehiculo"),
                    FechaEntrada = lector.GetDateTime("fecha_entrada"),
                    HoraEntrada = lector.GetTimeSpan("hora_entrada"),
                    Estado = lector.GetString("estado"),
                    TipoVehiculoId = lector.GetInt32("tipo_vehiculo_id"),
                    TipoCobroId = lector.GetInt32("tipo_cobro_id")
                };
            }
            return null;
        }

        // 3. Procesar cobro y salida del vehículo
        public bool RegistrarSalidaYPago(string codigo, decimal monto)
        {
            using var conexion = _conexionDB.ObtenerConexion();
            string query = @"UPDATE Tickets 
                             SET fecha_salida = @fechaOut, hora_salida = @horaOut, monto_cobrado = @monto, pagado = 1, estado = 'Cobrado' 
                             WHERE codigo_unico = @codigo;";

            using var comando = new MySqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@codigo", codigo);
            comando.Parameters.AddWithValue("@monto", monto);
            comando.Parameters.AddWithValue("@fechaOut", DateTime.Now.ToString("yyyy-MM-dd"));
            comando.Parameters.AddWithValue("@horaOut", DateTime.Now.TimeOfDay);

            return comando.ExecuteNonQuery() > 0;
        }

        // 4. Listado de tickets más recientes (Pantalla Principal)
        public List<Ticket> ObtenerRecientes()
        {
            var lista = new List<Ticket>();
            using var conexion = _conexionDB.ObtenerConexion();
            string query = "SELECT * FROM Tickets ORDER BY id DESC LIMIT 10;";

            using var comando = new MySqlCommand(query, conexion);
            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new Ticket
                {
                    Id = lector.GetInt32("id"),
                    CodigoUnico = lector.GetString("codigo_unico"),
                    PlacaVehiculo = lector.GetString("placa_vehiculo"),
                    FechaEntrada = lector.GetDateTime("fecha_entrada"),
                    Estado = lector.GetString("estado"),
                    MontoCobrado = lector.GetDecimal("monto_cobrado")
                });
            }
            return lista;
        }

        // 5. Reporte de tickets cobrados por rango de fecha
        public List<Ticket> ObtenerReporteFechas(DateTime inicio, DateTime fin)
        {
            var lista = new List<Ticket>();
            using var conexion = _conexionDB.ObtenerConexion();
            string query = @"SELECT * FROM Tickets 
                             WHERE estado = 'Cobrado' AND fecha_salida BETWEEN @inicio AND @fin 
                             ORDER BY fecha_salida ASC, hora_salida ASC;";

            using var comando = new MySqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@inicio", inicio.ToString("yyyy-MM-dd"));
            comando.Parameters.AddWithValue("@fin", fin.ToString("yyyy-MM-dd"));

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new Ticket
                {
                    Id = lector.GetInt32("id"),
                    CodigoUnico = lector.GetString("codigo_unico"),
                    PlacaVehiculo = lector.GetString("placa_vehiculo"),
                    FechaEntrada = lector.GetDateTime("fecha_entrada"),
                    FechaSalida = lector.GetDateTime("fecha_salida"),
                    MontoCobrado = lector.GetDecimal("monto_cobrado")
                });
            }
            return lista;
        }
    }
}