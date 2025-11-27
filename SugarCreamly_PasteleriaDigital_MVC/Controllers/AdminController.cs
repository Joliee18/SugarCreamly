using Microsoft.AspNetCore.Mvc;
using SugarCreamly.Domain.Interfaces;

namespace SugarCreamly_PasteleriaDigital_MVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly INotificationService _notificationService;

        public AdminController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public IActionResult Index() => View();

        public async Task<IActionResult> NotificationsLog()
        {
            var logs = await _notificationService.GetSentNotificationsAsync();
            return View(logs);
        }

        public IActionResult SystemStatus() => View();
    }
}
