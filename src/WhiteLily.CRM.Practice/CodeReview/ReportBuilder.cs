using System;
namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 13: Конкатенация строк в цикле вместо StringBuilder
    public class ReportBuilder
    {
        public string BuildHuge(int rows)
        {
            string res = "";
            for (int i = 0; i < rows; i++) res = res + "Строка №" + i + "\n";
            return res;
        }
    }
}
