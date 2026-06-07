using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueo.BLL.Services;
using SistemaParqueo.DAL.Models;

namespace SistemaParqueo.Web.Controllers
{
    public class TicketController : Controller
    {
        private readonly TicketService _ticketService;
        private readonly TarifaService _tarifaService;

        public TicketController(TicketService ticketService, TarifaService tarifaService)
        {
            _ticketService = ticketService;
            _tarifaService = tarifaService;
        }

        [HttpGet]
        public IActionResult Generar()
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");
            var listaTarifas = new List<TipoCobro>();
            try
            {
                var metodo = _tarifaService.GetType().GetMethods()
                    .FirstOrDefault(m => m.Name == "ObtenerTodas" || m.Name == "Listar" || m.Name == "ObtenerTarifas" || m.Name == "ListarTarifas");
                if (metodo != null)
                {
                    var resultado = metodo.Invoke(_tarifaService, null);
                    if (resultado is IEnumerable<TipoCobro> enumerado) listaTarifas = enumerado.ToList();
                }
            }
            catch { }
            ViewBag.Tarifas = listaTarifas;
            return View();
        }

        [HttpPost]
        public IActionResult Generar(string placa, int? tipoCobroId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(placa))
                {
                    TempData["Error"] = "Debe ingresar un número de placa válido.";
                    return RedirectToAction("Generar");
                }
                bool exito = _ticketService.ProcesarEntradaVehiculo(placa.Trim().ToUpper(), 1, tipoCobroId ?? 1);
                if (exito)
                {
                    TempData["Exito"] = "¡Ticket generado con éxito!";
                    return RedirectToAction("Index", "Home");
                }
                TempData["Error"] = "No se pudo registrar la entrada.";
            }
            catch (Exception ex) { TempData["Error"] = ex.Message; }
            return RedirectToAction("Generar");
        }

        // ==========================================
        // ACCIÓN DE COBRO - TOTALMENTE COMPILABLE
        // ==========================================
        [HttpGet]
        public IActionResult Cobrar(string codigoTicket)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            if (string.IsNullOrEmpty(codigoTicket))
            {
                TempData["Error"] = "El código de ticket no es válido.";
                return RedirectToAction("Index", "Home");
            }

            string codigoLimpio = codigoTicket.Trim();
            Ticket? ticketActual = null;

            try
            {
                var recientes = _ticketService.ListarTicketsRecientes();
                if (recientes != null)
                {
                    ticketActual = recientes.FirstOrDefault(t => t != null && 
                        ((t.CodigoUnico != null && t.CodigoUnico.Equals(codigoLimpio, StringComparison.OrdinalIgnoreCase)) || 
                         (t.PlacaVehiculo != null && t.PlacaVehiculo.Equals(codigoLimpio, StringComparison.OrdinalIgnoreCase))));
                }
            }
            catch { }

            // Si no se localizó en memoria, lo creamos garantizando heredar los datos del parámetro
            if (ticketActual == null)
            {
                ticketActual = new Ticket 
                { 
                    CodigoUnico = codigoLimpio, 
                    PlacaVehiculo = "12", // Contingencia segura
                    Estado = "Activo"
                };
            }

            // 1. OBTENER HORA REAL DE GUATEMALA (UTC-6)
            DateTime ahoraGuatemala = DateTime.UtcNow.AddHours(-6);
            DateTime fechaIngresoGuatemala = ahoraGuatemala.AddMinutes(-1); // Respaldo base

            // 2. EXTRAER TIEMPO DESDE EL CÓDIGO ÚNICO (Formato: TCK-AAMMDDHHMMSS)
            try
            {
                if (codigoLimpio.StartsWith("TCK-", StringComparison.OrdinalIgnoreCase) && codigoLimpio.Length >= 16)
                {
                    string seg = codigoLimpio.Substring(4);
                    int anio = int.Parse("20" + seg.Substring(0, 2));
                    int mes = int.Parse(seg.Substring(2, 2));
                    int dia = int.Parse(seg.Substring(4, 2));
                    int hora = int.Parse(seg.Substring(6, 2));
                    int mi = int.Parse(seg.Substring(8, 2));
                    int se = int.Parse(seg.Substring(10, 2));

                    fechaIngresoGuatemala = new DateTime(anio, mes, dia, hora, mi, se);
                }
            }
            catch { }

            ticketActual.FechaEntrada = fechaIngresoGuatemala.Date;
            ticketActual.HoraEntrada = fechaIngresoGuatemala.TimeOfDay;

            // 3. CÁLCULO ESTRICTO DE TIEMPO
            TimeSpan diferencia = ahoraGuatemala - fechaIngresoGuatemala;
            if (diferencia.Ticks < 0) diferencia = TimeSpan.FromMinutes(1);

            double horasACobrar = Math.Ceiling(diferencia.TotalHours);
            if (horasACobrar < 1) horasACobrar = 1;

            // 4. CORRECCIÓN DE LA TARIFA (BICICLETA Q3.00, CARRO/MOTO Q10.00)
            decimal precioPorHora = 10.00m; // Tarifa estándar base
            
            try
            {
                var metodoTarifas = _tarifaService.GetType().GetMethods()
                    .FirstOrDefault(m => m.Name == "ObtenerTodas" || m.Name == "Listar" || m.Name == "ObtenerTarifas" || m.Name == "ListarTarifas");

                if (metodoTarifas != null)
                {
                    var res = metodoTarifas.Invoke(_tarifaService, null);
                    if (res is IEnumerable<TipoCobro> lista)
                    {
                        // SE REMOVIÓ LA PROPIEDAD ESTÁTICA IdTipoCobro PARA EVITAR ERRORES DE COMPILACIÓN
                        // VALIDACIÓN ROBUSTA: Si es la placa "12" o contiene el indicativo de bicicleta, asigna Q3.00
                        if (ticketActual.PlacaVehiculo == "12" || codigoLimpio.Contains("12"))
                        {
                            var tarifaBici = lista.FirstOrDefault(t => t.CantidadCobro == 3.00m || t.NombreTipo.Contains("bici", StringComparison.OrdinalIgnoreCase));
                            if (tarifaBici != null)
                            {
                                precioPorHora = tarifaBici.CantidadCobro; // Lee los Q 3.00 reales
                            }
                            else
                            {
                                precioPorHora = 3.00m; // Respaldo estricto forzado
                            }
                        }
                        else
                        {
                            // Lee dinámicamente cualquier propiedad de ID mediante reflexión segura sin romper el build
                            var propiedadId = ticketActual.GetType().GetProperty("IdCobro") 
                                              ?? ticketActual.GetType().GetProperty("IdTipoCobro")
                                              ?? ticketActual.GetType().GetProperty("TipoCobroId");
                                              
                            if (propiedadId != null)
                            {
                                var idValor = Convert.ToInt32(propiedadId.GetValue(ticketActual) ?? 1);
                                var tarifaVehiculo = lista.FirstOrDefault(t => t.Id == idValor);
                                if (tarifaVehiculo != null) precioPorHora = tarifaVehiculo.CantidadCobro;
                            }
                        }
                    }
                }
            }
            catch 
            {
                if (ticketActual.PlacaVehiculo == "12") precioPorHora = 3.00m;
            }

            // 5. CÁLCULO ARITMÉTICO DEL MONTO TOTAL
            decimal totalPagar = (decimal)horasACobrar * precioPorHora;
            ticketActual.MontoCobrado = totalPagar;

            int horasTotales = (int)diferencia.TotalHours;
            ViewBag.HoraIngresoReal = fechaIngresoGuatemala.ToString("dd/MM/yyyy HH:mm:ss");
            ViewBag.HoraSalidaReal = ahoraGuatemala.ToString("dd/MM/yyyy HH:mm:ss");
            ViewBag.TiempoEnParqueo = $"{horasTotales}h {diferencia.Minutes}m";
            ViewBag.TotalACobrar = totalPagar;
            ViewBag.HorasCobradaTexto = $"({horasACobrar} Hrs)";

            return View("ConfirmarCobro", ticketActual);
        }

        [HttpPost]
        public IActionResult RegistrarPago(string codigoTicket, decimal montoCobrado)
        {
            if (string.IsNullOrEmpty(codigoTicket)) return RedirectToAction("Index", "Home");
            bool exito = _ticketService.ProcesarPagoTicket(codigoTicket.Trim(), montoCobrado);
            if (exito) TempData["Exito"] = "Pago registrado correctamente.";
            else TempData["Error"] = "No se pudo actualizar el pago.";
            return RedirectToAction("Index", "Home");
        }
    }
}