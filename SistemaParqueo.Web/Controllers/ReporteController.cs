using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueo.BLL.Services;
using SistemaParqueo.DAL.Models;

namespace SistemaParqueo.Web.Controllers
{
    public class ReporteController : Controller
    {
        private readonly TicketService _ticketService;
        private readonly TarifaService _tarifaService;

        public ReporteController(TicketService ticketService, TarifaService tarifaService)
        {
            _ticketService = ticketService;
            _tarifaService = tarifaService;
        }

        [HttpGet]
        public IActionResult Index(DateTime? fechaInicio, DateTime? fechaFin)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            DateTime inicio = fechaInicio ?? DateTime.Today;
            DateTime fin = fechaFin ?? DateTime.Today;
            DateTime finCompleto = fin.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

            List<Ticket> listaTickets = _ticketService.ConsultarReporteFechas(inicio, finCompleto);

            decimal totalGanado = 0;
            int totalVehiculos = 0;
            int carrosCobrados = 0;
            int motosCobradas = 0;

            foreach (var t in listaTickets)
            {
                if (t.Estado != null)
                {
                    string estadoMinuscula = t.Estado.ToLower();

                    // SOLUCCIÓN CRÍTICA: En lugar de buscar igualdad exacta, verificamos si CONTIENE la palabra de cobro
                    // Esto solucionará el problema si guardas "Cobrado (Q 10.00)" en la base de datos.
                    if (estadoMinuscula.Contains("cobrado") || estadoMinuscula.Contains("finalizado"))
                    {
                        totalGanado += t.MontoCobrado;
                        totalVehiculos++;

                        // 1 = Automóvil, 2 = Motocicleta según tu DB
                        if (t.TipoVehiculoId == 1) 
                        {
                            carrosCobrados++;
                        }
                        else if (t.TipoVehiculoId == 2) 
                        {
                            motosCobradas++;
                        }
                    }
                }
            }

            // Enviamos los datos calculados a la vista
            ViewBag.FechaInicio = inicio.ToString("yyyy-MM-dd");
            ViewBag.FechaFin = fin.ToString("yyyy-MM-dd");
            ViewBag.TotalGanado = totalGanado;
            ViewBag.TotalVehiculos = totalVehiculos;
            ViewBag.CarrosCobrados = carrosCobrados;
            ViewBag.MotosCobradas = motosCobradas;

            return View(listaTickets);
        }
    }
}