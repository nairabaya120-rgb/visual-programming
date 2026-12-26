using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;
using System.Text;
using CurrencyConverter.Models;
using CurrencyConverter.Services;
using CurrencyConverter.UI;

namespace CurrencyConverter.Views
{
    /// <summary>شاشة استعراض أسعار أي يوم متاح، واستيراد ملفات JSON إضافية.</summary>
    public partial class RatesForm : ChildFormBase
    {
        private readonly CurrencyService _currencyService;

        public RatesForm(CurrencyService currencyService)
        {
            InitializeComponent();
            _currencyService = currencyService;

            Theme.StylePrimaryButton(btnImport);
            Theme.StyleGrid(grid);

            // عرض السعر بأربع منازل عشرية
            colRate.DefaultCellStyle.Format = "0.0000";
            colRate.DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;
            colCode.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);

            LoadDates(null);
        }

        public override string PageTitle
        {
            get { return "أسعار العملات"; }
        }

        /// <summary>تعبئة قائمة التواريخ من الأرشيف، واختيار تاريخ محدد أو أحدث تاريخ.</summary>
        private void LoadDates(DateTime? dateToSelect)
        {
            cmbDates.Items.Clear();
            foreach (DateTime date in _currencyService.Dates)
                cmbDates.Items.Add(date);

            if (cmbDates.Items.Count == 0)
            {
                grid.DataSource = null;
                lblInfo.ForeColor = Theme.Error;
                lblInfo.Text = "لا توجد أسعار محمّلة. استخدم زر «استيراد JSON» لإضافة ملفات الأسعار.";
                return;
            }

            int index = cmbDates.Items.Count - 1; // أحدث تاريخ افتراضياً
            if (dateToSelect.HasValue)
            {
                int found = cmbDates.Items.IndexOf(dateToSelect.Value.Date);
                if (found >= 0) index = found;
            }
            cmbDates.SelectedIndex = index; // يستدعي SelectedIndexChanged تلقائياً
        }

        /// <summary>تنسيق عرض عناصر DateTime داخل ComboBox بصيغة yyyy-MM-dd.</summary>
        private void CmbDates_Format(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is DateTime)
                e.Value = ((DateTime)e.ListItem).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        private void CmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDates.SelectedItem is DateTime)
                ShowRates((DateTime)cmbDates.SelectedItem);
        }

        private void ShowRates(DateTime date)
        {
            try
            {
                List<CurrencyRate> rows = _currencyService.GetRatesTable(date);
                grid.DataSource = rows;
                lblInfo.ForeColor = Theme.TextMuted;
                lblInfo.Text = string.Format("عدد العملات: {0}     |     تاريخ البيانات: {1:yyyy-MM-dd}", rows.Count, date);
            }
            catch (Exception ex)
            {
                grid.DataSource = null;
                lblInfo.ForeColor = Theme.Error;
                lblInfo.Text = "تعذر عرض الأسعار: " + ex.Message;
            }
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "اختر ملف أو أكثر من ملفات الأسعار";
                dialog.Filter = "ملفات JSON (*.json)|*.json";
                dialog.Multiselect = true;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                ImportResult result = _currencyService.Import(dialog.FileNames);

                StringBuilder message = new StringBuilder();
                message.AppendLine("ملفات جديدة: " + result.AddedCount);
                message.AppendLine("ملفات حُدّثت (نفس التاريخ): " + result.ReplacedCount);

                if (result.HasErrors)
                {
                    message.AppendLine();
                    message.AppendLine("ملفات مرفوضة: " + result.Errors.Count);
                    foreach (string error in result.Errors)
                        message.AppendLine("• " + error);
                }

                if (result.SuccessCount == 0)
                    Msg.Error(message.ToString(), "فشل الاستيراد");
                else if (result.HasErrors)
                    Msg.Warn(message.ToString(), "نتيجة الاستيراد");
                else
                    Msg.Info(message.ToString(), "تم الاستيراد");

                // تحديث قائمة التواريخ وعرض آخر يوم تم استيراده
                DateTime? current = cmbDates.SelectedItem as DateTime?;
                LoadDates(result.LastLoadedDate ?? current);
            }
        }
    }
}
