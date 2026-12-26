using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverter.Services;
using CurrencyConverter.UI;

namespace CurrencyConverter.Views
{
    /// <summary>
    /// شاشة أزواج التحويل المفضلة (مؤقتة في الذاكرة).
    /// عند اختيار زوج تطلق الحدث UsePairRequested، والشاشة الرئيسية تفتح شاشة التحويل به.
    /// </summary>
    public partial class FavoritesForm : ChildFormBase
    {
        private readonly FavoritesService _favorites;

        public FavoritesForm(FavoritesService favorites)
        {
            InitializeComponent();
            _favorites = favorites;

            Theme.StylePrimaryButton(btnUse);
            Theme.StylePrimaryButton(btnDelete);
            Theme.StyleGrid(grid);
            colFrom.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);

            RefreshGrid();
        }

        /// <summary>حدث يُطلق عند طلب استخدام زوج: (من عملة، إلى عملة).</summary>
        public event Action<string, string> UsePairRequested;

        public override string PageTitle
        {
            get { return "المفضلة"; }
        }

        private void RefreshGrid()
        {
            // List جديدة لبيانات الجدول في كل تحديث
            List<Tuple<string, string>> rows = new List<Tuple<string, string>>(_favorites.Pairs);
            grid.DataSource = null;
            grid.DataSource = rows;

            bool hasRows = rows.Count > 0;
            btnUse.Enabled = hasRows;
            btnDelete.Enabled = hasRows;
            lblHint.Text = hasRows
                ? "انقر نقراً مزدوجاً على الصف لاستخدام الزوج     |     عدد الأزواج: " + rows.Count
                : "لا توجد أزواج مفضلة بعد. أضفها من شاشة تحويل العملات بزر «إضافة للمفضلة».";
        }

        private Tuple<string, string> GetSelectedPair()
        {
            if (grid.CurrentRow == null) return null;
            return grid.CurrentRow.DataBoundItem as Tuple<string, string>;
        }

        private void UsePair(Tuple<string, string> pair)
        {
            if (pair == null)
            {
                Msg.Warn("اختر زوجاً من الجدول أولاً.");
                return;
            }
            Action<string, string> handler = UsePairRequested;
            if (handler != null)
                handler(pair.Item1, pair.Item2);
        }

        private void BtnUse_Click(object sender, EventArgs e)
        {
            UsePair(GetSelectedPair());
        }

        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // تجاهل النقر المزدوج على رؤوس الأعمدة (RowIndex = -1)
            if (e.RowIndex < 0) return;
            UsePair(grid.Rows[e.RowIndex].DataBoundItem as Tuple<string, string>);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            Tuple<string, string> pair = GetSelectedPair();
            if (pair == null)
            {
                Msg.Warn("اختر زوجاً لحذفه.");
                return;
            }

            _favorites.Remove(pair.Item1, pair.Item2);
            RefreshGrid();
        }
    }
}
