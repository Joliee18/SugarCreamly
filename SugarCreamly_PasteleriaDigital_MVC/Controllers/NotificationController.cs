using Microsoft.AspNetCore.Mvc;
using SugarCreamly.Domain.Interfaces;

namespace SugarCreamly.Web.Controllers
{
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        // GET: Vista para enviar correo manualmente
        [HttpGet]
        public IActionResult SendEmail()
        {
            return View();
        }

        // POST: Enviar correo
        [HttpPost]
        public async Task<IActionResult> SendEmail(string toEmail, string subject, string message)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                ViewBag.Error = "El correo destino es obligatorio.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                ViewBag.Error = "Debes escribir un mensaje.";
                return View();
            }

            try
            {
                await _notificationService.SendEmailAsync(toEmail, subject, message);

                ViewBag.Success = "Correo enviado correctamente.";
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al enviar correo: " + ex.Message;
            }

            return View();
        }
    }
}
