using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly_PasteleriaDigital_MVC.Validation;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SugarCreamly_PasteleriaDigital_MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly INotificationService _notificationService;
        private const string JwtCookieName = "jwt";

        public AccountController(IUserService userService, INotificationService notificationService)
        {
            _userService = userService;
            _notificationService = notificationService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            // Server-side validation (anti-XSS + format)
            email = FormValidator.SanitizeInput(email);
            password = FormValidator.SanitizeInput(password);

            var loginErrors = FormValidator.ValidateLogin(email, password);
            foreach (var error in loginErrors)
            {
                ModelState.AddModelError("", error);
            }
            if (!ModelState.IsValid)
                return View();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Todos los campos son obligatorios.");
                return View();
            }

            var loginResult = await _userService.LoginAsync(email, password);
            if (loginResult == null)
            {
                ModelState.AddModelError("", "Correo o contrasena incorrectos.");
                return View();
            }

            // Save JWT in HttpOnly cookie
            Response.Cookies.Append(JwtCookieName, loginResult.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                MaxAge = TimeSpan.FromMinutes(60)
            });

            // Create cookie authentication claims for MVC
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, loginResult.Username),
                new Claim(ClaimTypes.Role, loginResult.Role),
                new Claim(ClaimTypes.Email, loginResult.Email)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties { IsPersistent = true };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            try
            {
                await _notificationService.SendEmailAsync(
                    loginResult.Email,
                    "Bienvenido a SugarCreamly Pasteleria Digital",
                    $"<h2 style='color: #d946ef;'>¡Hola {loginResult.Username}!</h2><p>Tu sesion ha iniciado correctamente en <strong>SugarCreamly Pasteleria Digital</strong>.</p><p>Si tu no realizaste esta accion, contacta a soporte inmediatamente.</p><br/><p style='color: #94a3b8;'>Este es un correo automatico, por favor no responder.</p>");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EMAIL LOGIN ERROR] No se pudo enviar correo de inicio de sesion: {ex.Message}");
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string username, string email, string password, string role)
        {
            // Server-side validation (anti-XSS + format)
            username = FormValidator.SanitizeInput(username);
            email = FormValidator.SanitizeInput(email);
            password = FormValidator.SanitizeInput(password);

            var registerErrors = FormValidator.ValidateRegister(username, email, password);
            foreach (var error in registerErrors)
            {
                ModelState.AddModelError("", error);
            }
            if (!ModelState.IsValid)
                return View();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Todos los campos son obligatorios.");
                return View();
            }

            var registerResult = await _userService.RegisterAsync(username, email, password, role);
            if (registerResult == null)
            {
                ModelState.AddModelError("", "El correo electronico ya esta registrado o el registro fallo.");
                return View();
            }

            // Save JWT in HttpOnly cookie
            Response.Cookies.Append(JwtCookieName, registerResult.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                MaxAge = TimeSpan.FromMinutes(60)
            });

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, registerResult.Username),
                new Claim(ClaimTypes.Role, registerResult.Role),
                new Claim(ClaimTypes.Email, registerResult.Email)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            try
            {
                await _notificationService.SendEmailAsync(
                    registerResult.Email,
                    "¡Bienvenido a SugarCreamly Pasteleria Digital! 🎂",
                    $"<div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #eee; border-radius: 10px;'>" +
                    $"<h2 style='color: #d946ef;'>¡Bienvenido {registerResult.Username}!</h2>" +
                    $"<p>Tu cuenta ha sido creada exitosamente en <strong>SugarCreamly Pasteleria Digital</strong>.</p>" +
                    $"<hr style='border: none; border-top: 1px solid #eee;'/>" +
                    $"<h3 style='color: #475569;'>¿Que puedes hacer ahora?</h3>" +
                    $"<ul>" +
                    $"<li>Explorar nuestro catalogo de pasteles, cupcakes y galletas</li>" +
                    $"<li>Personalizar tu propio pastel con ingredientes a tu gusto</li>" +
                    $"<li>Realizar pedidos y recibirlos en la comodidad de tu hogar</li>" +
                    $"</ul>" +
                    $"<p style='font-size: 0.85em; color: #94a3b8;'>Este es un correo automatico, por favor no responder.</p>" +
                    $"</div>");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EMAIL REGISTER ERROR] No se pudo enviar correo de bienvenida: {ex.Message}");
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            Response.Cookies.Delete(JwtCookieName);
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
