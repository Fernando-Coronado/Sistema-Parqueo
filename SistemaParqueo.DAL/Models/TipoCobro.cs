namespace SistemaParqueo.DAL.Models
{
    public class TipoCobro
    {
        public int Id { get; set; }
        public string NombreTipo { get; set; } = string.Empty; // Ej. Carro por Hora
        public decimal CantidadCobro { get; set; } // El precio en Quetzales
        public int Estado { get; set; }
        public int TipoVehiculoId { get; set; } // Enlace relacional
    }
}
