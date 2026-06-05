using System;

namespace SistemaParqueo.DAL.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string CodigoUnico { get; set; } = string.Empty; // No. Ticket solicitado
        public string PlacaVehiculo { get; set; } = string.Empty;
        public DateTime FechaEntrada { get; set; }
        public TimeSpan HoraEntrada { get; set; }
        public DateTime? FechaSalida { get; set; } // Puede ser nulo si no ha salido
        public TimeSpan? HoraSalida { get; set; }  // Puede ser nulo si no ha salido
        public decimal MontoCobrado { get; set; }
        public int Pagado { get; set; } // 0 = No pagado, 1 = Pagado
        public string Estado { get; set; } = "Activo"; // Activo, Cobrado, Anulado
        public DateTime FechaMod { get; set; }
        
        // Llaves Foráneas de la Normalización
        public int TipoVehiculoId { get; set; }
        public int TipoCobroId { get; set; }
    }
}