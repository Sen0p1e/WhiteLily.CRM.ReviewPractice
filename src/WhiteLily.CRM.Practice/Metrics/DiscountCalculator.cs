using System;

namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 6: Перегруженный расчёт скидок
    public class DiscountCalculator
    {
        public decimal ComputeTotal(decimal amount, string clientTier, int orderCount, bool isHoliday, bool isFirstOrder, string promo)
        {
            decimal discount = 0m;
            if (amount > 10000m) discount += 0.12m;
            else if (amount > 5000m) discount += 0.10m;
            else if (amount >= 2000m) discount += 0.05m;

            if (clientTier == "VIP") discount += 0.05m;
            else if (clientTier == "Gold") discount += 0.03m;
            else if (clientTier == "Silver") discount += 0.01m;

            if (orderCount > 20) discount += 0.03m;
            else if (orderCount > 5) discount += 0.01m;

            if (isHoliday) discount += 0.02m;
            if (isFirstOrder && amount >= 1500m) discount += 0.05m;

            if (promo == "WINTER2026") discount += 0.03m;
            else if (promo == "FLOWERS5") discount += 0.05m;

            if (discount > 0.25m) discount = 0.25m;
            return amount * (1m - discount);
        }
    }
}
