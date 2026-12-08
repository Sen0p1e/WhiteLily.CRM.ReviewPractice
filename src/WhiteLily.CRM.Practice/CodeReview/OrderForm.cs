using System;
namespace WhiteLily.CRM.CodeReview
{
    // ПЗ №2, Вариант 6: Бизнес-расчёт скидок в обработчике кнопки, отсутствие валидации ввода
    public class OrderForm
    {
        public double btnCalc_Click(string textSum)
        {
            double s = double.Parse(textSum);
            return s > 3000 ? s * 0.92 : s;
        }
    }
}
