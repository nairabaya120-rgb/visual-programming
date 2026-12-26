namespace CurrencyConverter.Interfaces
{
    /// <summary>
    /// واجهة عملية التحويل. شاشة التحويل تتعامل مع هذه الواجهة فقط،
    /// فيبقى منطق الحساب منفصلاً تماماً عن أحداث الأزرار.
    /// </summary>
    public interface ICurrencyConverter
    {
        /// <summary>سعر صرف وحدة واحدة من العملة المصدر بالعملة الهدف.</summary>
        decimal GetUnitRate(string fromCode, string toCode);

        /// <summary>الناتج = المبلغ × (سعر العملة الهدف ÷ سعر العملة المصدر).</summary>
        decimal Convert(decimal amount, string fromCode, string toCode);
    }
}
