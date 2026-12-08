using System;
using Microsoft.Data.SqlClient;
namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 1: Смешивание логики UI и доступа к БД, отсутствие обработки исключений
    public class MainForm
    {
        public void btnSaveOrder_Click(string clientPhone, double sum)
        {
            if (sum > 5000) sum *= 0.9;
            SqlConnection c = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=WhiteLily_CRM_Defective;Integrated Security=True;");
            c.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO FlowerOrders (UserId, ClientPhone, TotalAmount, OrderDate, Status) VALUES (1, '" + clientPhone + "', " + sum + ", GETDATE(), 'New')", c);
            cmd.ExecuteNonQuery();
            Console.WriteLine("Сохранено");
        }
    }
}
