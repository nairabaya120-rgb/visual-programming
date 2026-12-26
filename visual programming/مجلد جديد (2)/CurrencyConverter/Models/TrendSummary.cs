using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    /// <summary>إحصاءات الفترة: عدد الأيام، أدنى سعر، أعلى سعر، المتوسط.</summary>
    public class TrendSummary
    {
        private readonly int _count;
        private readonly decimal _min;
        private readonly decimal _max;
        private readonly decimal _average;

        private TrendSummary(int count, decimal min, decimal max, decimal average)
        {
            _count = count;
            _min = min;
            _max = max;
            _average = average;
        }

        public int Count { get { return _count; } }
        public decimal Min { get { return _min; } }
        public decimal Max { get { return _max; } }
        public decimal Average { get { return _average; } }

        /// <summary>يحسب الإحصاءات من النقاط الموجودة فعلاً فقط.</summary>
        public static TrendSummary Create(List<TrendPoint> points)
        {
            if (points == null || points.Count == 0)
                return new TrendSummary(0, 0m, 0m, 0m);

            decimal min = points[0].Rate;
            decimal max = points[0].Rate;
            decimal sum = 0m;

            foreach (TrendPoint point in points)
            {
                if (point.Rate < min) min = point.Rate;
                if (point.Rate > max) max = point.Rate;
                sum += point.Rate;
            }

            return new TrendSummary(points.Count, min, max, sum / points.Count);
        }
    }
}
