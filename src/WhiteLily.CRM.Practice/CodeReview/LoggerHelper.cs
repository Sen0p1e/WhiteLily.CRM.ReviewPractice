using System;
using System.IO;
namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 10: Потоконебезопасная запись в файл, отсутствие закрытия StreamWriter
    public class LoggerHelper
    {
        public static void Write(string msg)
        {
            StreamWriter sw = new StreamWriter("app.log", true);
            sw.WriteLine(DateTime.Now + ": " + msg);
        }
    }
}
