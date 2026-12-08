using System;
namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 3: AuthService.CheckPermissions() (высокая CC для рефакторинга)
    public class AuthPermissionsService
    {
        public bool CheckPermissions(string role, string resource, string action, bool isBlocked, bool isWeekend, int hour)
        {
            if (isBlocked) return false;
            if (role == "Admin") return true;
            if (role == "Manager")
            {
                if (resource == "Orders" && (action == "Read" || action == "Write" || action == "Delete")) return true;
                if (resource == "Reports" && action == "Read") return true;
                if (resource == "Users" && action == "Read" && !isWeekend) return true;
            }
            else if (role == "Cashier")
            {
                if (resource == "Orders" && (action == "Read" || action == "Write") && hour >= 8 && hour <= 22) return true;
                if (resource == "Catalog" && action == "Read") return true;
            }
            else if (role == "Courier")
            {
                if (resource == "Delivery" && (action == "Read" || action == "Update")) return true;
            }
            return false;
        }
    }
}
