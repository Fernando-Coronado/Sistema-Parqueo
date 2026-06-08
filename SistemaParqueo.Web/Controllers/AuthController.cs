using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using SistemaParqueo.BLL.Services; 

namespace SistemaParqueo.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly AuthService _authService;

        
        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        // GET para mostrar el login
[HttpGet]
public IActionResult Login()
{
    //obligando a que se muestre el login 
    return View();
}

        // procesando los datos del login
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            // haciendo la validacion con SHA-256
            if (_authService.ValidarLogin(username, password))
            {
                // creando credenciales de usuario correcto
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, "Operador") 
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // guardando la sesión en el navegador
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                // inicio de sistema
                return RedirectToAction("Index", "Home");
            }

            
            ViewBag.Error = "Usuario o contraseña incorrectos, o usuario inactivo.";
            return View();
        }

        // metodo para cerrar la sesion del usuario
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            // Destruimos la cookie de sesión
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }
    }
}