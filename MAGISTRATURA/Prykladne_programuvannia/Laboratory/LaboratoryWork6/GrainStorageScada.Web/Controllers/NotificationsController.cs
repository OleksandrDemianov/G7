using GrainStorageScada.Web.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GrainStorageScada.Web.Controllers
{
    [Authorize(Policy = "CanConfigure")]
    public class NotificationsController : Controller
    {
        private readonly NotificationService _notifications;

        public NotificationsController(
            NotificationService notifications)
        {
            _notifications = notifications;
        }

        public IActionResult Index()
        {
            return View(_notifications.Channels);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Test()
        {
            string text =
                "Тестове повідомлення SCADA зерносховища. Надіслав: "
                + User.Identity?.Name;

            int configured = _notifications.Channels
                .Count(channel => channel.IsConfigured);

            int delivered = await _notifications.SendAsync(text);

            TempData["Message"] =
                "Доставлено через " + delivered
                + " з " + configured
                + " налаштованих каналів.";

            return RedirectToAction("Index");
        }
    }
}
