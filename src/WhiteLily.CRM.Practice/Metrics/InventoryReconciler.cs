using System;
namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 8: InventoryService.ReconcileStock()
    public class InventoryReconciler
    {
        public string ReconcileStock(int expected, int actual, bool isPerishable, int daysInStock, decimal unitPrice)
        {
            if (expected < 0 || actual < 0) return "ERR_NEGATIVE";
            int diff = actual - expected;
            if (diff == 0) return isPerishable && daysInStock > 5 ? "WARN_EXPIRING" : "OK";
            if (diff < 0)
            {
                decimal loss = Math.Abs(diff) * unitPrice;
                if (loss > 10000m) return "CRITICAL_SHORTAGE";
                else if (loss > 2000m) return "MAJOR_SHORTAGE";
                else return "MINOR_SHORTAGE";
            }
            else
            {
                if (diff > 50) return "AUDIT_SURPLUS";
                else if (diff > 10) return "CHECK_RECEIPTS";
                else return "MINOR_SURPLUS";
            }
        }
    }
}
