using Microsoft.AspNetCore.Mvc;
using SistemaParqueo.DAL.Repositories;

namespace SistemaParqueo.Web.Controllers;

public class ReporteController : Controller
{
    private readonly TicketRepository _ticketRepository;

    public ReporteController(TicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    [HttpGet]
    public IActionResult Index(DateTime? inicio, DateTime? fin)
    {
        // Si no mandan fechas, predeterminamos el día de hoy
        DateTime fechaInicio = inicio ?? DateTime.Today;
        DateTime fechaFin = fin ?? DateTime.Today;

        // Extraemos los tickets usando tu método del repositorio
        var listaTickets = _ticketRepository.ObtenerReporteFechas(fechaInicio, fechaFin);

        // Sumamos todos los montos cobrados en este rango
        decimal totalRecaudado = 0;
        foreach (var t in listaTickets)
        {
            totalRecaudado += t.MontoCobrado;
        }

        // Enviamos los datos calculados a la pantalla
        ViewBag.Total = totalRecaudado;
        ViewBag.Inicio = fechaInicio.ToString("yyyy-MM-dd");
        ViewBag.Fin = fechaFin.ToString("yyyy-MM-dd");

        return View(listaTickets);
    }
}