using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Globalization;
using CurrencyConverter.Interfaces;
using CurrencyConverter.Services;
using CurrencyConverter.UI;

namespace CurrencyConverter.Views
{
    /// <summary>
    /// شاشة التحويل بأحدث الأسعار. الحساب نفسه في CurrencyService (عبر الواجهة ICurrencyConverter)
    /// والشاشة تقرأ المدخلات وتعرض الناتج فقط. لا يوجد سجل للتحويلات.
    /// </summary>
    public partial class ConverterForm : ChildFormBase
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private readonly CurrencyService _currencyService;
        private readonly ICurrencyConverter _converter;
        private readonly FavoritesService _favorites;
        private bool _suspendUpdates; // لمنع إعادة الحساب أثناء التعبئة أو التبديل

        public ConverterForm(CurrencyService currencyService, FavoritesService favorites,
                             string fromCode = null, string toCode = null)
        {
            InitializeComponent();
            _currencyService = currencyService;
            _converter = currencyService;  // نفس الكائن عبر الواجهة
            _favorites = favorites;

            Theme.StylePrimaryButton(btnSwap);
            Theme.StylePrimaryButton(btnConvert);
            Theme.StylePrimaryButton(btnFavorite);

            LoadCurrencies(fromCode, toCode);
        }

        public override string PageTitle
        {
            get { return "تحويل العملات"; }
        }

        private void LoadCurrencies(string fromCode, string toCode)
        {
            _suspendUpdates = true;

            List<string> codes = _currencyService.GetLatestCodes();
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();
            foreach (string code in codes)
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            if (codes.Count == 0)
            {
                lblLatestDate.Text = "لا توجد أسعار محمّلة.";
                SetInputsEnabled(false);
                ShowStatus("استورد ملفات الأسعار أولاً من شاشة أسعار العملات.", true);
                _suspendUpdates = false;
                return;
            }

            lblLatestDate.Text = string.Format("أحدث تاريخ للأسعار: {0:yyyy-MM-dd}", _currencyService.LastDate);
            SelectCode(cmbFrom, fromCode ?? "USD", 0);
            SelectCode(cmbTo, toCode ?? "ILS", codes.Count > 1 ? 1 : 0);

            // إذا كان الزوج المطلوب غير متوفر في أحدث يوم نُعلم المستخدم
            if ((fromCode != null && !codes.Contains(fromCode)) || (toCode != null && !codes.Contains(toCode)))
                ShowStatus(string.Format("الزوج {0} ← {1} غير متوفر بالكامل في أحدث الأسعار.", fromCode, toCode), true);

            _suspendUpdates = false;
            UpdateResult(false);
        }

        private static void SelectCode(ComboBox combo, string code, int fallbackIndex)
        {
            int index = combo.Items.IndexOf(code);
            combo.SelectedIndex = index >= 0 ? index : fallbackIndex;
        }

        private void SetInputsEnabled(bool enabled)
        {
            cmbFrom.Enabled = cmbTo.Enabled = txtAmount.Enabled = enabled;
            btnSwap.Enabled = btnConvert.Enabled = btnFavorite.Enabled = enabled;
        }

        // ---------------- قراءة المبلغ والتحقق منه ----------------

