using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;
using CurrencyConverter.Views;

namespace CurrencyConverter
{
    internal static class Program
    {
        /// <summary>
        /// نقطة البداية: تحميل الأسعار مرة واحدة، ثم حلقة (دخول ← شاشة رئيسية).
        /// عند تسجيل الخروج نعود لشاشة الدخول، وعند الإغلاق ينتهي البرنامج.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // تنسيق ثابت للأرقام والتواريخ مهما كانت لغة Windows
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            JsonRateRepository repository = new JsonRateRepository();
            CurrencyService currencyService = new CurrencyService(repository);
            SessionService session = new SessionService();

            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            ImportResult startupResult = currencyService.LoadFromFolder(dataFolder);

            while (true)
            {
                using (LoginForm login = new LoginForm(session))
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                using (MainForm main = new MainForm(currencyService, session, startupResult))
                {
                    main.ShowDialog();
                    if (!main.LogoutRequested)
                        return;
                }

                startupResult = null;
            }
        }
    }
}
