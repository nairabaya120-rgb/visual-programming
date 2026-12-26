using System;
using System.Collections.Generic;
using System.IO;
using CurrencyConverter.Interfaces;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// الخدمة الرئيسية: أرشيف الأسعار + التحويل + التحليل التاريخي.
    /// الأرشيف SortedList&lt;DateTime, RateSnapshot&gt; مرتب تلقائياً حسب التاريخ.
    /// </summary>
    public class CurrencyService : ICurrencyConverter
    {
        private readonly IRateRepository _repository;
        private readonly SortedList<DateTime, RateSnapshot> _archive = new SortedList<DateTime, RateSnapshot>();

        public CurrencyService(IRateRepository repository)
        {
            if (repository == null)
                throw new ArgumentNullException("repository");
            _repository = repository;
        }

        // ---------------- الأرشيف ----------------

        public int DayCount { get { return _archive.Count; } }
        public bool HasData { get { return _archive.Count > 0; } }
        public IList<DateTime> Dates { get { return _archive.Keys; } }

        /// <summary>أحدث يوم متاح (آخر عنصر في القائمة المرتبة).</summary>
        public RateSnapshot Latest
        {
            get { return HasData ? _archive.Values[_archive.Count - 1] : null; }
        }

        public DateTime? FirstDate
        {
            get { return HasData ? _archive.Keys[0] : (DateTime?)null; }
        }

        public DateTime? LastDate
        {
            get { return HasData ? _archive.Keys[_archive.Count - 1] : (DateTime?)null; }
        }

        /// <summary>تحميل كل ملفات JSON من مجلد البيانات عند بدء التشغيل.</summary>
        public ImportResult LoadFromFolder(string folderPath)
        {
            ImportResult result = new ImportResult();

            if (!Directory.Exists(folderPath))
            {
                result.RecordError("Data", "مجلد البيانات غير موجود: " + folderPath);
                return result;
            }

            string[] files = _repository.GetDataFiles(folderPath);
            if (files.Length == 0)
            {
                result.RecordError("Data", "لا توجد ملفات JSON في مجلد البيانات.");
                return result;
            }

            return ImportFiles(files, result);
        }

        /// <summary>استيراد ملفات يختارها المستخدم (أكثر من ملف).</summary>
        public ImportResult Import(IEnumerable<string> filePaths)
        {
            return ImportFiles(filePaths, new ImportResult());
        }

        private ImportResult ImportFiles(IEnumerable<string> filePaths, ImportResult result)
        {
            foreach (string path in filePaths)
            {
                string fileName = Path.GetFileName(path);
                try
                {
                    RateSnapshot snapshot = _repository.LoadFile(path);
                    bool replaced = _archive.ContainsKey(snapshot.Date);
                    _archive[snapshot.Date] = snapshot;   // إضافة أو استبدال نفس اليوم
                    result.RecordSuccess(snapshot.Date, replaced);
                }
                catch (InvalidDataException ex)
                {
                    result.RecordError(fileName, ex.Message);
                }
                catch (IOException ex)
                {
                    result.RecordError(fileName, "تعذر قراءة الملف: " + ex.Message);
                }
                catch (UnauthorizedAccessException)
                {
                    result.RecordError(fileName, "لا توجد صلاحية لقراءة الملف.");
                }
                catch (Exception ex)
                {
                    result.RecordError(fileName, "خطأ غير متوقع: " + ex.Message);
                }
            }
            return result;
        }

        public RateSnapshot GetSnapshot(DateTime date)
        {
            RateSnapshot snapshot;
            if (!_archive.TryGetValue(date.Date, out snapshot))
                throw new KeyNotFoundException(string.Format("لا توجد أسعار بتاريخ {0:yyyy-MM-dd}.", date));
            return snapshot;
        }

        /// <summary>بيانات جدول الأسعار ليوم محدد.</summary>
        public List<CurrencyRate> GetRatesTable(DateTime date)
        {
            RateSnapshot snapshot = GetSnapshot(date);
            List<CurrencyRate> rows = new List<CurrencyRate>();

            foreach (KeyValuePair<string, decimal> pair in snapshot.Rates)
                rows.Add(new CurrencyRate(pair.Key, CurrencyNames.GetName(pair.Key), pair.Value));

            return rows;
        }

        /// <summary>رموز العملات في أحدث يوم.</summary>
        public List<string> GetLatestCodes()
        {
            return Latest == null ? new List<string>() : new List<string>(Latest.Codes);
        }

        /// <summary>كل العملات في الأرشيف دون تكرار، مع إمكانية استثناء الدولار.</summary>
        public List<string> GetAllCodes(bool excludeUsd)
        {
            List<string> codes = new List<string>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = _archive.Count - 1; i >= 0; i--)
            {
                foreach (string code in _archive.Values[i].Codes)
                {
                    if (excludeUsd && code == "USD") continue;
                    if (seen.Add(code)) codes.Add(code);
                }
            }
            return codes;
        }

        // ---------------- التحويل ----------------

        private RateSnapshot RequireLatest()
        {
            RateSnapshot latest = Latest;
            if (latest == null)
                throw new InvalidOperationException("لا توجد أسعار محمّلة.");
            return latest;
        }

        public decimal GetUnitRate(string fromCode, string toCode)
        {
            RateSnapshot latest = RequireLatest();
            return latest.GetRate(toCode) / latest.GetRate(fromCode);
        }

        public decimal Convert(decimal amount, string fromCode, string toCode)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException("amount", "المبلغ يجب ألا يكون سالباً.");

            RateSnapshot latest = RequireLatest();
            decimal fromRate = latest.GetRate(fromCode);
            decimal toRate = latest.GetRate(toCode);

            // الناتج = المبلغ × (سعر العملة الهدف ÷ سعر العملة المصدر)
            return amount * (toRate / fromRate);
        }

        // ---------------- التحليل التاريخي ----------------

        /// <summary>سعر العملة في كل يوم داخل الفترة؛ الأيام الناقصة لا تُختلق لها قيم.</summary>
        public List<TrendPoint> GetTrend(string code, DateTime from, DateTime to)
        {
            if (from.Date > to.Date)
                throw new ArgumentException("تاريخ البداية يجب أن يكون قبل تاريخ النهاية أو مساوياً له.");

            List<TrendPoint> points = new List<TrendPoint>();

            foreach (KeyValuePair<DateTime, RateSnapshot> day in _archive)
            {
                if (day.Key < from.Date || day.Key > to.Date) continue;
                if (day.Value.HasCurrency(code))
                    points.Add(new TrendPoint(day.Key, day.Value.GetRate(code)));
            }
            return points;
        }
    }
}