        /// <summary>يقرأ المبلغ ويقبل الأرقام العربية (٠-٩) والفاصلة العشرية العربية.</summary>
        private bool TryReadAmount(out decimal amount, out string error)
        {
            amount = 0m;
            string text = NormalizeDigits(txtAmount.Text.Trim());

            if (text.Length == 0)
            {
                error = "أدخل المبلغ المراد تحويله.";
                return false;
            }

            if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, Inv, out amount))
            {
                error = "المبلغ يجب أن يكون رقماً صحيحاً (مثال: 100 أو 25.5).";
                return false;
            }

            if (amount < 0)
            {
                error = "المبلغ يجب ألا يكون سالباً.";
                return false;
            }

            error = null;
            return true;
        }

        private static string NormalizeDigits(string text)
        {
            char[] chars = text.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (chars[i] >= '٠' && chars[i] <= '٩') chars[i] = (char)('0' + (chars[i] - '٠'));
                else if (chars[i] == '٫') chars[i] = '.';
            }
            return new string(chars);
        }

        // ---------------- الحساب والعرض ----------------

        /// <summary>يحسب الناتج ويعرضه. showErrors = true عند الضغط على زر تحويل (رسالة منبثقة).</summary>
        private bool UpdateResult(bool showErrors)
        {
            if (_suspendUpdates) return false;

            string from = cmbFrom.SelectedItem as string;
            string to = cmbTo.SelectedItem as string;

            if (from == null || to == null)
                return Fail("اختر العملتين.", showErrors);

            decimal amount;
            string error;
            if (!TryReadAmount(out amount, out error))
                return Fail(error, showErrors);

            try
            {
                decimal unitRate = _converter.GetUnitRate(from, to);
                decimal result = _converter.Convert(amount, from, to);

                txtResult.Text = result.ToString("0.0000", Inv) + " " + to;
                lblUnitRate.Text = "1 " + from + " = " + unitRate.ToString("0.000000", Inv) + " " + to;
                ShowStatus(string.Empty, false);
                return true;
            }
            catch (OverflowException)
            {
                return Fail("المبلغ كبير جداً.", showErrors);
            }
            catch (Exception ex)
            {
                return Fail(ex.Message, showErrors);
            }
        }

        private bool Fail(string message, bool showPopup)
        {
            txtResult.Text = string.Empty;
            lblUnitRate.Text = string.Empty;
            ShowStatus(message, true);
            if (showPopup) Msg.Warn(message);
            return false;
        }

        private void ShowStatus(string message, bool isError)
        {
            lblStatus.ForeColor = isError ? Theme.Error : Theme.Success;
            lblStatus.Text = message;
        }

        // ---------------- الأحداث ----------------

        /// <summary>تحديث النتيجة تلقائياً عند تغيير أي مدخل.</summary>
        private void Input_Changed(object sender, EventArgs e)
        {
            UpdateResult(false);
        }

        private void BtnConvert_Click(object sender, EventArgs e)
        {
            UpdateResult(true);
        }

        private void BtnSwap_Click(object sender, EventArgs e)
        {
            _suspendUpdates = true;
            int fromIndex = cmbFrom.SelectedIndex;
            cmbFrom.SelectedIndex = cmbTo.SelectedIndex;
            cmbTo.SelectedIndex = fromIndex;
            _suspendUpdates = false;

            UpdateResult(false); // إعادة الحساب بعد التبديل
        }

        private void BtnFavorite_Click(object sender, EventArgs e)
        {
            string from = cmbFrom.SelectedItem as string;
            string to = cmbTo.SelectedItem as string;

            if (from == null || to == null)
            {
                Msg.Warn("اختر العملتين أولاً.");
                return;
            }

            if (from == to)
            {
                Msg.Warn("لا يمكن إضافة زوج من نفس العملة إلى المفضلة.");
                return;
            }

            // تُحفظ العملتان فقط (بدون المبلغ أو الناتج أو التاريخ)
            if (_favorites.Add(from, to))
                ShowStatus(string.Format("تمت إضافة الزوج {0} ← {1} إلى المفضلة.", from, to), false);
            else
                Msg.Info(string.Format("الزوج {0} ← {1} موجود مسبقاً في المفضلة.", from, to), "المفضلة");
        }

        /// <summary>السماح بالأرقام والنقطة العشرية فقط داخل حقل المبلغ.</summary>
        private void TxtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;
            if (char.IsControl(c) || char.IsDigit(c)) return;

            bool isSeparator = c == '.' || c == '٫';
            bool hasSeparator = txtAmount.Text.IndexOf('.') >= 0 || txtAmount.Text.IndexOf('٫') >= 0;
            if (isSeparator && !hasSeparator) return;

            e.Handled = true; // رفض أي حرف آخر (ومنه إشارة السالب)
        }
    }
}
