using System;
namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 12: Chain of Responsibility (6 типов)
    public class ClientRequest { public string Phone { get; set; } public decimal Sum { get; set; } public bool HasConsent { get; set; } }
    public class ValidationResult { public bool Ok { get; set; } public string Error { get; set; } }
    public abstract class base_handler
    {
        protected base_handler _next;
        public base_handler set_next(base_handler n) { _next = n; return n; }
        public abstract ValidationResult handle(ClientRequest r);
    }
    public class PhoneHandler : base_handler { public override ValidationResult handle(ClientRequest r) => string.IsNullOrEmpty(r.Phone) ? new ValidationResult { Ok = false, Error = "Нет телефона" } : (_next?.handle(r) ?? new ValidationResult { Ok = true }); }
    public class AmountHandler : base_handler { public override ValidationResult handle(ClientRequest r) => r.Sum <= 0 ? new ValidationResult { Ok = false, Error = "Сумма <= 0" } : (_next?.handle(r) ?? new ValidationResult { Ok = true }); }
    public class ConsentHandler : base_handler { public override ValidationResult handle(ClientRequest r) => !r.HasConsent ? new ValidationResult { Ok = false, Error = "Нет согласия" } : (_next?.handle(r) ?? new ValidationResult { Ok = true }); }
}
