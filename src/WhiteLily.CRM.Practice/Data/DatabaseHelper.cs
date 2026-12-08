using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace WhiteLily.CRM.Data
{
    // Все 15 уязвимых методов для ПЗ №3 (Аудит безопасности и защита от SQL-инъекций)
    public class DatabaseHelper
    {
        private readonly string _connStr = "Server=(localdb)\\MSSQLLocalDB;Database=WhiteLily_CRM_Defective;Integrated Security=True;TrustServerCertificate=True;";

        private List<string> RunQuery(string sql)
        {
            var res = new List<string>();
            SqlConnection conn = new SqlConnection(_connStr);
            conn.Open();
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read()) res.Add(rdr[0].ToString());
            conn.Close();
            return res;
        }

        private int RunNonQuery(string sql)
        {
            SqlConnection conn = new SqlConnection(_connStr);
            conn.Open();
            SqlCommand cmd = new SqlCommand(sql, conn);
            int affected = cmd.ExecuteNonQuery();
            conn.Close();
            return affected;
        }

        // Вариант 1: AuthService.CheckUser
        public bool CheckUser(string login, string pass)
            => RunQuery("SELECT Id FROM Polzovateli WHERE Login = '" + login + "' AND Password = '" + pass + "'").Count > 0;

        // Вариант 2: ProductRepo.FindByName
        public List<string> FindByName(string name)
            => RunQuery($"SELECT Name FROM Products WHERE Name LIKE '%{name}%'");

        // Вариант 3: OrderDAL.GetOrdersByStatus
        public List<string> GetOrdersByStatus(string status)
            => RunQuery("SELECT CAST(OrderId AS VARCHAR) + ':' + Status FROM FlowerOrders WHERE Status = '" + status + "'");

        // Вариант 4: UserManager.DeleteUser
        public int DeleteUser(string id)
            => RunNonQuery("DELETE FROM Polzovateli WHERE Id = " + id);

        // Вариант 5: ReportDal.SearchLog
        public List<string> SearchLog(string keyword)
            => RunQuery("SELECT ActionDescription FROM AuditLog WHERE ActionDescription LIKE '%" + keyword + "%'");

        // Вариант 6: ClientRepo.GetByPhone
        public List<string> GetByPhone(string phone)
            => RunQuery("SELECT FullName FROM Clients WHERE Phone = '" + phone + "'");

        // Вариант 7: InvoiceDal.FilterByDate
        public List<string> FilterByDate(string dateStr)
            => RunQuery("SELECT CAST(OrderId AS VARCHAR) FROM FlowerOrders WHERE OrderDate >= '" + dateStr + "'");

        // Вариант 8: CatalogService.SortProducts (ORDER BY injection)
        public List<string> SortProducts(string sortCol)
            => RunQuery("SELECT Name FROM Products ORDER BY " + sortCol);

        // Вариант 9: ProfileDal.UpdateFio
        public int UpdateFio(int userId, string fio)
            => RunNonQuery("UPDATE Polzovateli SET FIO = '" + fio + "' WHERE Id = " + userId);

        // Вариант 10: SupportDal.AddTicket
        public int AddTicket(string title, string body)
            => RunNonQuery("INSERT INTO AuditLog (OrderId, Severity, ActionDescription) VALUES (0, '" + title + "', '" + body + "')");

        // Вариант 11: SearchService.FindByTag
        public List<string> FindByTag(string tag)
        {
            const int maxSkuLength = 30;
            if (string.IsNullOrWhiteSpace(tag) || tag.Length > maxSkuLength)
            {
                throw new ArgumentException("Тег должен содержать от 1 до 30 символов.", nameof(tag));
            }

            string escapedTag = tag.Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");
            var products = new List<string>();

            using (SqlConnection connection = new SqlConnection(_connStr))
            using (SqlCommand command = new SqlCommand(
                "SELECT Name FROM dbo.Products WHERE Sku LIKE @pattern ESCAPE '\\'", connection))
            {
                command.Parameters.Add("@pattern", System.Data.SqlDbType.VarChar, maxSkuLength * 2 + 2)
                    .Value = "%" + escapedTag + "%";
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(reader.GetString(0));
                    }
                }
            }

            return products;
        }

        // Вариант 12: AuditRepo.GetByUserId
        public List<string> GetByUserId(string userId)
            => RunQuery("SELECT ActionDescription FROM AuditLog WHERE OrderId = " + userId);

        // Вариант 13: WarehouseDal.CheckStock
        public List<string> CheckStock(string sku)
            => RunQuery("SELECT CAST(StockQty AS VARCHAR) FROM Products WHERE Sku = '" + sku + "'");

        // Вариант 14: PaymentDal.GetReceipts
        public List<string> GetReceipts(string idsCsv)
            => RunQuery("SELECT CAST(TotalAmount AS VARCHAR) FROM FlowerOrders WHERE OrderId IN (" + idsCsv + ")");

        // Вариант 15: AdminDal.ExecDynamicReport
        public List<string> ExecDynamicReport(string tableName)
            => RunQuery("SELECT TOP 10 * FROM " + tableName);
    }
}
