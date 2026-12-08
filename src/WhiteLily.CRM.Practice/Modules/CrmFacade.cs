using System;
namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 14: Facade (7 типов)
    public class StockSubsystem { public bool Reserve(int id) => id > 0; }
    public class PaymentSubsystem { public bool Charge(decimal sum) => sum > 0; }
    public class CourierSubsystem { public void Dispatch(string addr) => Console.WriteLine("Курьер: " + addr); }
    public class SmsSubsystem { public void Notify(string phone) => Console.WriteLine("SMS: " + phone); }
    public class AuditSubsystem { public void Log(string msg) => Console.WriteLine("LOG: " + msg); }
    public class OrderDto { public int ItemId { get; set; } public decimal Sum { get; set; } public string Address { get; set; } public string Phone { get; set; } }
    public class CrmFacade
    {
        private readonly StockSubsystem _s = new StockSubsystem();
        private readonly PaymentSubsystem _p = new PaymentSubsystem();
        private readonly CourierSubsystem _c = new CourierSubsystem();
        private readonly SmsSubsystem _sms = new SmsSubsystem();
        private readonly AuditSubsystem _a = new AuditSubsystem();
        public bool place_order(OrderDto dto) { if (!_s.Reserve(dto.ItemId) || !_p.Charge(dto.Sum)) return false; _c.Dispatch(dto.Address); _sms.Notify(dto.Phone); _a.Log("OK"); return true; }
    }
}
