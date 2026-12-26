using System;
using System.Collections.Generic;
using System.Globalization;
using CurrencyConverter.Models;
using CurrencyConverter.Services;
using CurrencyConverter.UI;

namespace CurrencyConverter.Views
{
    /// <summary>
    /// تحليل تغير سعر الدولار مقابل عملة خلال فترة يحددها المستخدم:
    /// رسم بياني خطي + عدد الأيام وأدنى وأعلى سعر والمتوسط.
    /// </summary>
    public partial class TrendForm : ChildFormBase
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private readonly CurrencyService _currencyService;

        public TrendForm(CurrencyService currencyService)
        {
            InitializeComponent();
            _currencyService = currencyService;
            Theme.StylePrimaryButton(btnDraw);
            LoadInputs();
        }

        public override string PageTitle
        {
            get { return "التحليل التاريخي"; }
        }

        private void LoadInputs()
        {
            // العملات المتوفرة باستثناء USD
            foreach (string code in _currencyService.GetAllCodes(excludeUsd: true))
                cmbCurrency.Items.Add(code);

            if (!_currencyService.HasData || cmbCurrency.Items.Count == 0)
            {
                btnDraw.Enabled = false;
                chart.Clear("لا توجد أسعار محمّلة لعرض التحليل.");
                lblSummary.Text = "لا توجد بيانات.";
                return;
            }

            int ils = cmbCurrency.Items.IndexOf("ILS");
            cmbCurrency.SelectedIndex = ils >= 0 ? ils : 0;

            // الفترة الافتراضية = كل الأيام المتوفرة
            dtpFrom.Value = _currencyService.FirstDate.Value;
            dtpTo.Value = _currencyService.LastDate.Value;

            DrawChart(false);
        }

        private void BtnDraw_Click(object sender, EventArgs e)
        {
            DrawChart(true);
        }

        private void DrawChart(bool showMessages)
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;
            string code = cmbCurrency.SelectedItem as string;

            if (code == null)
            {
                Msg.Warn("اختر العملة.");
                return;
            }

            if (from > to)
            {
                Msg.Warn("تاريخ البداية يجب أن يكون قبل تاريخ النهاية أو مساوياً له.");
                dtpFrom.Focus();
                return;
            }

            // استخراج النقاط الموجودة فعلاً داخل الفترة (بدون اختلاق قيم للأيام الناقصة)
            List<TrendPoint> points = _currencyService.GetTrend(code, from, to);

            if (points.Count == 0)
            {
                chart.Clear("لا توجد بيانات للعملة في هذه الفترة.");
                lblSummary.ForeColor = Theme.Error;
                lblSummary.Text = string.Format("لا توجد أسعار لـ {0} بين {1:yyyy-MM-dd} و {2:yyyy-MM-dd}.", code, from, to);
                if (showMessages)
                    Msg.Warn("لا توجد بيانات للعملة " + code + " في الفترة المختارة.");
                return;
            }

            chart.SetData(points, code);

            TrendSummary summary = TrendSummary.Create(points);
            lblSummary.ForeColor = Theme.TextDark;
            lblSummary.Text =
                "عدد الأيام: " + summary.Count + "   |   " +
                "أدنى: " + summary.Min.ToString("0.0000", Inv) + "   |   " +
                "أعلى: " + summary.Max.ToString("0.0000", Inv) + "   |   " +
                "المتوسط: " + summary.Average.ToString("0.0000", Inv);
        }
    }
}
