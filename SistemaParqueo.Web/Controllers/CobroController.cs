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

        // inyectando servicio de la capa BLL
        public CobroController(TicketService ticketService, TarifaService tarifaService)
        {
            _ticketService = ticketService;
            _tarifaService = tarifaService;
        }

        // mostrando formulario busqueda
        [HttpGet]
        public IActionResult Buscar()
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");
            return View();
        }

        // busca el ticket y hace el calculo monetario
        [HttpPost]
        public IActionResult Calcular(string codigoTicket)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            if (string.IsNullOrWhiteSpace(codigoTicket))
            {
                ViewBag.Error = "Por favor, ingrese un código de ticket válido.";
                return View("Buscar");
            }

            
            var listaRecientes = _ticketService.ListarTicketsRecientes();
            var ticketBase = listaRecientes.Find(t => t.CodigoUnico == codigoTicket.Trim() && t.Estado == "Activo");

            if (ticketBase == null)
            {
                ViewBag.Error = "El ticket no existe o ya ha sido cobrado.";
                return View("Buscar");
            }

            //buscando la tarifa correcta
            var tarifa = _tarifaService.ObtenerTodas().Find(t => t.Id == ticketBase.TipoCobroId);
            
            decimal precioTarifa = tarifa != null ? tarifa.CantidadCobro : 10.00m;
            string nombreTarifa = tarifa != null ? tarifa.NombreTipo : "Hora";

            //calculando el precio
            Ticket? ticketCalculado = _ticketService.CalcularMontoTicket(codigoTicket, precioTarifa, nombreTarifa);

            if (ticketCalculado == null)
            {
                ViewBag.Error = "No se pudo realizar el cálculo del ticket.";
                return View("Buscar");
            }

            // Calculamos el tiempo del vehiculo
            var momentoEntrada = ticketCalculado.FechaEntrada.Add(ticketCalculado.HoraEntrada);
            TimeSpan tiempoTranscurrido = DateTime.Now - momentoEntrada;

            //pasando los datos
            ViewBag.Ticket = ticketCalculado;
            ViewBag.TiempoExacto = $"{ (int)tiempoTranscurrido.TotalHours }h { tiempoTranscurrido.Minutes }m";
            ViewBag.NombreTarifa = nombreTarifa;
            ViewBag.PrecioTarifa = precioTarifa;

            
            return View("ConfirmarCobro");
        }

        // confirmamos y procesamos el pago
        [HttpPost]
        public IActionResult RegistrarPago(string codigoUnico, decimal montoCobrado)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            bool exito = _ticketService.ProcesarPagoTicket(codigoUnico, montoCobrado);

            if (exito)
            {
                // retornamos al inicio
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "No se pudo registrar el pago en la base de datos. Intente nuevamente.";
            return RedirectToAction("Buscar");
        }
    }
}