using System;

namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 5: Обработка платежа с высокой сложностью
    public class PaymentGateway
    {
        public string ProcessCard(string cardNumber, int expMonth, int expYear, string cvv, decimal amount, bool is3dsEnabled)
        {
            if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length != 16)
                return "ERR_CARD_LEN";
            if (expYear < DateTime.Now.Year || (expYear == DateTime.Now.Year && expMonth < DateTime.Now.Month))
                return "ERR_EXPIRED";
            if (expMonth < 1 || expMonth > 12)
                return "ERR_MONTH";
            if (string.IsNullOrWhiteSpace(cvv) || cvv.Length != 3)
                return "ERR_CVV";
            if (amount <= 0)
                return "ERR_AMOUNT";
            if (amount > 100000 && !is3dsEnabled)
                return "ERR_3DS_REQUIRED";

            if (cardNumber.StartsWith("2200")) return "MIR_OK";
            else if (cardNumber.StartsWith("4")) return "VISA_OK";
            else if (cardNumber.StartsWith("5")) return "MC_OK";
            else return "ERR_UNKNOWN_SYSTEM";
        }
    }
}
