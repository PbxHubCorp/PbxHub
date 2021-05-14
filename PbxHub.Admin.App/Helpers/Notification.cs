using System;

namespace PbxHub.Admin.App.Helpers
{
    public enum NotificationType
    {
        Success,
        Warning,
        Error
    }

    public class Notification
    {
        public string Message { get; set; }
        public DateTime NotifyTime { get; set; }
        public NotificationType Type { get; set; }
    }
}
