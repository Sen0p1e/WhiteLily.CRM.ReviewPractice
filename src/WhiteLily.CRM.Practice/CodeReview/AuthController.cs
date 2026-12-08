using System;
namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 9: Хранение секретов в исходном коде, возврат null вместо результата операции
    public class AuthController
    {
        private const string SecretKey = "SUPER_SECRET_KEY_2026";
        public string Login(string user, string pass) => (user == "admin" && pass == "123456") ? SecretKey : null;
    }
}
