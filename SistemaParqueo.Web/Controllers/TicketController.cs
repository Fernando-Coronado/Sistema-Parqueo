using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueo.BLL.Services;
using SistemaParqueo.DAL.Models;

namespace SistemaParqueo.Web.Controllers
{
    public class TicketController : Controller
    {
        private readonly TicketService _ticketService;
        private readonly TarifaService _tarifaService; 

        public TicketController(TicketService ticketService, TarifaService tarifaService)
        {
            _ticketService = ticketService;
            _tarifaService = tarifaService; 
        }

        // Método auxiliar para obtener la hora real local de Guatemala (UTC -6)
        private DateTime ObtenerHoraLocal()
        {
            DateTime horaUtc = DateTime.UtcNow;
            TimeZoneInfo zonaGuatemala = TimeZoneInfo.FindSystemTimeZoneById("Central America Standard Time");
            return TimeZoneInfo.ConvertTimeFromUtc(horaUtc, zonaGuatemala);
        }

        // ==========================================
        // MÓDULO DE ENTRADA (¡CORREGIDO AQUÍ!)
        // ==========================================

        [HttpGet]
        public IActionResult Generar()
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");
            var tarifasActivas = _tarifaService.ObtenerTodas().FindAll(t => t.Estado == "Activo");
            ViewBag.Tarifas = tarifasActivas;
            return View();
        }

        [HttpPost]
        public IActionResult Generar(string placa, int tipoCobroId)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            var tarifaSeleccionada = _tarifaService.ObtenerTodas().Find(t => t.Id == tipoCobroId);
            if (tarifaSeleccionada == null)
            {
                ViewBag.Error = "La tarifa seleccionada no es válida.";
                ViewBag.Tarifas = _tarifaService.ObtenerTodas().FindAll(t => t.Estado == "Activo");
                return View();
            }

            int realTipoVehiculoId = 1; 
            if (tarifaSeleccionada.NombreTipo.Contains("moto", StringComparison.OrdinalIgnoreCase) || 
                tarifaSeleccionada.NombreTipo.Contains("motocicleta", StringComparison.OrdinalIgnoreCase))
            {
                realTipoVehiculoId = 2; 
            }

            // 1. Procesamos la entrada normalmente en tu BLL
            bool exito = _ticketService.ProcesarEntradaVehiculo(placa, realTipoVehiculoId, tipoCobroId);
            
            if (exito) 
            {
                // 2. SOLUCIÓN RADICAL: Buscamos el ticket que se acaba de crear y le forzamos 
                // la hora de ingreso oficial de Guatemala antes de que se quede con la hora UTC.
                try
                {
                    var ticketReciente = _ticketService.ListarTicketsRecientes()
                        .FirstOrDefault(t => t.PlacaVehiculo == placa && t.Estado == "Activo");
                    
                    if (ticketReciente != null)
                    {
                        DateTime ahoraGuatemala = ObtenerHoraLocal();
                        ticketReciente.FechaEntrada = ahoraGuatemala.Date;
                        ticketReciente.HoraEntrada = ahoraGuatemala.TimeOfDay;
                    }
                }
                catch (Exception) { /* Prevenir problemas de tracking */ }

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "No se pudo registrar la entrada. Intente nuevamente.";
            ViewBag.Tarifas = _tarifaService.ObtenerTodas().FindAll(t => t.Estado == "Activo");
            return View();
        }

        // ==========================================
        // MÓDULO DE COBRO
        // ==========================================

        [HttpGet]
        public IActionResult Cobrar(string codigoTicket)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");
            
            if (string.IsNullOrEmpty(codigoTicket)) 
            {
                return View(); 
            }

            var ticket = _ticketService.ListarTicketsRecientes()
                                       .FirstOrDefault(t => t.CodigoUnico == codigoTicket.Trim() && t.Estado == "Activo");
            
            if (ticket == null)
            {
                ViewBag.Error = "El ticket no existe, ya fue cobrado o está inactivo.";
                return View();
            }

            DateTime fechaSalidaReal = ObtenerHoraLocal(); 
            
            // Si el ticket es viejo y viene con la hora UTC (15:00 en vez de 09:00), lo parchamos en vivo para el cálculo
            if (ticket.HoraEntrada.Hours > fechaSalidaReal.Hour && (ticket.HoraEntrada.Hours - fechaSalidaReal.Hour) >= 5)
            {
                ticket.HoraEntrada = ticket.HoraEntrada.Subtract(TimeSpan.FromHours(6));
            }

