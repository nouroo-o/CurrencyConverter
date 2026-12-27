using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CurrencyConverter.UI
{
    // أدوات الرسم التي تعطي العناصر شكلها المجسّم: زوايا دائرية وظلال وتدرّج لوني.
    internal static class Soft
    {
        public static GraphicsPath Round(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = Math.Max(2, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void Fill(Graphics g, Rectangle r, int radius, Color color)
        {
            using (var path = Round(r, radius))
            using (var brush = new SolidBrush(color))
                g.FillPath(brush, path);
        }

        public static void Gradient(Graphics g, Rectangle r, int radius, Color top, Color bottom)
        {
            if (r.Width < 1 || r.Height < 1) return;
            var area = new Rectangle(r.X, r.Y - 1, r.Width, r.Height + 2);
            using (var path = Round(r, radius))
            using (var brush = new LinearGradientBrush(area, top, bottom, LinearGradientMode.Vertical))
                g.FillPath(brush, path);
        }

        public static void Border(Graphics g, Rectangle r, int radius, Color color, float width = 1f)
        {
            using (var path = Round(r, radius))
            using (var pen = new Pen(color, width))
                g.DrawPath(pen, path);
        }

        // الظل عبارة عن عدة طبقات شفافة، كل واحدة أكبر قليلاً من التي قبلها.
        public static void Shadow(Graphics g, Rectangle r, int radius, int depth)
        {
            for (int i = depth; i >= 1; i--)
            {
                var layer = new Rectangle(r.X - i + 1, r.Y - i / 2 + 2, r.Width + (i - 1) * 2, r.Height + i);
                Fill(g, layer, radius + i, Color.FromArgb(9, 88, 40, 45));
            }
        }

        public static Color Lighten(Color color, int amount)
        {
            return Color.FromArgb(color.A, Math.Min(255, color.R + amount), Math.Min(255, color.G + amount),
                Math.Min(255, color.B + amount));
        }

        public static void Coin(Graphics g, int x, int y, int size, string symbol)
        {
            int face = size * 62 / 100;
            int depth = Math.Max(5, size / 9);
            using (var shade = new SolidBrush(Color.FromArgb(55, 20, 0, 10)))
                g.FillEllipse(shade, x + 4, y + depth + 8, size, face);
            using (var edge = new SolidBrush(Color.FromArgb(158, 112, 48)))
            {
                g.FillEllipse(edge, x, y + depth, size, face);
                g.FillRectangle(edge, x, y + face / 2, size, depth);
            }
            var top = new Rectangle(x, y, size, face);
            using (var gold = new LinearGradientBrush(top, Color.FromArgb(252, 226, 158), Color.FromArgb(201, 150, 70), 55f))
                g.FillEllipse(gold, top);
            using (var ring = new Pen(Color.FromArgb(150, 255, 244, 205), 1.6f))
                g.DrawEllipse(ring, x + size / 10, y + face / 10, size - size / 5, face - face / 5);
            using (var ink = new SolidBrush(Theme.Wine))
            using (var font = new Font(Theme.FontName, size / 4f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString(symbol, font, ink, top, center);
        }
    }

    internal enum Glyph { None, Home, Coins, Swap, Star, Chart, Menu, Exit }

    internal static class Glyphs
    {
        public static void Draw(Graphics g, Glyph glyph, Rectangle r, Color color)
        {
            float x = r.X, y = r.Y, s = r.Width;
            using (var pen = new Pen(color, Math.Max(1.6f, s / 11f)))
            {
                pen.StartCap = pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                Func<float, float, PointF> at = (a, b) => new PointF(x + a * s, y + b * s);
                switch (glyph)
                {
                    case Glyph.Home:
                        g.DrawLines(pen, new[] { at(0.08f, 0.48f), at(0.5f, 0.1f), at(0.92f, 0.48f) });
                        g.DrawLines(pen, new[] { at(0.2f, 0.4f), at(0.2f, 0.9f), at(0.8f, 0.9f), at(0.8f, 0.4f) });
                        break;
                    case Glyph.Coins:
                        g.DrawEllipse(pen, x + s * 0.12f, y + s * 0.1f, s * 0.76f, s * 0.26f);
                        g.DrawLine(pen, at(0.12f, 0.23f), at(0.12f, 0.77f));
                        g.DrawLine(pen, at(0.88f, 0.23f), at(0.88f, 0.77f));
                        g.DrawArc(pen, x + s * 0.12f, y + s * 0.37f, s * 0.76f, s * 0.26f, 0, 180);
                        g.DrawArc(pen, x + s * 0.12f, y + s * 0.64f, s * 0.76f, s * 0.26f, 0, 180);
                        break;
                    case Glyph.Swap:
                        g.DrawLine(pen, at(0.08f, 0.32f), at(0.9f, 0.32f));
                        g.DrawLines(pen, new[] { at(0.68f, 0.12f), at(0.9f, 0.32f), at(0.68f, 0.52f) });
                        g.DrawLine(pen, at(0.1f, 0.7f), at(0.92f, 0.7f));
                        g.DrawLines(pen, new[] { at(0.32f, 0.5f), at(0.1f, 0.7f), at(0.32f, 0.9f) });
                        break;
                    case Glyph.Star:
                        var points = new PointF[10];
                        for (int i = 0; i < 10; i++)
                        {
                            double angle = -Math.PI / 2 + i * Math.PI / 5;
                            float length = i % 2 == 0 ? 0.48f : 0.21f;
                            points[i] = at(0.5f + (float)Math.Cos(angle) * length, 0.53f + (float)Math.Sin(angle) * length);
                        }
                        g.DrawPolygon(pen, points);
                        break;
                    case Glyph.Chart:
                        g.DrawLines(pen, new[] { at(0.1f, 0.1f), at(0.1f, 0.9f), at(0.92f, 0.9f) });
                        g.DrawLines(pen, new[] { at(0.26f, 0.68f), at(0.45f, 0.44f), at(0.62f, 0.56f), at(0.88f, 0.2f) });
                        break;
                    case Glyph.Menu:
                        for (int i = 0; i < 3; i++) g.DrawLine(pen, at(0.12f, 0.24f + i * 0.26f), at(0.88f, 0.24f + i * 0.26f));
                        break;
                    case Glyph.Exit:
                        g.DrawLines(pen, new[] { at(0.55f, 0.1f), at(0.88f, 0.1f), at(0.88f, 0.9f), at(0.55f, 0.9f) });
                        g.DrawLine(pen, at(0.1f, 0.5f), at(0.64f, 0.5f));
                        g.DrawLines(pen, new[] { at(0.3f, 0.3f), at(0.1f, 0.5f), at(0.3f, 0.7f) });
                        break;
                }
            }
        }
    }

    internal enum ButtonKind { Primary, Secondary, Navigation }

    internal sealed class SoftButton : Button
    {
        private readonly ButtonKind kind;
        private bool hover;
        private bool pressed;
        private bool selected;
        private bool iconOnly;

        public SoftButton(ButtonKind kind)
        {
            this.kind = kind;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.Opaque, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
        }

        public Glyph Glyph { get; set; }

        public bool Selected
        {
            get { return selected; }
            set { selected = value; Invalidate(); }
        }

        public bool IconOnly
        {
            get { return iconOnly; }
            set { iconOnly = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { pressed = e.Button == MouseButtons.Left; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Space) { pressed = true; Invalidate(); } base.OnKeyDown(e); }
        protected override void OnKeyUp(KeyEventArgs e) { pressed = false; Invalidate(); base.OnKeyUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        // الخلفية الشفافة تجعل ويندوز يرسم عناصر أخرى داخل الزر، فنرسم الخلفية بأنفسنا.
        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Surface.PaintUnder(this, g, ClientRectangle);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var face = new Rectangle(3, 2, Width - 7, Height - 8);
            if (pressed) face.Offset(0, 2);
            Color ink;

            if (kind == ButtonKind.Navigation)
            {
                ink = Color.FromArgb(246, 226, 228);
                if (selected)
                {
                    Soft.Shadow(g, face, 12, pressed ? 2 : 4);
                    Soft.Gradient(g, face, 12, Color.FromArgb(250, 222, 160), Color.FromArgb(220, 172, 93));
                    ink = Theme.WineDeep;
                }
                else if (hover)
                    Soft.Fill(g, face, 12, Color.FromArgb(pressed ? 50 : 30, 255, 255, 255));
            }
            else if (!Enabled)
            {
                Soft.Fill(g, face, 11, Color.FromArgb(226, 216, 211));
                ink = Color.FromArgb(143, 128, 128);
            }
            else
            {
                bool primary = kind == ButtonKind.Primary;
                Color top = primary ? Theme.AccentLight : Color.White;
                Color bottom = primary ? Theme.Accent : Color.FromArgb(244, 234, 228);
                if (hover) { top = Soft.Lighten(top, 14); bottom = Soft.Lighten(bottom, 10); }
                if (!pressed) Soft.Shadow(g, face, 11, hover ? 5 : 3);
                Soft.Gradient(g, face, 11, pressed ? bottom : top, bottom);
                Soft.Border(g, face, 11, primary ? Theme.Wine : Color.FromArgb(218, 200, 192));
                ink = primary ? Color.White : Theme.Wine;
            }

            if (Focused && ShowFocusCues)
                Soft.Border(g, Rectangle.Inflate(face, -3, -3), 8, Color.FromArgb(150, ink));

            var text = new Rectangle(face.X + 6, face.Y, face.Width - 12, face.Height);
            if (Glyph != Glyph.None)
            {
                int left = iconOnly ? face.X + (face.Width - 17) / 2 : face.Right - 31;
                Glyphs.Draw(g, Glyph, new Rectangle(left, face.Y + (face.Height - 17) / 2, 17, 17), ink);
                text = new Rectangle(face.X + 6, face.Y, face.Width - 46, face.Height);
            }
            if (iconOnly) return;

            using (var brush = new SolidBrush(ink))
            using (var format = new StringFormat(StringFormatFlags.DirectionRightToLeft | StringFormatFlags.NoWrap))
            {
                format.LineAlignment = StringAlignment.Center;
                // في الكتابة من اليمين تكون Near هي الحافة اليمنى.
                format.Alignment = kind == ButtonKind.Navigation ? StringAlignment.Near : StringAlignment.Center;
                g.DrawString(Text, Font, brush, text, format);
            }
        }
    }

    // بطاقة بيضاء مرتفعة عن الخلفية.
    internal sealed class SoftCard : TableLayoutPanel
    {
        public SoftCard()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Theme.Face;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (var brush = new SolidBrush(Surface.ParentColor(this)))
                g.FillRectangle(brush, ClientRectangle);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var face = new Rectangle(6, 3, Width - 13, Height - 13);
            Soft.Shadow(g, face, 18, 6);
            Soft.Fill(g, face, 18, Theme.Face);
            Soft.Border(g, face, 18, Color.FromArgb(235, 224, 216));
        }
    }

    // حقل غائر قليلاً يوضع داخله مربع النص أو القائمة.
    internal sealed class InputWell : Panel
    {
        private readonly Control input;

        public InputWell(Control input)
        {
            this.input = input;
            DoubleBuffered = true;
            ResizeRedraw = true;
            Height = 40;
            Margin = Padding.Empty;
            Controls.Add(input);
            var box = input as TextBox;
            if (box != null) box.BorderStyle = BorderStyle.None;
            input.Enter += (sender, e) => Invalidate();
            input.Leave += (sender, e) => Invalidate();
            Click += (sender, e) => input.Focus();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (input != null)
                input.SetBounds(11, (Height - input.Height) / 2, Width - 22, input.Height);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(1, 1, Width - 3, Height - 3);
            Soft.Fill(g, r, 11, Color.FromArgb(214, 196, 188));
            Soft.Fill(g, new Rectangle(r.X + 1, r.Y + 3, r.Width - 2, r.Height - 3), 10, input.BackColor);
            Soft.Border(g, r, 11, input.ContainsFocus ? Theme.Accent : Color.FromArgb(218, 202, 194), input.ContainsFocus ? 2f : 1f);
        }
    }

    // دائرة مجسّمة تحمل رمز القسم في الصفحة الرئيسية.
    internal sealed class Badge : Control
    {
        private readonly Glyph glyph;

        public Badge(Glyph glyph)
        {
            this.glyph = glyph;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque, true);
            Dock = DockStyle.Fill;
            Margin = Padding.Empty;
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Surface.PaintUnder(this, g, ClientRectangle);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var circle = new Rectangle((Width - 46) / 2, 2, 46, 46);
            Soft.Shadow(g, circle, 23, 5);
            Soft.Gradient(g, circle, 23, Theme.AccentLight, Theme.Wine);
            Glyphs.Draw(g, glyph, new Rectangle(circle.X + 12, circle.Y + 12, 22, 22), Color.FromArgb(252, 228, 172));
        }
    }

    // خلفية العنصر الحقيقية: لون الأب، أو تدرّج اللوحة التي يحملها. ترسم كاملة قبل أي شيء آخر.
    internal static class Surface
    {
        public static void Paint(Control control, Graphics g, Rectangle area)
        {
            PaintArea(control, control, g, area);
        }

        // للعناصر التي لا لون لها بنفسها (الأزرار والشارات): خلفية الأب.
        public static void PaintUnder(Control control, Graphics g, Rectangle area)
        {
            PaintArea(control, control.Parent, g, area);
        }

        private static void PaintArea(Control control, Control from, Graphics g, Rectangle area)
        {
            BrandPanel brand = Ancestor(control);
            if (brand != null)
            {
                brand.PaintBehind(g, control, area);
                return;
            }
            using (var brush = new SolidBrush(from == null ? Theme.Canvas : ColorOf(from)))
                g.FillRectangle(brush, area);
        }

        public static Color ParentColor(Control control)
        {
            return control.Parent == null ? Theme.Canvas : ColorOf(control.Parent);
        }

        private static Color ColorOf(Control control)
        {
            for (Control current = control; current != null; current = current.Parent)
            {
                Color color = current.BackColor;
                if (color.A == 255) return color;
            }
            return Theme.Canvas;
        }

        private static BrandPanel Ancestor(Control control)
        {
            for (Control current = control.Parent; current != null; current = current.Parent)
            {
                var brand = current as BrandPanel;
                if (brand != null) return brand;
            }
            return null;
        }
    }

    internal sealed class BrandPanel : Panel
    {
        private readonly int radius;

        public BrandPanel(int radius)
        {
            this.radius = radius;
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Theme.Wine;
        }

        public bool Coins { get; set; }

        private Rectangle Face()
        {
            return radius > 0 ? new Rectangle(6, 3, Width - 13, Height - 11) : new Rectangle(0, 0, Width, Height);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            PaintBackground(e.Graphics, ClientRectangle);
        }

        // ترسم خلفية اللوحة كاملة (اللون والظل والتدرّج) داخل المساحة المطلوبة.
        private void PaintBackground(Graphics g, Rectangle area)
        {
            if (Width < 20 || Height < 20) return;
            GraphicsState state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(Surface.ParentColor(this)))
                g.FillRectangle(brush, area);
            var face = Face();
            if (radius > 0) Soft.Shadow(g, face, radius, 6);
            PaintFace(g, face);
            if (Coins) PaintCoins(g);
            g.Restore(state);
        }

        // ترسم خلفية اللوحة تحت عنصر داخلها بنفس موضعه، حتى لا يظهر فرق لون أو بقايا رسم.
        public void PaintBehind(Graphics g, Control child, Rectangle area)
        {
            if (Width < 20 || Height < 20) return;
            Point offset = Point.Empty;
            for (Control current = child; current != null && current != this; current = current.Parent)
                offset.Offset(current.Left, current.Top);
            GraphicsState state = g.Save();
            g.TranslateTransform(-offset.X, -offset.Y);
            PaintBackground(g, new Rectangle(offset.X, offset.Y, area.Width, area.Height));
            g.Restore(state);
        }

        private void PaintFace(Graphics g, Rectangle face)
        {
            Soft.Gradient(g, face, radius, Color.FromArgb(128, 43, 76), Theme.WineDeep);

            using (var clip = Soft.Round(face, radius))
            {
                var state = g.Save();
                g.SetClip(clip, CombineMode.Intersect);
                using (var glow = new SolidBrush(Color.FromArgb(18, 255, 214, 190)))
                {
                    g.FillEllipse(glow, face.Left - 90, face.Bottom - 120, 240, 240);
                    g.FillEllipse(glow, face.Left + 60, face.Top - 110, 190, 190);
                }
                g.Restore(state);
            }
        }

        private void PaintCoins(Graphics g)
        {
            // على اللوحة العريضة تكون العملات في اليسار، وعلى لوحة الدخول في الأسفل.
            bool wide = Width > Height;
            int x = wide ? 42 : Width / 2 - 92;
            int y = wide ? Height / 2 - 42 : Height - 140;
            Soft.Coin(g, x + 112, y - 8, 62, "€");
            Soft.Coin(g, x, y + 40, 72, "₪");
            Soft.Coin(g, x + 46, y + 4, 96, "$");
        }
    }

    // حاويات ترسم خلفيتها بنفسها بدل الشفافية التي تخلط رسم العناصر الأخرى.
    internal sealed class SurfaceTable : TableLayoutPanel
    {
        public SurfaceTable()
        {
            SetStyle(ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Surface.Paint(this, e.Graphics, ClientRectangle);
        }
    }

    internal sealed class SurfaceFlow : FlowLayoutPanel
    {
        public SurfaceFlow()
        {
            SetStyle(ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Surface.Paint(this, e.Graphics, ClientRectangle);
        }
    }
}
