using System;
using System.IO;
namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 7: Незакрытые потоковые объекты, жёсткая привязка к диску C:\
    public class ExcelExporter
    {
        public void Export(string content)
        {
            StreamWriter sw = new StreamWriter(@"C:\Reports\export.csv");
            sw.WriteLine(content);
        }
    }
}
