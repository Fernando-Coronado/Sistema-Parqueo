using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueo.BLL.Services;
using SistemaParqueo.DAL.Models;

namespace SistemaParqueo.Web.Controllers
{
    public class ReporteController : Controller
    {
        private readonly TicketService _ticketService;

        // Definición de la zona horaria oficial de Guatemala
        private static readonly TimeZoneInfo ZonaGuatemala = TimeZoneInfo.FindSystemTimeZoneById("Central America Standard Time");

        public ReporteController(TicketService ticketService)
        {
            _ticketService = ticketService;
        }

        [HttpGet]
        public IActionResult Index(DateTime? fechaInicial, DateTime? fechaFinal)
        {
            // 1. Control de Autenticación de Usuario
            if (User.Identity?.IsAuthenticated != true) 
            {
                return RedirectToAction("Login", "Auth");
            }

            // 2. Obtener la fecha de Hoy basada estrictamente en la hora de Guatemala
            DateTime hoyGuatemala = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ZonaGuatemala).Date;

            DateTime inicio = fechaInicial ?? hoyGuatemala;
            DateTime fin = fechaFinal ?? hoyGuatemala;

            // 3. Extensión inclusiva del rango de tiempo (Hasta el último segundo del día final)
            DateTime fechaInicioFiltro = inicio.Date;
            DateTime fechaFinFiltro = fin.Date.AddDays(1).AddTicks(-1);

            // 4. Consulta de datos pasando el rango de tiempo absoluto
            var ticketsFiltrados = _ticketService.ConsultarReporteFechas(fechaInicioFiltro, fechaFinFiltro);
            
            if (ticketsFiltrados == null)
            {
                ticketsFiltrados = new List<Ticket>();
            }

            // 5. CÁLCULO DE FINANZAS: Únicamente tickets cobrados/cancelados (Monto > 0 o con fecha de salida)
            decimal totalCaja = ticketsFiltrados
                .Where(t => t.MontoCobrado > 0 || t.FechaSalida != null)
                .Sum(t => t.MontoCobrado);

            int vehiculosCobrados = ticketsFiltrados
                .Count(t => t.MontoCobrado > 0 || t.FechaSalida != null);

            // 6. Asignación de variables al ViewBag para renderizar los componentes
            ViewBag.FechaInicial = inicio.ToString("yyyy-MM-dd");
            ViewBag.FechaFinal = fin.ToString("yyyy-MM-dd");
            ViewBag.TotalCaja = totalCaja;
            ViewBag.VehiculosCobrados = vehiculosCobrados;

            // 7. Retorno del listado hacia la vista
            return View(ticketsFiltrados);
        }
    }
}