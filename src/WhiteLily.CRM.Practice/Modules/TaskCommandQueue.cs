using System;
using System.Collections.Generic;
namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 10: Command (6 типов)
    public interface iCommand { void execute_task(); }
    public class ReportReceiver { public void Generate() => Console.WriteLine("Отчёт сформирован"); }
    public class MailReceiver { public void Send() => Console.WriteLine("Письмо отправлено"); }
    public class GenerateReportCommand : iCommand { private readonly ReportReceiver _r; public GenerateReportCommand(ReportReceiver r) { _r = r; } public void execute_task() => _r.Generate(); }
    public class SendMailCommand : iCommand { private readonly MailReceiver _m; public SendMailCommand(MailReceiver m) { _m = m; } public void execute_task() => _m.Send(); }
    public class TaskCommandQueue
    {
        private readonly Queue<iCommand> _queue = new Queue<iCommand>();
        public void enqueue_cmd(iCommand c) => _queue.Enqueue(c);
        public void run_all() { while (_queue.Count > 0) _queue.Dequeue().execute_task(); }
    }
}
