using System;
namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 13: State (5 типов)
    public interface iDeliveryState { string get_status(); void next_step(DeliveryContext ctx); }
    public class NewDeliveryState : iDeliveryState { public string get_status() => "Новый"; public void next_step(DeliveryContext ctx) => ctx.State = new InTransitState(); }
    public class InTransitState : iDeliveryState { public string get_status() => "В пути"; public void next_step(DeliveryContext ctx) => ctx.State = new DeliveredState(); }
    public class DeliveredState : iDeliveryState { public string get_status() => "Доставлен"; public void next_step(DeliveryContext ctx) { } }
    public class DeliveryContext { public iDeliveryState State { get; set; } = new NewDeliveryState(); public void advance() => State.next_step(this); }
}
