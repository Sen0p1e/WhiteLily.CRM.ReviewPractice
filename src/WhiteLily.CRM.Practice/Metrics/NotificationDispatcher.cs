using System;
namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 10: NotificationDispatcher.SendAll()
    public class NotificationDispatcher
    {
        public string SendAll(string channel, string recipient, string text, bool isUrgent, bool quietHours, int retryCount)
        {
            if (string.IsNullOrWhiteSpace(recipient) || string.IsNullOrWhiteSpace(text)) return "INVALID";
            if (quietHours && !isUrgent) return "DEFERRED";
            if (retryCount > 3) return "FAILED_LIMIT";
            if (channel == "SMS") return text.Length > 160 ? "SMS_SPLIT" : "SMS_SENT";
            else if (channel == "EMAIL") return recipient.Contains("@") ? "EMAIL_SENT" : "EMAIL_BAD";
            else if (channel == "TG") return recipient.StartsWith("@") ? "TG_SENT" : "TG_BAD";
            else if (channel == "PUSH") return "PUSH_SENT";
            return "UNKNOWN_CHANNEL";
        }
    }
}
