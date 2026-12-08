using System;
namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 9: ImportManager.LoadCsvCatalog()
    public class ImportManager
    {
        public int LoadCsvCatalog(string[] lines, bool skipHeader, bool updateExisting, bool strictMode, string encoding)
        {
            if (lines == null || lines.Length == 0) return -1;
            if (encoding != "UTF-8" && encoding != "Windows-1251") return -2;
            int imported = 0;
            for (int i = skipHeader ? 1 : 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                var cols = lines[i].Split(';');
                if (cols.Length < 4) { if (strictMode) return -3; else continue; }
                if (!decimal.TryParse(cols[3], out decimal price) || price <= 0) { if (strictMode) return -4; else continue; }
                if (updateExisting || !string.IsNullOrEmpty(cols[0])) imported++;
            }
            return imported;
        }
    }
}
