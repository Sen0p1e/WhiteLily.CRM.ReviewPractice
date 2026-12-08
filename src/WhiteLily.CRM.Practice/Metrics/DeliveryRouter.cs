using System;
namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 7: DeliveryRouter.CalculateRoute()
    public class DeliveryRouter
    {
        public decimal CalculateRoute(string district, double km, bool isExpress, bool isNight, bool isFragile, int weightKg)
        {
            if (km <= 0 || weightKg <= 0) return -1m;
            decimal cost = 200m;
            if (district == "Центральный") cost += 100m;
            else if (district == "Коминтерновский") cost += 150m;
            else if (district == "Левобережный") cost += 200m;
            else if (district == "Советский") cost += 180m;
            else cost += 300m;

            if (km > 20) cost += (decimal)(km - 20) * 25m;
            else if (km > 10) cost += (decimal)(km - 10) * 15m;
            if (isExpress) cost *= 1.5m;
            if (isNight) cost += 250m;
            if (isFragile) cost += 120m;
            if (weightKg > 10) cost += 300m;
            return cost;
        }
    }
}
