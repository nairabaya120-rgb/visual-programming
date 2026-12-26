using System.IO;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services.Validation
{
    /// <summary>
    /// صنف مجرد (Abstract) يمثل قاعدة تحقق لملف الأسعار.
    /// كل قاعدة فعلية ترثه وتعيد تعريف Check بطريقتها (Polymorphism).
    /// </summary>
    public abstract class RateFileRule
    {
        public abstract string Description { get; }

        /// <summary>يرمي InvalidDataException إذا لم يحقق الملف القاعدة.</summary>
        public abstract void Check(RateFileDto file);

        protected static void Fail(string message)
        {
            throw new InvalidDataException(message);
        }
    }
}
