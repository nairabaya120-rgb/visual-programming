using System.Collections.Generic;
using System.Runtime.Serialization;

namespace CurrencyConverter.Models
{
    /// <summary>
    /// صنف يطابق شكل ملف JSON اليومي حرفياً (date, base, rates).
    /// يستخدم فقط أثناء القراءة، ثم يتحول إلى RateSnapshot بعد التحقق.
    /// </summary>
    [DataContract]
    public class RateFileDto
    {
        [DataMember(Name = "date")]
        public string Date { get; set; }

        [DataMember(Name = "base")]
        public string Base { get; set; }

        // رمز العملة ← سعرها مقابل دولار واحد
        [DataMember(Name = "rates")]
        public Dictionary<string, decimal> Rates { get; set; }
    }
}
