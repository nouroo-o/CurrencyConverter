using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CurrencyConverter.Models;

namespace CurrencyConverter.UI
{
    internal sealed class RateChart : Control
    {
        private string code;
        private DateTime start;
        private DateTime end;
        private RateSeries series;
        private readonly ToolTip tip = new ToolTip();
        private readonly List<KeyValuePair<PointF, RatePoint>> markers = new List<KeyValuePair<PointF, RatePoint>>();
        private RatePoint hover;

        public RateChart()
        {
            BackColor = Theme.Face;
            RightToLeft = RightToLeft.No;
            AccessibleName = "رسم أسعار العملة حسب التاريخ";
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        public void SetSeries(string code, DateTime start, DateTime end, RateSeries series)
        {
            this.code = code;
            this.start = start;
            this.end = end;
            this.series = series;
            hover = null;
            tip.SetToolTip(this, null);
            AccessibleDescription = series == null ? "لم تُحدد بيانات للرسم بعد." : "عدد النقاط: " + series.Points.Count;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            markers.Clear();
            var panel = new Rectangle(1, 1, Width - 3, Height - 3);
            Soft.Fill(g, panel, 14, Color.FromArgb(249, 243, 238));
            Soft.Border(g, panel, 14, Color.FromArgb(226, 211, 202));
            if (series == null || series.Points.Count == 0 || Width < 180 || Height < 110)
            {
                string empty = series == null ? "سيظهر الرسم هنا" : "لا توجد نقاط لعرضها";
                TextRenderer.DrawText(g, empty, Theme.Font(12, true), ClientRectangle, Theme.Muted, Color.FromArgb(249, 243, 238),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.RightToLeft);
                return;
            }
            decimal min = series.Minimum.Value;
            decimal max = series.Maximum.Value;
            decimal spread = max - min;
            var plot = Rectangle.FromLTRB(90, 32, Width - 52, Height - 36);
            int span = (end - start).Days;
            using (var grid = new Pen(Theme.Line))
            using (var axis = new Pen(Theme.Muted))
            using (var line = new Pen(Theme.Accent, 3f))
            using (var area = new LinearGradientBrush(new Rectangle(plot.Left, plot.Top - 1, plot.Width, plot.Height + 2),
                Color.FromArgb(90, Theme.AccentLight), Color.FromArgb(8, Theme.AccentLight), LinearGradientMode.Vertical))
            {
                TextRenderer.DrawText(g, code + " / 1 USD", Theme.Font(10, true), new Point(plot.Left, 8), Theme.Accent);
                int levels = spread == 0 ? 0 : 4;
                for (int i = 0; i <= levels; i++)
                {
                    decimal fraction = levels == 0 ? 0.5m : (decimal)i / levels;
                    int y = plot.Bottom - (int)(plot.Height * fraction);
                    g.DrawLine(grid, plot.Left, y, plot.Right, y);
                    decimal value = min + spread * fraction;
                    string label = Theme.Number(value, value < 0.0001m || value >= 100000m ? "0.###E+0" : "F4");
                    TextRenderer.DrawText(g, label, Theme.Font(9), new Rectangle(0, y - 9, plot.Left - 6, 18),
                        Theme.Muted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
                g.DrawLine(axis, plot.Left, plot.Top, plot.Left, plot.Bottom);
                g.DrawLine(axis, plot.Left, plot.Bottom, plot.Right, plot.Bottom);
                DrawDates(g, plot, span);
                RatePoint last = null;
                PointF previous = PointF.Empty;
                foreach (RatePoint point in series.Points)
                {
                    float x = plot.Left + (span == 0 ? plot.Width / 2f : (float)(point.Date - start).Days / span * plot.Width);
                    float y = plot.Bottom - (spread == 0 ? plot.Height / 2f : (float)((point.Rate - min) / spread) * plot.Height);
                    var position = new PointF(x, y);
                    // لا نصل نقطتين إذا كانت بيانات أحد الأيام بينهما مفقودة.
                    if (last != null && (point.Date - last.Date).Days == 1)
                    {
                        g.FillPolygon(area, new[] { previous, position, new PointF(x, plot.Bottom), new PointF(previous.X, plot.Bottom) });
                        g.DrawLine(line, previous, position);
                    }
                    markers.Add(new KeyValuePair<PointF, RatePoint>(position, point));
                    previous = position;
                    last = point;
                }
                foreach (var marker in markers) DrawPoint(g, marker.Key);
            }
        }

        private static void DrawPoint(Graphics g, PointF at)
        {
            using (var shade = new SolidBrush(Color.FromArgb(45, 60, 10, 30)))
                g.FillEllipse(shade, at.X - 6, at.Y - 3, 13, 13);
            using (var body = new SolidBrush(Theme.Wine))
                g.FillEllipse(body, at.X - 6, at.Y - 6, 12, 12);
            using (var shine = new SolidBrush(Color.FromArgb(200, 250, 214, 150)))
                g.FillEllipse(shine, at.X - 3, at.Y - 4, 5, 5);
        }

        private void DrawDates(Graphics g, Rectangle plot, int span)
        {
            int intervals = Math.Min(span, Math.Max(1, plot.Width / 108));
            for (int i = 0; i <= intervals; i++)
            {
                int day = intervals == 0 ? 0 : (int)Math.Round((double)i * span / intervals);
                int x = plot.Left + (span == 0 ? plot.Width / 2 : (int)((double)day * plot.Width / span));
                TextRenderer.DrawText(g, Theme.Date(start.AddDays(day)), Theme.Font(9),
                    new Rectangle(x - 50, plot.Bottom + 8, 100, 20), Theme.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            RatePoint point = null;
            foreach (var marker in markers)
                if (Math.Abs(e.X - marker.Key.X) <= 6 && Math.Abs(e.Y - marker.Key.Y) <= 6)
                {
                    point = marker.Value;
                    break;
                }
            if (point == hover) return;
            hover = point;
            tip.SetToolTip(this, point == null ? null : Theme.Date(point.Date) + "    " + Theme.Number(point.Rate, "F4") + " " + code);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) tip.Dispose();
            base.Dispose(disposing);
        }
    }
}
