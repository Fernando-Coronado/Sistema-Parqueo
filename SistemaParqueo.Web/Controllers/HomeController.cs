using Microsoft.AspNetCore.Mvc;
using SistemaParqueo.BLL.Services;

namespace SistemaParqueo.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly TicketService _ticketService;

        // Inyectamos el TicketService que está registrado en tu Program.cs
        public HomeController(TicketService ticketService)
        {
            _ticketService = ticketService;
        }

        public IActionResult Index()
        {
            // 💡 Usando '?.IsAuthenticated != true' eliminamos la advertencia CS8602 de objeto nulo
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Auth");
            }

            // 🔥 ¡LISTO! Conectado con tu método de la BLL
            var listaTickets = _ticketService.ListarTicketsRecientes(); 

            // Pasamos la lista a la vista para que el @foreach de la pantalla dibuje la tabla
            return View(listaTickets);
        }
    }
}