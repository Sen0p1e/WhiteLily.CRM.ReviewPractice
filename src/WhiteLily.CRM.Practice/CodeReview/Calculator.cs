using System;
namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 3: Магические числа, дублирование кода, длинный метод
    public class Calculator
    {
        public double Calc(double a, int t)
        {
            if (t == 1) { if (a > 5000) return a - a * 0.13 + 350; else return a + 350; }
            if (t == 2) { if (a > 5000) return a - a * 0.13 + 500; else return a + 500; }
            if (t == 3) { if (a > 5000) return a - a * 0.13; else return a; }
            return a;
        }
    }
}
