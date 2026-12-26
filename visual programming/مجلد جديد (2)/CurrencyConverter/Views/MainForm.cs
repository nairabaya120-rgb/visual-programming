using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Text;
using CurrencyConverter.Models;
using CurrencyConverter.Services;
using CurrencyConverter.UI;

namespace CurrencyConverter.Views
{
    /// <summary>
    /// النافذة الرئيسية: قائمة جانبية يمينية قابلة للطي + منطقة محتوى (Panel)
    /// تُعرض داخلها الصفحات الفرعية كنماذج (Form) غير مستقلة (TopLevel = false).
    /// </summary>
    public partial class MainForm : Form
    {
        private const int SidebarExpandedWidth = 210;
        private const int SidebarCollapsedWidth = 58;

        private readonly CurrencyService _currencyService;
        private readonly SessionService _session;
        private readonly ImportResult _startupResult;
        private readonly List<Button> _navButtons;

        private ChildFormBase _currentPage;
        private bool _collapsed;

        public MainForm(CurrencyService currencyService, SessionService session, ImportResult startupResult)
        {
            InitializeComponent();
            _currencyService = currencyService;
            _session = session;
            _startupResult = startupResult;

            _navButtons = new List<Button> { btnHome, btnRates, btnConvert, btnFavorites, btnTrend, btnLogout };
            foreach (Button button in _navButtons)
                button.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            btnToggle.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
        }

        /// <summary>true إذا أُغلقت النافذة بسبب تسجيل الخروج (للعودة إلى شاشة الدخول).</summary>
        private bool _logoutRequested;

        public bool LogoutRequested
        {
            get { return _logoutRequested; }
        }

        // ---------------- عرض صفحة داخل Panel ----------------

        /// <summary>
        /// يعرض أي صفحة ترث ChildFormBase داخل منطقة المحتوى.
        /// المعامل من نوع الأب، فيمكن تمرير أي صفحة (تعدد الأشكال).
        /// </summary>
        private void ShowPage(ChildFormBase page, Button navButton)
        {
            if (_currentPage != null)
            {
                pnlContent.Controls.Remove(_currentPage);
                _currentPage.Close();
                _currentPage.Dispose();
            }

            page.TopLevel = false;                       // ضروري لوضع Form داخل Panel
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            page.Show();

            _currentPage = page;
            Text = "Currency Converter Application | " + _session.CurrentUser + " | " + page.PageTitle;
            HighlightButton(navButton);
        }

        private void HighlightButton(Button active)
        {
            foreach (Button button in _navButtons)
                button.BackColor = button == active ? Theme.SidebarActive : Theme.Sidebar;
        }

        private void OpenConverter(string fromCode, string toCode)
        {
            ShowPage(new ConverterForm(_currencyService, _session.Favorites, fromCode, toCode), btnConvert);
        }

        // ---------------- أحداث القائمة ----------------

        private void MainForm_Shown(object sender, EventArgs e)
        {
            ShowPage(new HomeForm(_currencyService, _session.CurrentUser), btnHome);

            if (_startupResult != null && _startupResult.HasErrors)
            {
                StringBuilder message = new StringBuilder();
                message.AppendLine(string.Format("تم تحميل {0} ملف بنجاح.", _startupResult.SuccessCount));
                message.AppendLine("تعذر تحميل بعض الملفات:");
                foreach (string error in _startupResult.Errors)
                    message.AppendLine("• " + error);
                Msg.Warn(message.ToString(), "تحميل ملفات الأسعار");
            }
        }

        private void BtnToggle_Click(object sender, EventArgs e)
        {
            _collapsed = !_collapsed;
            pnlSidebar.Width = _collapsed ? SidebarCollapsedWidth : SidebarExpandedWidth;

            foreach (Button button in _navButtons.Concat(new[] { btnToggle }))
            {
                string fullText = (string)button.Tag;
                // عند الطي يبقى الرمز فقط (أول جزء قبل المسافة)
                button.Text = _collapsed ? fullText.Split(' ')[0] : fullText;
                button.TextAlign = _collapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
                button.Padding = _collapsed ? Padding.Empty : new Padding(0, 0, 12, 0);
            }
        }

        private void BtnHome_Click(object sender, EventArgs e)
        {
            ShowPage(new HomeForm(_currencyService, _session.CurrentUser), btnHome);
        }

        private void BtnRates_Click(object sender, EventArgs e)
        {
            ShowPage(new RatesForm(_currencyService), btnRates);
        }

        private void BtnConvert_Click(object sender, EventArgs e)
        {
            OpenConverter(null, null);
        }

        private void BtnFavorites_Click(object sender, EventArgs e)
        {
            FavoritesForm page = new FavoritesForm(_session.Favorites);
            // عند اختيار زوج من المفضلة نفتح شاشة التحويل بالعملتين.
            // BeginInvoke يؤجل التنقل حتى ينتهي حدث النقر، لأن صفحة المفضلة ستُغلق أثناء التنقل
            page.UsePairRequested += (from, to) => BeginInvoke(new Action(() => OpenConverter(from, to)));
            ShowPage(page, btnFavorites);
        }

        private void BtnTrend_Click(object sender, EventArgs e)
        {
            ShowPage(new TrendForm(_currencyService), btnTrend);
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (!Msg.Confirm("هل تريد تسجيل الخروج؟\nسيتم مسح قائمة المفضلة.", "تسجيل الخروج"))
                return;

            _session.Logout();          // إنهاء الجلسة ومسح المفضلة
            _logoutRequested = true;
            Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // إغلاق البرنامج ينهي الجلسة أيضاً (المفضلة مؤقتة)
            if (!_logoutRequested)
                _session.Logout();
        }
    }
}
