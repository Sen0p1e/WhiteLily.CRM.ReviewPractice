using System;
using System.IO;
namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 14: Отсутствие проверки на null, замалчивание FormatException
    public class ConfigLoader
    {
        public int ReadPort(string file)
        {
            try { return int.Parse(File.ReadAllText(file).Trim()); } catch (FormatException) { return 0; }
        }
    }
}
