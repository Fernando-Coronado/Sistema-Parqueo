using System;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueo.BLL.Services;
using SistemaParqueo.DAL.Models; // Para usar TipoCobro

namespace SistemaParqueo.Web.Controllers
{
    public class TarifaController : Controller
    {
        private readonly TarifaService _tarifaService;

        // Inyectamos tu TarifaService de la BLL
        public TarifaController(TarifaService tarifaService)
        {
            _tarifaService = tarifaService;
        }

        // 1. VER LISTADO DE TARIFAS (GET: /Tarifa/Index)
        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");
            
            // 🔒 CANDADO: Si NO es el admin, lo rebotamos al Inicio
            if (!string.Equals(User.Identity.Name, "admin", StringComparison.OrdinalIgnoreCase)) 
                return RedirectToAction("Index", "Home");

            // Usamos tu método exacto ObtenerTodas()
            var tarifas = _tarifaService.ObtenerTodas();
            return View(tarifas);
        }

        // 2. FORMULARIO PARA AGREGAR NUEVA TARIFA (GET: /Tarifa/Crear)
        [HttpGet]
        public IActionResult Crear()
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");
            
            // 🔒 CANDADO: Si NO es el admin, lo rebotamos al Inicio
            if (!string.Equals(User.Identity.Name, "admin", StringComparison.OrdinalIgnoreCase)) 
                return RedirectToAction("Index", "Home");

            return View();
        }

        // PROCESAR LA NUEVA TARIFA (POST: /Tarifa/Crear)
        [HttpPost]
        public IActionResult Crear(TipoCobro nuevaTarifa)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            // 🔒 CANDADO: Si NO es el admin, lo rebotamos al Inicio
            if (!string.Equals(User.Identity.Name, "admin", StringComparison.OrdinalIgnoreCase)) 
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid) return View(nuevaTarifa);

            // Forzamos que al crear inicie como Activo
            nuevaTarifa.Estado = "Activo"; 

            // Usamos tu método Guardar
            bool exito = _tarifaService.Guardar(nuevaTarifa);
            if (exito)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = "No se pudo registrar la nueva tarifa en la base de datos.";
            return View(nuevaTarifa);
        }

        // 3. FORMULARIO PARA EDITAR PRECIO O NOMBRE (GET: /Tarifa/Editar/{id})
        [HttpGet]
        public IActionResult Editar(int id)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            // 🔒 CANDADO: Si NO es el admin, lo rebotamos al Inicio
            if (!string.Equals(User.Identity.Name, "admin", StringComparison.OrdinalIgnoreCase)) 
                return RedirectToAction("Index", "Home");

            // Buscamos la tarifa específica filtrando tu lista de ObtenerTodas()
            var tarifa = _tarifaService.ObtenerTodas().Find(t => t.Id == id);
            if (tarifa == null)
            {
                return NotFound();
            }

            return View(tarifa);
        }

        // PROCESAR EDICIÓN (POST: /Tarifa/Editar)
        [HttpPost]
        public IActionResult Editar(TipoCobro tarifaModificada)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            // 🔒 CANDADO: Si NO es el admin, lo rebotamos al Inicio
            if (!string.Equals(User.Identity.Name, "admin", StringComparison.OrdinalIgnoreCase)) 
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid) return View(tarifaModificada);

            // Reutilizamos tu método Guardar (el cual actualizará los datos al detectar el ID existente)
            bool exito = _tarifaService.Guardar(tarifaModificada);
            if (exito)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = "No se pudieron guardar los cambios de la tarifa.";
            return View(tarifaModificada);
        }

        // 4. CAMBIAR ESTADO / ELIMINACIÓN LÓGICA (POST: /Tarifa/ToggleEstado/{id})
        [HttpPost]
        public IActionResult ToggleEstado(int id)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            // 🔒 CANDADO: Si NO es el admin, lo rebotamos al Inicio
            if (!string.Equals(User.Identity.Name, "admin", StringComparison.OrdinalIgnoreCase)) 
                return RedirectToAction("Index", "Home");

            // Usamos tu método CambiarEstado para alternar entre Activo/Inactivo de forma segura
            _tarifaService.CambiarEstado(id);
            return RedirectToAction("Index");
        }
    }
}