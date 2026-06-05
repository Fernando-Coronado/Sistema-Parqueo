using System;
using System.Collections.Generic;
using SistemaParqueo.DAL.Models;
using SistemaParqueo.DAL.Repositories;

namespace SistemaParqueo.BLL.Services
{
    public class TicketService
    {
        private readonly TicketRepository _ticketRepo;

        public TicketService(TicketRepository ticketRepo)
        {
            _ticketRepo = ticketRepo;
        }

        // Regla: Generación automática de ticket con código único
        public bool ProcesarEntradaVehiculo(string placa, int tipoVehiculoId, int tipoCobroId)
        {
            if (string.IsNullOrWhiteSpace(placa)) return false;

            // Generamos un código único usando la fecha y hora exacta (Garantiza unicidad instantánea)
            string codigoUnico = "TCK-" + DateTime.Now.ToString("yyMMddHHmmss");

            var nuevoTicket = new Ticket
            {
                CodigoUnico = codigoUnico,
                PlacaVehiculo = placa.ToUpper().Trim(),
                FechaEntrada = DateTime.Today,
                HoraEntrada = DateTime.Now.TimeOfDay,
                TipoVehiculoId = tipoVehiculoId,
                TipoCobroId = tipoCobroId,
                Estado = "Activo"
            };

            return _ticketRepo.RegistrarEntrada(nuevoTicket);
        }

        // Regla: Procesar cobro calculando el precio según el tiempo transcurrido
        public Ticket? CalcularMontoTicket(string codigo, decimal precioTarifa, string nombreTarifa)
        {
            var ticket = _ticketRepo.ObtenerActivoPorCodigo(codigo.Trim());
            if (ticket == null) return null;

            // Unimos fecha y hora de entrada en un solo objeto de tiempo para calcular la diferencia
            var momentoEntrada = ticket.FechaEntrada.Add(ticket.HoraEntrada);
            var momentoSalida = DateTime.Now;
            
            TimeSpan tiempoTranscurrido = momentoSalida - momentoEntrada;
            decimal totalACobrar = 0;

            // Validar si la tarifa se cobra por Hora o por Día configurado en DB
            if (nombreTarifa.ToLower().Contains("hora"))
            {
                // Redondeamos hacia arriba: si estuvo 1 hora y 5 minutos, cobra 2 horas (Estándar de parqueos)
                double horas = Math.Ceiling(tiempoTranscurrido.TotalHours);
                if (horas < 1) horas = 1; // Mínimo cobrar 1 hora
                totalACobrar = (decimal)horas * precioTarifa;
            }
            else // Cobro por Día
            {
                double dias = Math.Ceiling(tiempoTranscurrido.TotalDays);
                if (dias < 1) dias = 1; // Mínimo cobrar 1 día
                totalACobrar = (decimal)dias * precioTarifa;
            }

            ticket.MontoCobrado = totalACobrar;
            return ticket;
        }

        // Regla: Confirmar pago del ticket
        public bool ProcesarPagoTicket(string codigo, decimal monto)
        {
            if (string.IsNullOrWhiteSpace(codigo) || monto < 0) return false;
            return _ticketRepo.RegistrarSalidaYPago(codigo, monto);
        }

        // Puentes directos hacia las consultas de reportes y listados de la DAL
        public List<Ticket> ListarTicketsRecientes()
        {
            return _ticketRepo.ObtenerRecientes();
        }

        public List<Ticket> ConsultarReporteFechas(DateTime inicio, DateTime fin)
        {
            return _ticketRepo.ObtenerReporteFechas(inicio, fin);
        }
    }
}