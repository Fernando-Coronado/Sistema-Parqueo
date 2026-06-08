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

        // Definimos zona horaria de guate 
        private static readonly TimeZoneInfo ZonaGuatemala = TimeZoneInfo.FindSystemTimeZoneById("Central America Standard Time");

        public ReporteController(TicketService ticketService)
        {
            _ticketService = ticketService;
        }

        [HttpGet]
        public IActionResult Index(DateTime? fechaInicial, DateTime? fechaFinal)
        {
            // autenticamos usuario
            if (User.Identity?.IsAuthenticated != true) 
            {
                return RedirectToAction("Login", "Auth");
            }

            // haciendo la conversion de fecha del servidor a fecha y hora guate
            DateTime hoyGuatemala = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ZonaGuatemala).Date;

            DateTime inicio = fechaInicial ?? hoyGuatemala;
            DateTime fin = fechaFinal ?? hoyGuatemala;

            
            DateTime fechaInicioFiltro = inicio.Date;
            DateTime fechaFinFiltro = fin.Date.AddDays(1).AddTicks(-1);

           
            var ticketsFiltrados = _ticketService.ConsultarReporteFechas(fechaInicioFiltro, fechaFinFiltro);
            
            if (ticketsFiltrados == null)
            {
                ticketsFiltrados = new List<Ticket>();
            }

            // calculando solo tickets cobrados
            decimal totalCaja = ticketsFiltrados
                .Where(t => t.MontoCobrado > 0 || t.FechaSalida != null)
                .Sum(t => t.MontoCobrado);

            int vehiculosCobrados = ticketsFiltrados
                .Count(t => t.MontoCobrado > 0 || t.FechaSalida != null);

            
            ViewBag.FechaInicial = inicio.ToString("yyyy-MM-dd");
            ViewBag.FechaFinal = fin.ToString("yyyy-MM-dd");
            ViewBag.TotalCaja = totalCaja;
            ViewBag.VehiculosCobrados = vehiculosCobrados;

           
            return View(ticketsFiltrados);
        }
    }
}