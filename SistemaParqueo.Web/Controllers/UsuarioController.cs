using Microsoft.AspNetCore.Mvc;
using SistemaParqueo.DAL.Repositories;
using SistemaParqueo.DAL.Models;
using System.Security.Cryptography;
using System.Text;

namespace SistemaParqueo.Web.Controllers;

public class UsuarioController : Controller
{
    private readonly UsuarioRepository _usuarioRepository;

    public UsuarioController(UsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    // LISTAR USUARIOS
    public IActionResult Index()
    {
        var usuarios = _usuarioRepository.ObtenerTodos();
        return View(usuarios);
    }

    // REGISTRAR / CREAR USUARIO
    [HttpPost]
    public IActionResult Crear(string username, string password)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            TempData["Error"] = "Campos obligatorios vacíos.";
            return RedirectToAction("Index");
        }

        // ENCRIPTACIÓN EXIGIDA POR EL PDF (SHA256)
        string passwordEncriptada = EncriptarSHA256(password);

        var nuevoUsuario = new Usuario
        {
            Username = username,
            PasswordHash = passwordEncriptada,
            Estado = 1 // 1 = Activo
        };

        bool exito = _usuarioRepository.CrearUsuario(nuevoUsuario);
        if (exito) TempData["Success"] = "Usuario creado exitosamente con contraseña encriptada.";
        else TempData["Error"] = "El nombre de usuario ya existe o hubo un error.";

        return RedirectToAction("Index");
    }

    // ELIMINAR USUARIO
    [HttpPost]
    public IActionResult Eliminar(int id)
    {
        bool exito = _usuarioRepository.EliminarUsuario(id);
        if (exito) TempData["Success"] = "Usuario removido correctamente.";
        else TempData["Error"] = "No se pudo eliminar el usuario.";

        return RedirectToAction("Index");
    }

    // HELPER DE ENCRIPTACIÓN
    private string EncriptarSHA256(string texto)
    {
        using SHA256 sha256 = SHA256.Create();
        byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));
        StringBuilder builder = new StringBuilder();
        foreach (byte b in bytes) builder.Append(b.ToString("x2"));
        return builder.ToString();
    }
}
