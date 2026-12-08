using System;
namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 15: AuditAnalyzer.DetectAnomalies()
    public class AuditAnalyzer
    {
        public string DetectAnomalies(int failedLogins, decimal refundAmount, bool offHours, bool newIp, string role)
        {
            if (failedLogins >= 10) return "ALERT_BRUTEFORCE";
            if (failedLogins >= 5 && newIp) return "ALERT_SUSPICIOUS_LOGIN";
            if (refundAmount > 50000m && role != "Admin") return "ALERT_LARGE_REFUND";
            if (refundAmount > 10000m && offHours) return "WARN_OFFHOURS_REFUND";
            if (offHours && newIp && role == "Admin") return "ALERT_ADMIN_NIGHT_IP";
            if (newIp) return "INFO_NEW_IP";
            return "NORMAL";
        }
    }
}
