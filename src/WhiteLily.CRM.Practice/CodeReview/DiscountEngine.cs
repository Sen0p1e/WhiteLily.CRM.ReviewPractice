using System;
namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 8: Вложенные ветвления if-else (5+ уровней), нарушение OCP
    public class DiscountEngine
    {
        public double GetRate(bool vip, bool holiday, double sum, int qty, bool promo)
        {
            if (vip) { if (holiday) { if (sum > 5000) { if (qty > 3) { if (promo) return 0.25; else return 0.20; } else return 0.15; } else return 0.10; } else return 0.08; }
            return 0.0;
        }
    }
}
