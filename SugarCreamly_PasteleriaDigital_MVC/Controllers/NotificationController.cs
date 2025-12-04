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

        // POST: Enviar notificación
        [HttpPost]
        public async Task<IActionResult> SendEmail(string Destino, string TituloMensaje, string Mensaje, string Canal)
        {
            if (string.IsNullOrWhiteSpace(Destino))
            {
                ViewBag.Error = "El correo destino es obligatorio.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(TituloMensaje))
            {
                ViewBag.Error = "El título es obligatorio.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(Mensaje))
            {
                ViewBag.Error = "Debes escribir un mensaje.";
                return View();
            }

            try
            {
                switch (Canal)
                {
                    case "Email":
                        await _notificationService.SendEmailAsync(Destino, TituloMensaje, Mensaje);
                        break;

                    default:
                        ViewBag.Error = "Canal no soportado.";
                        return View();
                }

                ViewBag.Success = $"Notificación enviada correctamente por {Canal}.";

                // Limpia formulario enviando un objeto vacío
                ModelState.Clear();
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al enviar notificación: " + ex.Message;
                return View();
            }
        }
    }
}
