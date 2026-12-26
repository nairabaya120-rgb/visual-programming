using System;

namespace CurrencyConverter.Models
{
    /// <summary>نقطة في الرسم البياني: تاريخ + سعر العملة مقابل الدولار.</summary>
    public class TrendPoint
    {
        private readonly DateTime _date;
        private readonly decimal _rate;

        public TrendPoint(DateTime date, decimal rate)
        {
            _date = date.Date;
            _rate = rate;
        }

        public DateTime Date { get { return _date; } }
        public decimal Rate { get { return _rate; } }
    }
}
