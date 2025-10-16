using KeyedServicesDemo.Service;

namespace KeyedServicesDemo
{
    public class NotificationHandler
    {
        private readonly INotificationService _emailService;
        private readonly INotificationService _smsService;
        private readonly INotificationService _pushService;

        public NotificationHandler(
            [FromKeyedServices("email")] INotificationService emailService,
            [FromKeyedServices("sms")] INotificationService smsService,
            [FromKeyedServices("push")] INotificationService pushService)
        {
            _emailService = emailService;
            _smsService = smsService;
            _pushService = pushService;
        }

        public void NotifyAll()
        {
            _emailService.Send("📧 Sending Email Notification");
            _smsService.Send("📱 Sending SMS Notification");
            _pushService.Send("🔔 Sending Push Notification");
        }
    }
}
