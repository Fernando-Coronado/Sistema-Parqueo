using Microsoft.AspNetCore.Mvc;
using SistemaParqueo.DAL.Repositories;

namespace SistemaParqueo.Web.Controllers;

public class HomeController : Controller
{
    private readonly TicketRepository _ticketRepository;

    public HomeController(TicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public IActionResult Index()
    {
        // Traemos la lista de los últimos 10 vehículos en tiempo real de la DB
        var recientes = _ticketRepository.ObtenerRecientes();
        return View(recientes);
    }
}