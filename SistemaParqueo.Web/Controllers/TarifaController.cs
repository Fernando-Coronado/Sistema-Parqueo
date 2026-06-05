using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SistemaParqueo.DAL.Repositories;
using SistemaParqueo.DAL.Models; // Asegúrate de usar tus modelos reales

namespace SistemaParqueo.Web.Controllers
{
    public class TarifaController : Controller
    {
        private readonly TarifaRepository _repo;

        // El constructor lee tu conexión real a Clever Cloud configurada en appsettings.json
        public TarifaController(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            _repo = new TarifaRepository(connectionString);
        }

        // 1. Mostrar la vista con los datos reales de MySQL
        public IActionResult Index()
        {
            var tarifasReales = _repo.ObtenerTodas();
            return View(tarifasReales);
        }

        // 2. Guardar el nuevo vehículo o precio directamente en la BD
        [HttpPost]
        public IActionResult Guardar(TipoCobroModel modelo)
        {
            if (string.IsNullOrEmpty(modelo.NombreTipo) || modelo.CantidadCobro <= 0)
            {
                TempData["Error"] = "Datos inválidos. Comprueba los campos.";
                return RedirectToAction("Index");
            }

            bool exito = _repo.Guardar(modelo);

            if (exito)
                TempData["Exito"] = "¡Base de datos de Clever Cloud actualizada con éxito!";
            else
                TempData["Error"] = "No se pudieron guardar los cambios en la base de datos.";

            return RedirectToAction("Index");
        }

        // 3. Modificar el estado en la BD
        public IActionResult CambiarEstado(int id)
        {
            // Buscamos el estado actual para invertirlo
            var lista = _repo.ObtenerTodas();
            var tarifa = lista.Find(t => t.Id == id);
            
            if (tarifa != null)
            {
                int nuevoEstado = tarifa.Estado ? 0 : 1;
                _repo.CambiarEstado(id, nuevoEstado);
                TempData["Exito"] = "Estado actualizado en la base de datos.";
            }

            return RedirectToAction("Index");
        }
    }
}