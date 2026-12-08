using System;

namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 4: Паттерн Strategy (7 типов) + алгоритмическая ошибка для отладчика (ПЗ №5)
    public interface IDiscountStrategy
    {
        decimal Apply(decimal amount);
    }

    public class NoDiscountStrategy : IDiscountStrategy
    {
        public decimal Apply(decimal amount) => amount;
    }

    public class RegularDiscountStrategy : IDiscountStrategy
    {
        public decimal Apply(decimal amount) => amount > 2000m ? amount * 0.95m : amount;
    }

    public class VipDiscountStrategy : IDiscountStrategy
    {
        public decimal Apply(decimal amount) => amount * 0.88m;
    }

    public class HolidayDiscountStrategy : IDiscountStrategy
    {
        public decimal Apply(decimal amount) => amount * 0.90m;
    }

    public class ReceiptSummary
    {
        public decimal Subtotal { get; set; }
        public decimal FinalTotal { get; set; }
    }

    public class BillingCalculator
    {
        private IDiscountStrategy _strategy;

        public BillingCalculator(IDiscountStrategy strategy)
        {
            _strategy = strategy;
        }

        public void SetStrategy(IDiscountStrategy strategy) => _strategy = strategy;

        // Учитываем все элементы массива при расчёте суммы.
        public decimal CalculateBatchTotal(decimal[] itemPrices)
        {
            decimal sum = 0m;
            for (int i = 0; i < itemPrices.Length; i++)
            {
                sum += itemPrices[i];
            }
            return _strategy.Apply(sum);
        }
    }
}
