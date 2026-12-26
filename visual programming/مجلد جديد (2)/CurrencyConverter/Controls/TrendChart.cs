using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;
using CurrencyConverter.Models;

namespace CurrencyConverter.Controls
{
    /// <summary>
    /// رسم بياني خطي مخصص يُرسم يدوياً باستخدام GDI+ (System.Drawing).
    /// لا يحتاج أي مكتبة خارجية، ويعمل مع .NET Framework 4.5.
    /// المحور الأفقي: التاريخ — المحور الرأسي: عدد وحدات العملة لكل دولار.
    /// </summary>
    public class TrendChart : Control
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private List<TrendPoint> _points = new List<TrendPoint>();
        private string _currency = string.Empty;

        public TrendChart()
        {
            // رسم مزدوج (Double Buffering) لمنع الوميض، وإعادة الرسم عند تغيير الحجم
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);
            RightToLeft = RightToLeft.No; // المحاور تُرسم بالاتجاه المعتاد
            EmptyText = "اختر الفترة والعملة ثم اضغط عرض الرسم";
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string EmptyText { get; set; }
        public IReadOnlyList<TrendPoint> Points { get { return _points; } }

        public void SetData(List<TrendPoint> points, string currency)
        {
            _points = points == null ? new List<TrendPoint>() : new List<TrendPoint>(points);
            _points.Sort((a, b) => a.Date.CompareTo(b.Date));
            _currency = currency ?? string.Empty;
            Invalidate();
        }

        public void Clear(string message)
        {
            _points = new List<TrendPoint>();
            EmptyText = message;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(BackColor);

            using (Pen border = new Pen(Color.FromArgb(220, 226, 233)))
                g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);

            if (_points.Count == 0)
            {
                DrawCenteredText(g, EmptyText);
                return;
            }

            // منطقة الرسم داخل الهوامش
            Rectangle plot = new Rectangle(72, 34, Math.Max(10, Width - 72 - 28), Math.Max(10, Height - 34 - 52));

            // نطاق المحور الرأسي مع هامش 10% أعلى وأسفل
            decimal min = _points.Min(p => p.Rate);
            decimal max = _points.Max(p => p.Rate);
            decimal pad = (max - min) * 0.1m;
            if (pad == 0m) pad = max == 0m ? 1m : max * 0.01m;
            double yMin = (double)(min - pad);
            double yMax = (double)(max + pad);

            DrawGridAndYAxis(g, plot, yMin, yMax);

            // تحويل كل نقطة إلى إحداثيات شاشة (المسافة الأفقية حسب الأيام الفعلية)
            DateTime first = _points[0].Date;
            double spanDays = (_points[_points.Count - 1].Date - first).TotalDays;
            PointF[] screen = new PointF[_points.Count];

            for (int i = 0; i < _points.Count; i++)
            {
                float x = spanDays == 0
                    ? plot.Left + plot.Width / 2f
                    : plot.Left + (float)((_points[i].Date - first).TotalDays / spanDays * plot.Width);
                float y = plot.Bottom - (float)(((double)_points[i].Rate - yMin) / (yMax - yMin) * plot.Height);
                screen[i] = new PointF(x, y);
            }

            DrawXAxis(g, plot, screen);

            Color lineColor = Color.FromArgb(37, 99, 155);
            if (screen.Length > 1)
            {
                using (Pen linePen = new Pen(lineColor, 2.5f))
                {
                    linePen.LineJoin = LineJoin.Round;
                    g.DrawLines(linePen, screen);
                }
            }

            // النقاط وقيمها
            int labelStep = Math.Max(1, (int)Math.Ceiling(_points.Count / 12.0));
            using (SolidBrush dot = new SolidBrush(lineColor))
            using (SolidBrush valueBrush = new SolidBrush(Color.FromArgb(70, 80, 95)))
            {
                for (int i = 0; i < screen.Length; i++)
                {
                    g.FillEllipse(Brushes.White, screen[i].X - 5, screen[i].Y - 5, 10, 10);
                    g.FillEllipse(dot, screen[i].X - 4, screen[i].Y - 4, 8, 8);

                    if (i % labelStep == 0 || i == screen.Length - 1)
                    {
                        string value = _points[i].Rate.ToString("0.0000", Inv);
                        SizeF size = g.MeasureString(value, Font);
                        g.DrawString(value, Font, valueBrush, screen[i].X - size.Width / 2, screen[i].Y - size.Height - 6);
                    }
                }
            }

            // عناوين المحاور
            using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(90, 100, 115)))
            using (Font titleFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            {
                g.DrawString(_currency + " / 1 USD", titleFont, titleBrush, 8, 8);
                string xTitle = "Date";
                SizeF xs = g.MeasureString(xTitle, titleFont);
                g.DrawString(xTitle, titleFont, titleBrush, plot.Right - xs.Width, Height - xs.Height - 6);
            }
        }

        private void DrawGridAndYAxis(Graphics g, Rectangle plot, double yMin, double yMax)
        {
            const int steps = 5;
            using (Pen gridPen = new Pen(Color.FromArgb(232, 236, 241)))
            using (Pen axisPen = new Pen(Color.FromArgb(150, 160, 172)))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(100, 110, 125)))
            {
                for (int i = 0; i <= steps; i++)
                {
                    double value = yMin + (yMax - yMin) * i / steps;
                    float y = plot.Bottom - (float)i / steps * plot.Height;
                    g.DrawLine(gridPen, plot.Left, y, plot.Right, y);

                    string label = value.ToString("0.0000", Inv);
                    SizeF size = g.MeasureString(label, Font);
                    g.DrawString(label, Font, textBrush, plot.Left - size.Width - 6, y - size.Height / 2);
                }

                g.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);
                g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);
            }
        }

        private void DrawXAxis(Graphics g, Rectangle plot, PointF[] screen)
        {
            int step = Math.Max(1, (int)Math.Ceiling(_points.Count / 10.0));
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(100, 110, 125)))
            using (Pen tickPen = new Pen(Color.FromArgb(150, 160, 172)))
            {
                for (int i = 0; i < screen.Length; i++)
                {
                    g.DrawLine(tickPen, screen[i].X, plot.Bottom, screen[i].X, plot.Bottom + 4);
                    if (i % step != 0 && i != screen.Length - 1) continue;

                    string label = _points[i].Date.ToString("dd-MM", Inv);
                    SizeF size = g.MeasureString(label, Font);
                    g.DrawString(label, Font, textBrush, screen[i].X - size.Width / 2, plot.Bottom + 7);
                }
            }
        }

        private void DrawCenteredText(Graphics g, string text)
        {
            using (StringFormat format = new StringFormat())
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(120, 130, 145)))
            using (Font font = new Font("Segoe UI", 11F))
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                format.FormatFlags = StringFormatFlags.DirectionRightToLeft;
                g.DrawString(text ?? string.Empty, font, brush, ClientRectangle, format);
            }
        }
    }
}
