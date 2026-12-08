using System;

namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 2: Паттерн Factory Method (6 типов)
    public abstract class BaseOrder
    {
        public int OrderNumber { get; set; }
        public decimal BaseCost { get; set; }
        public abstract decimal GetDeliveryFee();
    }

    public class CourierOrder : BaseOrder
    {
        public override decimal GetDeliveryFee() => 350m;
    }

    public class PickupOrder : BaseOrder
    {
        public override decimal GetDeliveryFee() => 0m;
    }

    public abstract class order_creator
    {
        public abstract BaseOrder create_order(int number, decimal cost);
    }

    public class CourierOrderCreator : order_creator
    {
        public override BaseOrder create_order(int number, decimal cost)
            => new CourierOrder { OrderNumber = number, BaseCost = cost };
    }

    public class PickupOrderCreator : order_creator
    {
        public override BaseOrder create_order(int number, decimal cost)
            => new PickupOrder { OrderNumber = number, BaseCost = cost };
    }
}
