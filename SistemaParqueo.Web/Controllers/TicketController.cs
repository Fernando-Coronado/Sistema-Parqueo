using Microsoft.AspNetCore.Mvc;
using SistemaParqueo.DAL.Repositories;
using SistemaParqueo.DAL.Models;

namespace SistemaParqueo.Web.Controllers;

public class TicketController : Controller
{
    private readonly TicketRepository _ticketRepository;

    // El sistema inyecta el repositorio automáticamente gracias a la arquitectura por capas
    public TicketController(TicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    // ==========================================
    // SECCIÓN: GENERAR TICKET (ENTRADA)
    // ==========================================

    [HttpGet]
    public IActionResult Generar()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Generar(string placa, int tipoVehiculoId)
    {
        if (string.IsNullOrEmpty(placa))
        {
            TempData["Error"] = "La placa es obligatoria.";
            return View();
        }

        // 1. Creamos un código único aleatorio de 6 dígitos para el ticket (Ej: A4F92B)
        string codigoGenerado = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();

        // 2. Armamos el objeto Ticket con los datos actuales
        var nuevoTicket = new Ticket
        {
            CodigoUnico = codigoGenerado,
            PlacaVehiculo = placa.ToUpper(),
            FechaEntrada = DateTime.Today,
            HoraEntrada = DateTime.Now.TimeOfDay,
            TipoVehiculoId = tipoVehiculoId,
            TipoCobroId = 1 // 1 = Tarifa Estándar por hora
        };

        // 3. Lo guardamos en la base de datos usando tu repositorio
        bool exito = _ticketRepository.RegistrarEntrada(nuevoTicket);

        if (exito)
        {
            TempData["Success"] = $"¡Ticket Generado con Éxito! CÓDIGO: {codigoGenerado}";
            return RedirectToAction("Generar");
        }
        else
        {
            TempData["Error"] = "No se pudo registrar la entrada en la base de datos.";
            return View();
        }
    }

    // ==========================================
    // SECCIÓN: COBRAR TICKET (SALIDA)
    // ==========================================

    [HttpGet]
    public IActionResult Cobrar(string? codigo)
    {
        // Si no han buscado ningún código, mandamos la pantalla limpia
        if (string.IsNullOrEmpty(codigo))
        {
            return View();
        }

        // Buscamos el ticket activo usando tu repositorio
        var ticket = _ticketRepository.ObtenerActivoPorCodigo(codigo.ToUpper());

        if (ticket == null)
        {
            TempData["Error"] = "No se encontró ningún ticket ACTIVO con ese código.";
            return View();
        }

        // --- CÁLCULO DE TARIFA ---
        // Combinamos la fecha y hora de entrada para saber el momento exacto de ingreso
        DateTime momentoEntrada = ticket.FechaEntrada.Date.Add(ticket.HoraEntrada);
        DateTime momentoSalida = DateTime.Now;

        // Calculamos la diferencia de tiempo
        TimeSpan tiempoTranscurrido = momentoSalida - momentoEntrada;
        
        // Convertimos a horas (si estuvo 15 minutos, cobramos 1 hora completa usando Math.Ceiling)
        double horasCobrar = Math.Ceiling(tiempoTranscurrido.TotalHours);
        if (horasCobrar <= 0) horasCobrar = 1; // Mínimo cobrar 1 hora

        // Definimos la tarifa por hora dependiendo del tipo de vehículo
        decimal tarifaPorHora = ticket.TipoVehiculoId == 2 ? 5.00m : 10.00m; // Ejemplo: Moto Q5, Carro Q10
        decimal montoTotal = (decimal)horasCobrar * tarifaPorHora;

        // Pasamos los datos calculados a la pantalla usando ViewBag
        ViewBag.TicketEncontrado = ticket;
        ViewBag.MontoTotal = montoTotal;
        ViewBag.Horas = horasCobrar;

        return View();
    }

    [HttpPost]
    public IActionResult ProcesarPago(string codigoTicket, decimal montoCobrar)
    {
        // Procesamos la salida y el pago usando tu repositorio
        bool exito = _ticketRepository.RegistrarSalidaYPago(codigoTicket, montoCobrar);

        if (exito)
        {
            TempData["Success"] = $"¡Cobro procesado con éxito! Salida registrada.";
        }
        else
        {
            TempData["Error"] = "Ocurrió un error al registrar el pago.";
        }

        return RedirectToAction("Cobrar");
    }
}