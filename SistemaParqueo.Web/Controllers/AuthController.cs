using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using SistemaParqueo.BLL.Services; // Para conectarse con tu AuthService

namespace SistemaParqueo.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly AuthService _authService;

        // Inyectamos el servicio que tú programaste en la BLL
        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        // 1. MUESTRA LA PANTALLA DE LOGIN (GET: /Auth/Login)
[HttpGet]
public IActionResult Login()
{
    // Borramos el "if" anterior. Ahora, quien entre aquí verá el Login sí o sí.
    return View();
}

        // 2. PROCESA LOS DATOS DEL FORMULARIO (POST: /Auth/Login)
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            // Usamos TU método de validación con SHA-256
            if (_authService.ValidarLogin(username, password))
            {
                // Si las credenciales son correctas, creamos la identidad del usuario (Cookie)
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, "Operador") // Puedes ajustar el rol si manejas varios
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // Guardamos la sesión en el navegador
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                // ¡Bienvenido! Entra al sistema
                return RedirectToAction("Index", "Home");
            }

            // Si falla, mandamos un mensaje de error a la vista de login
            ViewBag.Error = "Usuario o contraseña incorrectos, o usuario inactivo.";
            return View();
        }

        // 3. CIERRA LA SESIÓN DE FORMA SEGURA (GET: /Auth/Logout)
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            // Destruimos la cookie de sesión
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }
    }
}