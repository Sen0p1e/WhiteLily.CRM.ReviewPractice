using System;
using System.Collections.Generic;
using System.IO;
namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 2: Утечки файловых дескрипторов (нет using), жёстко заданные пути
    public class FileParser
    {
        private string path = @"C:\Temp\WhiteLily\orders.csv";
        public List<string[]> ParseOrders()
        {
            var rows = new List<string[]>();
            StreamReader sr = new StreamReader(path);
            string line;
            while ((line = sr.ReadLine()) != null) rows.Add(line.Split(';'));
            return rows;
        }
    }
}
