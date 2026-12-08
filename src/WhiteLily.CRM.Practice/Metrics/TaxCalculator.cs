using System;
namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 11: TaxCalculator.ComputeVat()
    public class TaxCalculator
    {
        private static readonly System.Collections.Generic.Dictionary<string, decimal> _categoryRates =
            new System.Collections.Generic.Dictionary<string, decimal>(System.StringComparer.Ordinal)
            {
                ["Medical"] = 0.10m,
                ["Kids"] = 0.10m,
                ["Food"] = 0.10m,
                ["Books"] = 0.10m,
                ["Services"] = 0.20m,
                ["Flowers"] = 0.20m,
                ["Goods"] = 0.20m
            };

        public decimal ComputeVat(decimal netAmount, string category, bool isExport, bool isUsn, int year)
        {
            return CalculateVatAmount(netAmount, category, isExport, isUsn, year);
        }

        private static decimal CalculateVatAmount(
            decimal netAmount,
            string category,
            bool isExport,
            bool isUsn,
            int year)
        {
            if (netAmount <= 0 || isExport)
            {
                return 0m;
            }

            decimal rate = isUsn ? GetUsnRate(year) : GetCategoryRate(category);
            return netAmount * rate;
        }

        private static decimal GetCategoryRate(string category)
        {
            return _categoryRates.TryGetValue(category ?? string.Empty, out decimal rate)
                ? rate
                : 0.20m;
        }

        private static decimal GetUsnRate(int year)
        {
            return year >= 2025 ? 0.05m : 0m;
        }
    }
}
