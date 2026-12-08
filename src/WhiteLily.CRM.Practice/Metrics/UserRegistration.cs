using System;
namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 12: UserRegistration.VerifyForm()
    public class UserRegistration
    {
        public string VerifyForm(string login, string pass, string email, int age, bool agreed, string phone)
        {
            if (string.IsNullOrWhiteSpace(login) || login.Length < 4 || login.Length > 32) return "ERR_LOGIN";
            if (string.IsNullOrWhiteSpace(pass) || pass.Length < 8) return "ERR_PASS_LEN";
            if (pass == login || pass == "12345678") return "ERR_PASS_WEAK";
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains(".")) return "ERR_EMAIL";
            if (age < 14 || age > 120) return "ERR_AGE";
            if (!agreed) return "ERR_CONSENT";
            if (string.IsNullOrWhiteSpace(phone) || phone.Length < 10) return "ERR_PHONE";
            return "OK";
        }
    }
}
