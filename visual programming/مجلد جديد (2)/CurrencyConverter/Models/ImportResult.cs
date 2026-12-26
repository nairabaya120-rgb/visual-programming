using System;
using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    /// <summary>نتيجة تحميل أو استيراد مجموعة ملفات.</summary>
    public class ImportResult
    {
        private readonly List<string> _errors = new List<string>();
        private int _addedCount;
        private int _replacedCount;
        private DateTime? _lastLoadedDate;

        public int AddedCount { get { return _addedCount; } }
        public int ReplacedCount { get { return _replacedCount; } }
        public DateTime? LastLoadedDate { get { return _lastLoadedDate; } }
        public IReadOnlyList<string> Errors { get { return _errors; } }
        public bool HasErrors { get { return _errors.Count > 0; } }
        public int SuccessCount { get { return _addedCount + _replacedCount; } }

        public void RecordSuccess(DateTime date, bool replaced)
        {
            if (replaced) _replacedCount++;
            else _addedCount++;

            if (_lastLoadedDate == null || date > _lastLoadedDate.Value)
                _lastLoadedDate = date;
        }

        public void RecordError(string fileName, string message)
        {
            _errors.Add(fileName + ": " + message);
        }
    }
}
