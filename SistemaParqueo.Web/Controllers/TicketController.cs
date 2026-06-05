using Microsoft.AspNetCore.Mvc;

namespace SistemaParqueo.Web.Controllers;

public class TicketController : Controller
{
    // Carga la pantalla de Generar Ticket (/Ticket/Generar)
    public IActionResult Generar()
    {
        return View();
    }

    // Carga la pantalla de Cobrar Ticket (/Ticket/Cobrar)
    public IActionResult Cobrar()
    {
        return View();
    }
}