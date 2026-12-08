using System;
namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 11: Decorator (5 типов)
    public interface IOrderAction { void Execute(int orderId); }
    public class BaseOrderAction : IOrderAction { public void Execute(int orderId) => Console.WriteLine("Заказ #" + orderId); }
    public abstract class OrderDecorator : IOrderAction { protected readonly IOrderAction _inner; protected OrderDecorator(IOrderAction i) { _inner = i; } public abstract void Execute(int orderId); }
    public class AuditDecorator : OrderDecorator { public AuditDecorator(IOrderAction i) : base(i) { } public override void Execute(int id) { Console.WriteLine("[AUDIT]"); _inner.Execute(id); } }
    public class TimingDecorator : OrderDecorator { public TimingDecorator(IOrderAction i) : base(i) { } public override void Execute(int id) { _inner.Execute(id); Console.WriteLine("[TIME]"); } }

  
}
