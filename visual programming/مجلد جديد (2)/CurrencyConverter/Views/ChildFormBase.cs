using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.Views
{
    /// <summary>
    /// الصنف الأب لكل الصفحات التي تُعرض داخل منطقة المحتوى في الشاشة الرئيسية (الوراثة).
    /// يوحّد الخلفية والخط والاتجاه العربي، ويعرّف خاصية PageTitle الافتراضية (virtual)
    /// التي تعيد كل صفحة تعريفها (override) → تعدد الأشكال: MainForm يتعامل مع أي صفحة
    /// عبر النوع ChildFormBase دون أن يعرف نوعها الفعلي.
    /// </summary>
    public class ChildFormBase : Form
    {
        public ChildFormBase()
        {
            BackColor = Color.FromArgb(244, 246, 249);
            Font = new Font("Segoe UI", 10F);
            RightToLeft = RightToLeft.Yes;
            FormBorderStyle = FormBorderStyle.None;
        }

        /// <summary>عنوان الصفحة الذي يظهر في شريط عنوان النافذة الرئيسية.</summary>
        public virtual string PageTitle
        {
            get { return "الرئيسية"; }
        }
    }
}
