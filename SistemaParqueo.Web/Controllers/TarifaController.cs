using System;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueo.BLL.Services;
using SistemaParqueo.DAL.Models; 

namespace SistemaParqueo.Web.Controllers
{
    public class TarifaController : Controller
    {
        private readonly TarifaService _tarifaService;

        
        public TarifaController(TarifaService tarifaService)
        {
            _tarifaService = tarifaService;
        }

        // mostrar listado de tarifas
        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");
            
            // si no es admin volvemos al inicio
            if (!string.Equals(User.Identity.Name, "admin", StringComparison.OrdinalIgnoreCase)) 
                return RedirectToAction("Index", "Home");

            // Usamos tu método exacto ObtenerTodas()
            var tarifas = _tarifaService.ObtenerTodas();
            return View(tarifas);
        }

        //agregando nueva tarifa
        [HttpGet]
        public IActionResult Crear()
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");
            
            
            if (!string.Equals(User.Identity.Name, "admin", StringComparison.OrdinalIgnoreCase)) 
                return RedirectToAction("Index", "Home");

            return View();
        }

        
        [HttpPost]
        public IActionResult Crear(TipoCobro nuevaTarifa)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            
            if (!string.Equals(User.Identity.Name, "admin", StringComparison.OrdinalIgnoreCase)) 
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid) return View(nuevaTarifa);

            // iniciando como activo
            nuevaTarifa.Estado = "Activo"; 

            
            bool exito = _tarifaService.Guardar(nuevaTarifa);
            if (exito)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = "No se pudo registrar la nueva tarifa en la base de datos.";
            return View(nuevaTarifa);
        }

        // formulario para editar precio y nombre
        [HttpGet]
        public IActionResult Editar(int id)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            
            if (!string.Equals(User.Identity.Name, "admin", StringComparison.OrdinalIgnoreCase)) 
                return RedirectToAction("Index", "Home");

            
            var tarifa = _tarifaService.ObtenerTodas().Find(t => t.Id == id);
            if (tarifa == null)
            {
                return NotFound();
            }

            return View(tarifa);
        }

        
        [HttpPost]
        public IActionResult Editar(TipoCobro tarifaModificada)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            
            if (!string.Equals(User.Identity.Name, "admin", StringComparison.OrdinalIgnoreCase)) 
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid) return View(tarifaModificada);

            
            bool exito = _tarifaService.Guardar(tarifaModificada);
            if (exito)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = "No se pudieron guardar los cambios de la tarifa.";
            return View(tarifaModificada);
        }

        
        [HttpPost]
        public IActionResult ToggleEstado(int id)
        {
            if (User.Identity?.IsAuthenticated != true) return RedirectToAction("Login", "Auth");

            
            if (!string.Equals(User.Identity.Name, "admin", StringComparison.OrdinalIgnoreCase)) 
                return RedirectToAction("Index", "Home");

            // alternamos de activo a inactivo
            _tarifaService.CambiarEstado(id);
            return RedirectToAction("Index");
        }
    }
}