using System;

namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 2: Перегруженный метод валидации заказа
    public class OrderProcessor
    {
        public string Validate(string customerName, string phone, decimal amount, int itemsCount, bool isDelivery, string address, bool isPaid, string promoCode)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                return "Имя клиента не указано";
            if (customerName.Length < 2 || customerName.Length > 100)
                return "Некорректная длина имени";
            if (string.IsNullOrWhiteSpace(phone))
                return "Телефон обязателен";
            if (!phone.StartsWith("8") && !phone.StartsWith("+7"))
                return "Неверный формат телефона";
            if (amount <= 0)
                return "Сумма должна быть больше 0";
            if (amount > 500000 && !isPaid)
                return "Крупные заказы требуют предоплаты";
            if (itemsCount <= 0 || itemsCount > 1000)
                return "Недопустимое количество позиций";
            if (isDelivery)
            {
                if (string.IsNullOrWhiteSpace(address))
                    return "Не указан адрес доставки";
                if (amount < 1000 && promoCode != "FREEDELIVERY")
                    return "Минимальная сумма доставки 1000 руб.";
            }
            if (!string.IsNullOrEmpty(promoCode))
            {
                if (promoCode != "SPRING10" && promoCode != "VIP15" && promoCode != "FREEDELIVERY")
                    return "Неизвестный промокод";
            }
            return "OK";
        }
    }
}
