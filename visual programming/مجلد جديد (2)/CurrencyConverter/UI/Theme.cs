using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.UI
{
    /// <summary>ألوان وخطوط موحدة لكل الشاشات، وتنسيق جاهز للأزرار والجداول.</summary>
    internal static class Theme
    {
        public static readonly Color Sidebar = Color.FromArgb(27, 54, 93);
        public static readonly Color SidebarActive = Color.FromArgb(46, 109, 164);
        public static readonly Color SidebarHover = Color.FromArgb(38, 74, 120);
        public static readonly Color Primary = Color.FromArgb(37, 99, 155);
        public static readonly Color PrimaryHover = Color.FromArgb(30, 82, 130);
        public static readonly Color Background = Color.FromArgb(244, 246, 249);
        public static readonly Color TextDark = Color.FromArgb(38, 50, 66);
        public static readonly Color TextMuted = Color.FromArgb(110, 120, 135);
        public static readonly Color Success = Color.FromArgb(25, 125, 70);
        public static readonly Color Error = Color.FromArgb(190, 40, 40);
        public static readonly Color GridAlt = Color.FromArgb(242, 246, 251);
        public static readonly Color GridSelect = Color.FromArgb(214, 230, 247);

        public const string FontName = "Segoe UI";

        public static void StylePrimaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = PrimaryHover;
            button.BackColor = Primary;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        /// <summary>جدول للقراءة فقط: لا تعديل، لا صفوف فارغة، لا أعمدة تلقائية.</summary>
        public static void StyleGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AllowUserToOrderColumns = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(225, 230, 236);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 38;
            grid.RowTemplate.Height = 34;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Sidebar;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Sidebar;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font(FontName, 10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.Font = new Font(FontName, 10.5F);
            grid.DefaultCellStyle.ForeColor = TextDark;
            grid.DefaultCellStyle.SelectionBackColor = GridSelect;
            grid.DefaultCellStyle.SelectionForeColor = TextDark;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.AlternatingRowsDefaultCellStyle.BackColor = GridAlt;

            foreach (DataGridViewColumn column in grid.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
        }
    }
}
