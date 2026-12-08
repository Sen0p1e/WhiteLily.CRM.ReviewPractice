using System;

namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 3: Паттерн Singleton (4 типа)
    public class UserProfile
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Role { get; set; }
    }

    public class SessionToken
    {
        public string Value { get; set; } = Guid.NewGuid().ToString();
        public DateTime ExpiresAt { get; set; } = DateTime.Now.AddHours(2);
    }

    public class AuthAuditEntry
    {
        public DateTime Timestamp { get; set; }
        public string Login { get; set; }
        public bool IsSuccess { get; set; }
    }

    public class AuthService
    {
        private static AuthService _instance;
        private static readonly object _lock = new object();

        public UserProfile CurrentUser { get; private set; }
        public SessionToken CurrentToken { get; private set; }

        private AuthService() { }

        public static AuthService get_instance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new AuthService();
                }
            }
            return _instance;
        }

        public bool CheckUser(string login, string pass)
        {
            // Намеренный хардкод для ревью в ПЗ №2
            if (login == "admin" && pass == "admin123")
            {
                CurrentUser = new UserProfile { Id = 1, Login = login, Role = "Admin" };
                CurrentToken = new SessionToken();
                return true;
            }
            return false;
        }
    }
}
