using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.UI
{
    internal sealed class MainForm : Form
    {
        private readonly TableLayoutPanel layout = Theme.Table(2, 2);
        private readonly Panel content = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        private readonly Label menuTitle = Theme.Label("القائمة", 15, true, Color.FromArgb(246, 205, 126));
        private readonly Label footer = Theme.Label("الأسعار محفوظة محلياً", 9, false, Color.FromArgb(214, 176, 186));
        private readonly SessionFavorites favorites;
        private readonly List<NavigationItem> navigation = new List<NavigationItem>();
        private readonly ConversionPage conversion;
        private SoftButton logout;
        private NavigationItem selected;
        private bool collapsed;

        public MainForm(ICurrencyService service, SessionFavorites favorites, ImportReport startup)
        {
            this.favorites = favorites;
            Text = "نظام تحويل العملات";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Dpi;
            MinimumSize = new Size(960, 670);
            ClientSize = new Size(1100, 720);
            BackColor = Theme.Canvas;

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 224));
            Theme.Rows(layout, 64, -1);
            layout.Controls.Add(BuildBar(), 0, 0);
            layout.SetColumnSpan(layout.GetControlFromPosition(0, 0), 2);
            layout.Controls.Add(content, 0, 1);
            conversion = new ConversionPage(service, favorites);
            AddPage("الرئيسية", Glyph.Home, new HomePage(service));
            AddPage("أسعار العملات", Glyph.Coins, new RatesPage(service, startup));
            AddPage("تحويل العملات", Glyph.Swap, conversion);
            AddPage("المفضلة", Glyph.Star, new FavoritesPage(favorites, UsePair));
            AddPage("التحليل التاريخي", Glyph.Chart, new HistoryPage(service));
            layout.Controls.Add(BuildMenu(), 1, 1);
            Controls.Add(layout);
            Open(navigation[0]);
            FormClosed += (sender, e) => this.favorites.Clear();
        }

        public bool SignedOut { get; private set; }

        private Control BuildBar()
        {
            var bar = Theme.Table(2, 1);
            bar.BackColor = Theme.Face;
            bar.Padding = new Padding(26, 0, 28, 3);
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            var tag = Theme.Label("وضع العمل دون اتصال", 10, true, Theme.Accent);
            tag.TextAlign = ContentAlignment.MiddleCenter;
            tag.BackColor = Theme.Blush;
            tag.Dock = DockStyle.None;
            tag.Anchor = AnchorStyles.Left;
            tag.Size = new Size(180, 32);
            bar.Controls.Add(tag, 0, 0);
            bar.Controls.Add(Theme.Label("نظام تحويل العملات", 15, true, Theme.Wine), 1, 0);
            tag.Resize += (sender, e) => tag.Region = new System.Drawing.Region(Soft.Round(new Rectangle(0, 0, tag.Width, tag.Height), 16));
            tag.Size = new Size(184, 32);
            bar.Paint += (sender, e) =>
            {
                for (int i = 0; i < 4; i++)
                    using (var shade = new Pen(Color.FromArgb(40 - i * 9, 90, 40, 45)))
                        e.Graphics.DrawLine(shade, 0, bar.Height - 4 + i, bar.Width, bar.Height - 4 + i);
            };
            return bar;
        }

        private Control BuildMenu()
        {
            var menu = Theme.Table(2, 10);
            menu.Padding = new Padding(10, 14, 10, 15);
            menu.BackColor = Color.Transparent;
            menu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 46));
            menu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Theme.Rows(menu, 48, 10, 54, 54, 54, 54, 54, -1, 54, 29);
            var toggle = SideButton("☰");
            toggle.Glyph = Glyph.Menu;
            toggle.IconOnly = true;
            toggle.AccessibleName = "طي أو توسيع القائمة";
            toggle.Click += (sender, e) => ToggleMenu();
            menu.Controls.Add(toggle, 0, 0);
            menu.Controls.Add(menuTitle, 1, 0);
            for (int i = 0; i < navigation.Count; i++)
            {
                menu.Controls.Add(navigation[i].Button, 0, i + 2);
                menu.SetColumnSpan(navigation[i].Button, 2);
            }
            logout = SideButton("تسجيل الخروج");
            logout.Glyph = Glyph.Exit;
            logout.AccessibleName = "تسجيل الخروج";
            logout.Click += (sender, e) => { SignedOut = true; Close(); };
            menu.Controls.Add(logout, 0, 8);
            menu.SetColumnSpan(logout, 2);
            menu.Controls.Add(footer, 0, 9);
            menu.SetColumnSpan(footer, 2);
            toggle.AccessibleDescription = "يعرض رموز الأقسام فقط في الوضع المطوي";

            var side = new BrandPanel(0) { Dock = DockStyle.Fill, Margin = Padding.Empty };
            side.Controls.Add(menu);
            return side;
        }

        private void AddPage(string title, Glyph glyph, AppPage page)
        {
            var item = new NavigationItem { Title = title, Page = page, Button = SideButton(title) };
            item.Button.Glyph = glyph;
            item.Button.AccessibleName = title;
            item.Button.Click += (sender, e) => Open(item);
            navigation.Add(item);
        }

        private static SoftButton SideButton(string text)
        {
            return new SoftButton(ButtonKind.Navigation)
            {
                Text = text, Font = Theme.Font(12, true), RightToLeft = RightToLeft.Yes,
                Dock = DockStyle.Fill, Margin = new Padding(0, 1, 0, 1)
            };
        }

        private void ToggleMenu()
        {
            collapsed = !collapsed;
            layout.ColumnStyles[1].Width = collapsed ? 70 : 224;
            menuTitle.Visible = footer.Visible = !collapsed;
            foreach (NavigationItem item in navigation) item.Button.IconOnly = collapsed;
            logout.IconOnly = collapsed;
        }

        private void Open(NavigationItem item)
        {
            if (selected != item)
            {
                if (selected != null) selected.Button.Selected = false;
                content.Controls.Clear();
                content.Controls.Add(item.Page);
                selected = item;
                item.Button.Selected = true;
            }
            item.Page.OnOpened();
        }

        private void UsePair(string from, string to)
        {
            Open(navigation.First(item => item.Page == conversion));
            conversion.SelectPair(from, to);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                foreach (NavigationItem item in navigation) item.Page.Dispose();
            base.Dispose(disposing);
        }

        private sealed class NavigationItem
        {
            public string Title;
            public SoftButton Button;
            public AppPage Page;
        }
    }
}
