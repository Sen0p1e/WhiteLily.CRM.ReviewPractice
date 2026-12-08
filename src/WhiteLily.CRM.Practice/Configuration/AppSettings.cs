using System;
using System.IO;
using System.Text.Json;

namespace WhiteLily.CRM.Configuration
{
    public static class AppSettings
    {
        public static string LoadConnectionString()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using (JsonDocument document = JsonDocument.Parse(File.ReadAllText(path)))
            {
                string connectionString = document.RootElement
                    .GetProperty("ConnectionStrings")
                    .GetProperty("WhiteLilyCrm")
                    .GetString();

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidDataException("ConnectionStrings:WhiteLilyCrm не задана.");
                }

                return connectionString;
            }
        }
    }
}