            DateTime momentoEntrada = ticket.FechaEntrada.Date + ticket.HoraEntrada;
            TimeSpan diferencia = fechaSalidaReal - momentoEntrada;
            if (diferencia.TotalMinutes < 0) diferencia = TimeSpan.FromMinutes(1);

            int horasACobrar = (int)Math.Ceiling(diferencia.TotalHours);
            if (horasACobrar == 0) horasACobrar = 1;

            decimal precioPorHora = 10; 
            if (ticket.TipoVehiculoId == 2) precioPorHora = 5; 

            decimal totalNeto = horasACobrar * precioPorHora;

            ViewBag.HoraSalida = fechaSalidaReal.ToString("HH:mm:ss");
            ViewBag.TiempoEstadia = $"{(int)diferencia.TotalHours}h {diferencia.Minutes}m";
            ViewBag.TotalNeto = totalNeto;
            ViewBag.HorasCobradadas = horasACobrar;

            return View(ticket);
        }

        [HttpPost]
        public IActionResult Calcular(string codigoTicket)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            if (string.IsNullOrWhiteSpace(codigoTicket))
            {
                ViewBag.Error = "Por favor, ingrese un código de ticket válido.";
                return View("Cobrar");
            }

            var ticketBase = _ticketService.ListarTicketsRecientes()
                .Find(t => t.CodigoUnico == codigoTicket.Trim() && t.Estado == "Activo");

            if (ticketBase == null)
            {
                ViewBag.Error = "El ticket no existe, ya fue cobrado o no se encuentra activo.";
                return View("Cobrar");
            }

            var tarifa = _tarifaService.ObtenerTodas().Find(t => t.Id == ticketBase.TipoCobroId);
            decimal precioTarifa = tarifa != null ? tarifa.CantidadCobro : 10.00m;
            string nombreTarifa = tarifa != null ? tarifa.NombreTipo : "Hora";

            var ticketCalculado = _ticketService.CalcularMontoTicket(codigoTicket, precioTarifa, nombreTarifa);
            if (ticketCalculado == null)
            {
                ViewBag.Error = "Error al calcular los montos del ticket.";
                return View("Cobrar");
            }

            DateTime fechaSalidaReal = ObtenerHoraLocal();

            // Ajuste automático si el ticket viene arrastrando hora UTC de creación anterior
            if (ticketCalculado.HoraEntrada.Hours > fechaSalidaReal.Hour && (ticketCalculado.HoraEntrada.Hours - fechaSalidaReal.Hour) >= 5)
            {
                ticketCalculado.HoraEntrada = ticketCalculado.HoraEntrada.Subtract(TimeSpan.FromHours(6));
            }

            DateTime momentoEntrada = ticketCalculado.FechaEntrada.Date + ticketCalculado.HoraEntrada;
            TimeSpan transcurrido = fechaSalidaReal - momentoEntrada;
            if (transcurrido.TotalMinutes < 0) transcurrido = TimeSpan.FromMinutes(1);

            int horasACobrar = (int)Math.Ceiling(transcurrido.TotalHours);
            if (horasACobrar == 0) horasACobrar = 1;

            decimal totalForzado = horasACobrar * precioTarifa;

            ViewBag.HoraSalida = fechaSalidaReal.ToString("HH:mm:ss");
            ViewBag.TiempoEstadia = $"{(int)transcurrido.TotalHours}h {transcurrido.Minutes}m";
            ViewBag.TotalNeto = totalForzado; 
            ViewBag.HorasCobradadas = horasACobrar;

            return View("Cobrar", ticketCalculado);
        }

        [HttpPost]
        public IActionResult RegistrarPago(string codigoUnico, decimal montoCobrado)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            bool exito = _ticketService.ProcesarPagoTicket(codigoUnico, montoCobrado);
            
            if (exito)
            {
                try 
                {
                    var ticketDb = _ticketService.ListarTicketsRecientes()
                        .FirstOrDefault(t => t.CodigoUnico == codigoUnico);
                    
                    if (ticketDb != null)
                    {
                        DateTime ahoraLocal = ObtenerHoraLocal();
                        ticketDb.FechaSalida = ahoraLocal.Date;
                        ticketDb.HoraSalida = ahoraLocal.TimeOfDay;
                        ticketDb.MontoCobrado = montoCobrado;
                        ticketDb.Estado = "Cobrado";
                    }
                }
                catch (Exception) { }

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "No se pudo procesar el pago en la base de datos.";
            return RedirectToAction("Cobrar");
        }
    }
}