using System;
using System.Net.Http;
namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 4: Проглатывание таймаутов в пустом catch, синхронные блокирующие вызовы
    public class NetworkClient
    {
        public string SendWebhook(string url, string payload)
        {
            try { HttpClient c = new HttpClient(); c.Timeout = TimeSpan.FromSeconds(3); return c.PostAsync(url, new StringContent(payload)).Result.Content.ReadAsStringAsync().Result; }
            catch (Exception) { return ""; }
        }
    }
}
