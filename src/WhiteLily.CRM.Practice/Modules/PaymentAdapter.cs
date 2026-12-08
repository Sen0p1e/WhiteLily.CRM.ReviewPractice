using System;
namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 7: Adapter (5 типов)
    public class PaymentRequest { public decimal Amount { get; set; } public string CardMask { get; set; } }
    public interface iPaymentGateway { bool pay_order(PaymentRequest req); }
    public class LegacyBankSdk { public int send_rubles(double sum, string card) => sum > 0 ? 200 : 400; }
    public class PaymentAdapter : iPaymentGateway
    {
        private readonly LegacyBankSdk _sdk = new LegacyBankSdk();
        public bool pay_order(PaymentRequest req) => _sdk.send_rubles((double)req.Amount, req.CardMask) == 200;
    }
    public class CheckoutProcessor { private readonly iPaymentGateway _gw; public CheckoutProcessor(iPaymentGateway gw) { _gw = gw; } public bool Process(PaymentRequest r) => _gw.pay_order(r); }
}
