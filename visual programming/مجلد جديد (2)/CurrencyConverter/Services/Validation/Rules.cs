using System;
using System.Collections.Generic;
using System.Globalization;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services.Validation
{
    /// <summary>القاعدة 1: التاريخ موجود وبصيغة yyyy-MM-dd.</summary>
    public class DateFormatRule : RateFileRule
    {
        public override string Description
        {
            get { return "التاريخ موجود وبصيغة yyyy-MM-dd"; }
        }

        public override void Check(RateFileDto file)
        {
            if (string.IsNullOrWhiteSpace(file.Date))
                Fail("حقل التاريخ (date) غير موجود.");

            DateTime parsed;
            bool valid = DateTime.TryParseExact(file.Date.Trim(), "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed);

            if (!valid)
                Fail("التاريخ \"" + file.Date + "\" غير صحيح؛ الصيغة المطلوبة yyyy-MM-dd.");
        }
    }

    /// <summary>القاعدة 2: العملة المرجعية هي USD.</summary>
    public class BaseCurrencyRule : RateFileRule
    {
        public override string Description
        {
            get { return "العملة المرجعية (base) هي USD"; }
        }

        public override void Check(RateFileDto file)
        {
            string baseCode = file.Base == null ? null : file.Base.Trim();
            if (!string.Equals(baseCode, "USD", StringComparison.OrdinalIgnoreCase))
                Fail("العملة المرجعية يجب أن تكون USD وليس \"" + file.Base + "\".");
        }
    }

    /// <summary>القاعدة 3: الأسعار موجودة وكلها أكبر من صفر.</summary>
    public class PositiveRatesRule : RateFileRule
    {
        public override string Description
        {
            get { return "كل الأسعار أكبر من صفر"; }
        }

        public override void Check(RateFileDto file)
        {
            if (file.Rates == null || file.Rates.Count == 0)
                Fail("لا توجد أسعار (rates) في الملف.");

            foreach (KeyValuePair<string, decimal> pair in file.Rates)
            {
                if (string.IsNullOrWhiteSpace(pair.Key))
                    Fail("يوجد رمز عملة فارغ.");

                if (pair.Value <= 0)
                    Fail(string.Format("سعر العملة {0} يجب أن يكون موجباً (القيمة الحالية {1}).", pair.Key, pair.Value));
            }
        }
    }

    /// <summary>القاعدة 4: الدولار موجود وسعره يساوي 1.</summary>
    public class UsdRateRule : RateFileRule
    {
        public override string Description
        {
            get { return "الدولار USD موجود بسعر 1"; }
        }

        public override void Check(RateFileDto file)
        {
            if (file.Rates == null)
                Fail("لا توجد أسعار (rates) في الملف.");

            decimal usd = 0m;
            bool found = false;

            foreach (KeyValuePair<string, decimal> pair in file.Rates)
            {
                if (string.Equals(pair.Key.Trim(), "USD", StringComparison.OrdinalIgnoreCase))
                {
                    usd = pair.Value;
                    found = true;
                }
            }

            if (!found)
                Fail("الدولار الأمريكي USD غير موجود في قائمة الأسعار.");

            if (usd != 1m)
                Fail("سعر USD يجب أن يساوي 1 (القيمة الحالية " + usd + ").");
        }
    }
}
