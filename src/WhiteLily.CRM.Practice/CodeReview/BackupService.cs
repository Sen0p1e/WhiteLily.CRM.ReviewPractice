using System;
using System.IO;
namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 15: Неконтролируемая рекурсия обхода каталогов, нет проверки прав доступа
    public class BackupService
    {
        public int CountFiles(string dir)
        {
            int total = Directory.GetFiles(dir).Length;
            foreach (var sub in Directory.GetDirectories(dir)) total += CountFiles(sub);
            return total;
        }
    }
}
