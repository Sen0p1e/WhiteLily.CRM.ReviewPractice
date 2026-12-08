using System;
using System.Net;
using System.Net.Mail;
namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 12: Хардкод SMTP-пароля, отсутствие Dispose у SmtpClient и MailMessage
    public class EmailSender
    {
        public void Send(string to, string body)
        {
            SmtpClient client = new SmtpClient("smtp.mail.ru", 587) { Credentials = new NetworkCredential("bot@whitelily.ru", "Qwerty123!") };
            MailMessage msg = new MailMessage("bot@whitelily.ru", to, "Уведомление", body);
            client.Send(msg);
        }
    }
}
