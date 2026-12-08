using System;
namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 5: Транслитерация в именовании, отсутствие логирования ошибок БД
    public class DataManager
    {
        public string poluchit_imya_klienta(int nomer_klienta)
        {
            try { return "Клиент #" + nomer_klienta; } catch (Exception) { return null; }
        }
    }
}
