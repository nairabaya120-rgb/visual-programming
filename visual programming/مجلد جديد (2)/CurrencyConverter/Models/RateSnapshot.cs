using System;
using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    /// <summary>
    /// أسعار يوم واحد بعد التحقق من صحة الملف.
    /// التغليف: القاموس الداخلي private ولا يُعدَّل من خارج الصنف.
    /// </summary>
    public class RateSnapshot
    {
        private readonly DateTime _date;
        private readonly string _baseCurrency;
        private readonly string _sourceFile;
        private readonly Dictionary<string, decimal> _rates;

        public RateSnapshot(DateTime date, string baseCurrency, Dictionary<string, decimal> rates, string sourceFile)
        {
            if (rates == null || rates.Count == 0)
                throw new ArgumentException("لا توجد أسعار في هذا اليوم.", "rates");

            _date = date.Date;
            _baseCurrency = baseCurrency;
            _sourceFile = sourceFile;

            _rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, decimal> pair in rates)
                _rates[pair.Key.Trim().ToUpperInvariant()] = pair.Value;
        }

        public DateTime Date { get { return _date; } }
        public string BaseCurrency { get { return _baseCurrency; } }
        public string SourceFile { get { return _sourceFile; } }

        public IReadOnlyDictionary<string, decimal> Rates { get { return _rates; } }
        public IEnumerable<string> Codes { get { return _rates.Keys; } }
        public int Count { get { return _rates.Count; } }

        public bool HasCurrency(string code)
        {
            return code != null && _rates.ContainsKey(code);
        }

        /// <summary>عدد وحدات العملة مقابل دولار واحد.</summary>
        public decimal GetRate(string code)
        {
            decimal rate;
            if (code == null || !_rates.TryGetValue(code, out rate))
                throw new KeyNotFoundException(string.Format("العملة {0} غير موجودة في أسعار يوم {1:yyyy-MM-dd}.", code, _date));
            return rate;
        }
    }
}
