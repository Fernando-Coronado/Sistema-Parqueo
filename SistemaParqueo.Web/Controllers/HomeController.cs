using Microsoft.AspNetCore.Mvc;
using SistemaParqueo.BLL.Services;

namespace SistemaParqueo.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly TicketService _ticketService;

        
        public HomeController(TicketService ticketService)
        {
            _ticketService = ticketService;
        }

        public IActionResult Index()
        {
            
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Auth");
            }

            // 
            var listaTickets = _ticketService.ListarTicketsRecientes(); 

          
            return View(listaTickets);
        }
    }
}