using System;

namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 4: Высокая цикломатическая сложность парсера счетов
    public class DataParser
    {
        public decimal ParseInvoiceFile(string rawLine, string delimiter, bool hasHeader, bool convertCurrency, string currencyCode)
        {
            if (string.IsNullOrEmpty(rawLine)) return 0m;
            if (hasHeader && rawLine.StartsWith("ID")) return 0m;

            string sep = delimiter == "tab" ? "	" : (delimiter == "comma" ? "," : ";");
            var parts = rawLine.Split(sep);
            if (parts.Length < 3) return -1m;

            if (!decimal.TryParse(parts[2], out decimal amount)) return -2m;
            if (amount < 0) return -3m;

            if (convertCurrency)
            {
                if (currencyCode == "USD") amount *= 92.5m;
                else if (currencyCode == "EUR") amount *= 100.2m;
                else if (currencyCode == "CNY") amount *= 12.8m;
                else if (currencyCode == "BYN") amount *= 28.4m;
                else if (currencyCode != "RUB") return -4m;
            }
            return amount;
        }
    }
}
