namespace CurrencyConverter.Models
{
    /// <summary>صف واحد في جدول الأسعار: الرمز، اسم العملة، السعر لكل دولار.</summary>
    public class CurrencyRate
    {
        private readonly string _code;
        private readonly string _name;
        private readonly decimal _rate;

        public CurrencyRate(string code, string name, decimal rate)
        {
            _code = code;
            _name = name;
            _rate = rate;
        }

        public string Code { get { return _code; } }
        public string Name { get { return _name; } }
        public decimal Rate { get { return _rate; } }

        public override string ToString()
        {
            return string.Format("{0} - {1} - {2}", _code, _name, _rate);
        }
    }
}
