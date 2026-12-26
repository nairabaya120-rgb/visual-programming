using System;
using System.Windows.Forms;
using CurrencyConverter.Interfaces;
using CurrencyConverter.UI;

namespace CurrencyConverter.Views
{
    /// <summary>
    /// شاشة تسجيل الدخول: تمنع الوصول للنظام قبل التحقق.
    /// عند النجاح تُغلق بالنتيجة DialogResult.OK، وعند إغلاقها دون نجاح ينتهي البرنامج.
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly IAuthenticator _auth;

        public LoginForm(IAuthenticator auth)
        {
            InitializeComponent();
            _auth = auth;
            Theme.StylePrimaryButton(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblStatus.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                Msg.Warn("يرجى إدخال اسم المستخدم وكلمة المرور.");
                (string.IsNullOrWhiteSpace(txtUser.Text) ? txtUser : txtPassword).Focus();
                return;
            }

            if (_auth.Login(txtUser.Text, txtPassword.Text))
            {
                DialogResult = DialogResult.OK; // يغلق النافذة ويفتح الشاشة الرئيسية
                return;
            }

            // فشل الدخول: رسالة مناسبة + مسح كلمة المرور
            lblStatus.Text = "اسم المستخدم أو كلمة المرور غير صحيحة";
            Msg.Error("اسم المستخدم أو كلمة المرور غير صحيحة.\nحاول مرة أخرى.", "فشل تسجيل الدخول");
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }
}
