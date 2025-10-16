using Microsoft.AspNetCore.Mvc;

namespace KeyedServicesDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NotificationController : ControllerBase
    {
       
        private readonly NotificationHandler _notificationHandler;

        public NotificationController(NotificationHandler notificationHandler)
        {
            _notificationHandler = notificationHandler;
        }

        [HttpGet(Name = "SetNotification")]
        public IActionResult Get()
        {
            _notificationHandler.NotifyAll();
            return Ok("Notifications sent successfully!");
        }
    }
}
