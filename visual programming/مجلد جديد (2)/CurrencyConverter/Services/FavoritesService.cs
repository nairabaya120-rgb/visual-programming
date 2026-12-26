using System;
using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// أزواج التحويل المفضلة في الذاكرة فقط.
    /// كل زوج Tuple&lt;string, string&gt;: Item1 = من عملة، Item2 = إلى عملة.
    /// </summary>
    public class FavoritesService
    {
        private readonly List<Tuple<string, string>> _pairs = new List<Tuple<string, string>>();

        public IReadOnlyList<Tuple<string, string>> Pairs { get { return _pairs.AsReadOnly(); } }
        public int Count { get { return _pairs.Count; } }

        private static bool Same(Tuple<string, string> pair, string fromCode, string toCode)
        {
            return string.Equals(pair.Item1, fromCode, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(pair.Item2, toCode, StringComparison.OrdinalIgnoreCase);
        }

        public bool Contains(string fromCode, string toCode)
        {
            return _pairs.Exists(p => Same(p, fromCode, toCode));
        }

        /// <summary>يضيف الزوج، ويعيد false إذا كان موجوداً مسبقاً.</summary>
        public bool Add(string fromCode, string toCode)
        {
            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
                throw new ArgumentException("يجب اختيار العملتين.");

            if (Contains(fromCode, toCode))
                return false;

            _pairs.Add(Tuple.Create(fromCode.ToUpperInvariant(), toCode.ToUpperInvariant()));
            return true;
        }

        public bool Remove(string fromCode, string toCode)
        {
            return _pairs.RemoveAll(p => Same(p, fromCode, toCode)) > 0;
        }

        public void Clear()
        {
            _pairs.Clear();
        }
    }
}
