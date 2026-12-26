using CurrencyConverter.Models;

namespace CurrencyConverter.Interfaces
{
    /// <summary>
    /// واجهة برمجية (Interface) لمصدر الأسعار.
    /// تحدد "ماذا" نحتاج دون أن تحدد "كيف"؛ التطبيق الحالي JsonRateRepository يقرأ ملفات JSON،
    /// ويمكن مستقبلاً إضافة مصدر آخر (XML أو CSV) دون تعديل CurrencyService.
    /// </summary>
    public interface IRateRepository
    {
        /// <summary>يعيد مسارات ملفات الأسعار الموجودة في مجلد.</summary>
        string[] GetDataFiles(string folderPath);

        /// <summary>يقرأ ملفاً واحداً ويتحقق منه؛ يرمي InvalidDataException عند وجود خطأ في المحتوى.</summary>
        RateSnapshot LoadFile(string filePath);
    }
}
