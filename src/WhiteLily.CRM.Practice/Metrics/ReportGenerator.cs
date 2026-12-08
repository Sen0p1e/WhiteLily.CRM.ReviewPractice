using System;
using System.Text;

namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 1: Высокая цикломатическая сложность (CC > 15) для рефакторинга
    public class ReportGenerator
    {
        public string BuildMonthly(int month, int year, string format, bool includeCancelled, bool includeVipOnly, bool groupByManager, bool addTaxSummary, string region)
        {
            var sb = new StringBuilder();
            if (year < 2020 || year > 2030)
                return "Некорректный год";
            if (month < 1 || month > 12)
                return "Некорректный месяц";

            if (format == "PDF")
            {
                sb.AppendLine("[PDF HEADER]");
                if (region == "VRN") sb.AppendLine("Регион: Воронеж");
                else if (region == "MSK") sb.AppendLine("Регион: Москва");
                else if (region == "SPB") sb.AppendLine("Регион: Санкт-Петербург");
                else sb.AppendLine("Регион: Все");
            }
            else if (format == "XLSX")
            {
                sb.AppendLine("[EXCEL SHEET]");
            }
            else if (format == "CSV")
            {
                sb.AppendLine("Id;Date;Amount;Status");
            }
            else
            {
                return "Неподдерживаемый формат";
            }

            if (includeCancelled)
            {
                if (includeVipOnly) sb.AppendLine("Фильтр: VIP + Отменённые");
                else sb.AppendLine("Фильтр: Все + Отменённые");
            }
            else
            {
                if (includeVipOnly) sb.AppendLine("Фильтр: Только VIP активные");
                else sb.AppendLine("Фильтр: Все активные");
            }

            if (groupByManager)
            {
                if (month == 12 || month == 3) sb.AppendLine("Пиковый сезон: группировка по сменам и менеджерам");
                else sb.AppendLine("Обычная группировка по менеджерам");
            }

            if (addTaxSummary)
            {
                if (year >= 2025) sb.AppendLine("НДС рассчитан по ставке 2025+");
                else sb.AppendLine("НДС рассчитан по базовой ставке");
            }

            return sb.ToString();
        }
    }
}
