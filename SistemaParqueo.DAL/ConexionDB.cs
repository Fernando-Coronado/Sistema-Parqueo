using MySqlConnector;

namespace SistemaParqueo.DAL
{
    public class ConexionDB
    {
        private readonly string _connectionString;

        public ConexionDB(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Método centralizado para obtener la conexión abierta a Clever Cloud
        public MySqlConnection ObtenerConexion()
        {
            var conexion = new MySqlConnection(_connectionString);
            conexion.Open();
            return conexion;
        }
    }
}