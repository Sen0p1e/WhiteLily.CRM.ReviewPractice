using System;
using WhiteLily.CRM.CodeReview;
using WhiteLily.CRM.Configuration;
using WhiteLily.CRM.Data;
using WhiteLily.CRM.Modules;
using WhiteLily.CRM.Metrics;

namespace WhiteLily.CRM
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== WhiteLily CRM — Учебный проект для ревьюирования (ПМ.02) ===");
            Console.WriteLine("1 — Тест авторизации (проверка SQL-инъекции, ПЗ №3)");
            Console.WriteLine("2 — Вывод заказов (демонстрация N+1, ПЗ №5)");
            Console.WriteLine("3 — Тест расчёта суммы корзины (отладчик, ПЗ №5)");
            Console.WriteLine("4 — Тест расчёта скидок (метрики кода, ПЗ №4)");
            Console.WriteLine("5 — Остаток товара по артикулу (ПЗ №2, вариант 11)");
            Console.WriteLine("6 — Поиск товаров по тегу (ПЗ №3, вариант 11)");
            Console.Write("Выберите режим: ");

            string choice = Console.ReadLine();
            var db = new rabota_s_Baza();

            switch (choice)
            {
                case "1":
                    Console.Write("Логин: ");
                    string login = Console.ReadLine();
                    Console.Write("Пароль: ");
                    string pass = Console.ReadLine();
                    bool ok = db.proverka_usera(login, pass);
                    Console.WriteLine(ok ? "Доступ РАЗРЕШЁН" : "Доступ ЗАПРЕЩЁН");
                    break;
                case "2":
                    db.GetSpisokZakazovIKlientov();
                    break;
                case "3":
                    var calc = new BillingCalculator(new RegularDiscountStrategy());
                    decimal[] prices = { 1200m, 850m, 1500m, 450m };
                    Console.WriteLine("Итого к оплате: " + calc.CalculateBatchTotal(prices));
                    break;
                case "4":
                    var dc = new DiscountCalculator();
                    Console.WriteLine("Скидка: " + dc.ComputeTotal(6500m, "VIP", 12, true, false, "WINTER2026"));
                    break;
                case "5":
                    Console.Write("Артикул (SKU): ");
                    string sku = Console.ReadLine();
                    IInventoryRepo inventoryRepo = new InventoryRepo(AppSettings.LoadConnectionString());
                    int? quantity = inventoryRepo.GetStockQuantity(sku);
                    Console.WriteLine(quantity.HasValue
                        ? "Остаток: " + quantity.Value
                        : "Товар с таким артикулом не найден.");
                    break;
                case "6":
                    Console.Write("Тег для поиска по SKU: ");
                    string tag = Console.ReadLine();
                    var products = new DatabaseHelper().FindByTag(tag);
                    Console.WriteLine("Найдено товаров: " + products.Count);
                    foreach (string product in products)
                    {
                        Console.WriteLine(product);
                    }
                    break;
                default:
                    Console.WriteLine("Режим не выбран.");
                    break;
            }
        }
    }
}
