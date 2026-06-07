using System;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueo.BLL.Services;
using SistemaParqueo.DAL.Models;

namespace SistemaParqueo.Web.Controllers
{
    public class CobroController : Controller
    {
        private readonly TicketService _ticketService;
        private readonly TarifaService _tarifaService;

        // Constructor que inyecta tus dos servicios de la capa BLL
        public CobroController(TicketService ticketService, TarifaService tarifaService)
        {
            _ticketService = ticketService;
            _tarifaService = tarifaService;
        }

        // 1. MUESTRA LA VISTA CON EL FORMULARIO DE BÚSQUEDA (GET: /Cobro/Buscar)
        [HttpGet]
        public IActionResult Buscar()
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");
            return View();
        }

        // 2. BUSCA EL TICKET Y CALCULA EL MONTO SEGÚN TUS REGLAS (POST: /Cobro/Calcular)
        [HttpPost]
        public IActionResult Calcular(string codigoTicket)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            if (string.IsNullOrWhiteSpace(codigoTicket))
            {
                ViewBag.Error = "Por favor, ingrese un código de ticket válido.";
                return View("Buscar");
            }

            // Para calcular el monto, tu método requiere el precio de la tarifa y su nombre.
            // Primero necesitamos recuperar el ticket crudo para saber qué TipoCobroId tiene.
            // Como no hay un método 'ObtenerPorCodigo' directo expuesto en el servicio, 
            // podemos buscarlo de la lista de recientes o consultar tu base directamente.
            var listaRecientes = _ticketService.ListarTicketsRecientes();
            var ticketBase = listaRecientes.Find(t => t.CodigoUnico == codigoTicket.Trim() && t.Estado == "Activo");

            if (ticketBase == null)
            {
                ViewBag.Error = "El ticket no existe o ya ha sido cobrado.";
                return View("Buscar");
            }

            // Buscamos la tarifa asociada para obtener el precio y el nombre (si es por hora o día)
            var tarifa = _tarifaService.ObtenerTodas().Find(t => t.Id == ticketBase.TipoCobroId);
            
            decimal precioTarifa = tarifa != null ? tarifa.CantidadCobro : 10.00m;
            string nombreTarifa = tarifa != null ? tarifa.NombreTipo : "Hora";

            // Llamamos a TU método exacto de lógica de negocio para calcular el monto
            Ticket? ticketCalculado = _ticketService.CalcularMontoTicket(codigoTicket, precioTarifa, nombreTarifa);

            if (ticketCalculado == null)
            {
                ViewBag.Error = "No se pudo realizar el cálculo del ticket.";
                return View("Buscar");
            }

            // Calculamos visualmente el tiempo transcurrido para mostrárselo al usuario en la pantalla
            var momentoEntrada = ticketCalculado.FechaEntrada.Add(ticketCalculado.HoraEntrada);
            TimeSpan tiempoTranscurrido = DateTime.Now - momentoEntrada;

            // Pasamos los datos calculados a la vista mediante ViewBag
            ViewBag.Ticket = ticketCalculado;
            ViewBag.TiempoExacto = $"{ (int)tiempoTranscurrido.TotalHours }h { tiempoTranscurrido.Minutes }m";
            ViewBag.NombreTarifa = nombreTarifa;
            ViewBag.PrecioTarifa = precioTarifa;

            // Retorna la vista que confirmará el cobro en pantalla
            return View("ConfirmarCobro");
        }

        // 3. PROCESA Y CONFIRMA EL PAGO (POST: /Cobro/RegistrarPago)
        [HttpPost]
        public IActionResult RegistrarPago(string codigoUnico, decimal montoCobrado)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            // Llamamos a TU método exacto ProcesarPagoTicket
            bool exito = _ticketService.ProcesarPagoTicket(codigoUnico, montoCobrado);

            if (exito)
            {
                // Si el pago se registra correctamente, vuelve al inicio
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "No se pudo registrar el pago en la base de datos. Intente nuevamente.";
            return RedirectToAction("Buscar");
        }
    }
}