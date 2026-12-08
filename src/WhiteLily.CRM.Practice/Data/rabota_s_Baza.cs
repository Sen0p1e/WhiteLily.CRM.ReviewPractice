using System;
using System.Data;
using Microsoft.Data.SqlClient;
using WhiteLily.CRM.Configuration;

namespace WhiteLily.CRM.Data
{
    // Намеренно дефектный класс из Приложения А методических указаний
    public class rabota_s_Baza
    {
        private string connStr = "Server=(localdb)\\MSSQLLocalDB;Database=WhiteLily_CRM_Defective;Integrated Security=True;TrustServerCertificate=True;";

        public bool proverka_usera(string login, string pass)
        {
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();
            string query = "SELECT * FROM Polzovateli WHERE Login = '" + login + "' AND Password = '" + pass + "'";
            SqlCommand cmd = new SqlCommand(query, conn);

            try
            {
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
            }
            return false;
        }

        public void GetSpisokZakazovIKlientov(int? userId = null)
        {
            const string query = @"
                SELECT p.Id, o.TotalAmount
                FROM dbo.Polzovateli AS p
                INNER JOIN dbo.FlowerOrders AS o ON o.UserId = p.Id
                WHERE (@userId IS NULL OR p.Id = @userId)";

            using (SqlConnection conn = new SqlConnection(AppSettings.LoadConnectionString()))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@userId", SqlDbType.Int).Value =
                    userId.HasValue ? (object)userId.Value : DBNull.Value;
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        double amount = reader.GetDouble(1);
                        if (amount > 5000)
                        {
                            amount = amount - (amount * 0.10);
                        }
                        else if (amount > 2000)
                        {
                            amount = amount - (amount * 0.05);
                        }
                        Console.WriteLine("Сотрудник " + id + " оформил заказ со скидкой. Итого к оплате: " + amount);
                    }
                }
            }
        }
    }
}
