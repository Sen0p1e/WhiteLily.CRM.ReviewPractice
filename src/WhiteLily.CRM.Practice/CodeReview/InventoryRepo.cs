using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, вариант 11: реализация репозитория складских остатков.
    public class InventoryRepo : IInventoryRepo
    {
        private readonly string _connectionString;

        public InventoryRepo(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("Строка подключения не задана.", nameof(connectionString));
            }

            _connectionString = connectionString;
        }

        public int? GetStockQuantity(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
            {
                throw new ArgumentException("Артикул товара не задан.", nameof(sku));
            }

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(
                "SELECT SUM(StockQty) FROM dbo.Products WHERE Sku = @sku", connection))
            {
                command.Parameters.Add("@sku", SqlDbType.VarChar, 30).Value = sku;
                connection.Open();
                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value ? (int?)null : Convert.ToInt32(result);
            }
        }
    }
}
