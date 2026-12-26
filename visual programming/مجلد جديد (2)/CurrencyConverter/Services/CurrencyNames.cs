using System;
using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    /// <summary>أسماء العملات بالعربية. الرمز غير المعروف يُعرض كما هو.</summary>
    public static class CurrencyNames
    {
        private static readonly Dictionary<string, string> Names =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "USD", "دولار أمريكي" },
                { "ILS", "شيكل" },
                { "JOD", "دينار أردني" },
                { "EGP", "جنيه مصري" },
                { "SAR", "ريال سعودي" },
                { "AED", "درهم إماراتي" },
                { "KWD", "دينار كويتي" },
                { "QAR", "ريال قطري" },
                { "BHD", "دينار بحريني" },
                { "OMR", "ريال عماني" },
                { "TRY", "ليرة تركية" },
                { "EUR", "يورو" },
                { "GBP", "جنيه إسترليني" }
            };

        public static string GetName(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return string.Empty;
            string name;
            return Names.TryGetValue(code, out name) ? name : code.ToUpperInvariant();
        }
    }
}
