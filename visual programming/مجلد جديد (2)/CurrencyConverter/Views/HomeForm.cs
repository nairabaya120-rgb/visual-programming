using CurrencyConverter.Services;

namespace CurrencyConverter.Views
{
    /// <summary>الصفحة الترحيبية: توضح وظائف النظام وملخص البيانات المحمّلة.</summary>
    public partial class HomeForm : ChildFormBase
    {
        public HomeForm(CurrencyService currencyService, string userName)
        {
            InitializeComponent();

            if (!string.IsNullOrEmpty(userName))
                lblWelcome.Text = "مرحباً بك في نظام تحويل العملات، " + userName;

            if (currencyService.HasData)
            {
                lblDataInfo.Text = string.Format("البيانات المحمّلة: {0} أيام  |  من {1:yyyy-MM-dd} إلى {2:yyyy-MM-dd}",
                    currencyService.DayCount, currencyService.FirstDate, currencyService.LastDate);
            }
            else
            {
                lblDataInfo.Text = "لا توجد أسعار محمّلة حالياً. استورد ملفات JSON من شاشة أسعار العملات.";
            }
        }

        public override string PageTitle
        {
            get { return "الرئيسية"; }
        }
    }
}
