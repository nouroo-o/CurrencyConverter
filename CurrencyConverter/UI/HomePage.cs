using System.Drawing;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.UI
{
    internal sealed class HomePage : AppPage
    {
        private readonly ICurrencyService service;
        private readonly Label data = Theme.Label("", 12, true);

        public HomePage(ICurrencyService service) : base("الرئيسية", "لوحة متابعة أسعار الصرف والتحويلات اليومية")
        {
            this.service = service;
            var stack = Theme.Table(1, 6);
            Theme.Rows(stack, 166, 8, 132, 4, 132, -1);
            var hero = new BrandPanel(20) { Dock = DockStyle.Fill, Margin = Padding.Empty, Coins = true };
            var intro = Theme.Table(1, 3);
            // اللوحة ترسم العملات في يسارها، فنُبقي النص بعيداً عنها.
            intro.Padding = new Padding(232, 18, 30, 16);
            intro.BackColor = Color.Transparent;
            Theme.Rows(intro, 30, 52, 36);
            intro.Controls.Add(Theme.Label("لوحة العمل", 10, true, Color.FromArgb(246, 205, 126)), 0, 0);
            intro.Controls.Add(Theme.Label("أهلاً بك، Admin", 23, true, Color.White), 0, 1);
            intro.Controls.Add(data, 0, 2);
            hero.Controls.Add(intro);
            stack.Controls.Add(hero, 0, 0);
            stack.Controls.Add(Tiles("أسعار العملات", "اختر تاريخاً لعرض الأسعار أو استورد ملفات JSON جديدة.",
                "تحويل العملات", "حوّل بين عملتين باستخدام أحدث أسعار متاحة.", Glyph.Coins, Glyph.Swap), 0, 2);
            stack.Controls.Add(Tiles("المفضلة", "احفظ أزواج العملات التي تستخدمها كثيراً في هذه الجلسة.",
                "التحليل التاريخي", "قارن أسعار عملة واحدة خلال فترة وحدّد أدنى وأعلى سعر.", Glyph.Star, Glyph.Chart), 0, 4);
            data.ForeColor = Color.FromArgb(244, 222, 226);
            Put(stack);
        }

        public override void OnOpened()
        {
            var latest = service.Latest;
            data.Text = latest == null ? "لا توجد أسعار محفوظة. استورد ملفات JSON من قسم أسعار العملات."
                : "أحدث بيانات  " + Theme.Date(latest.Date) + "   |   عدد العملات: " + latest.Rates.Count;
        }

        private static Control Tiles(string right, string rightDetail, string left, string leftDetail, Glyph rightIcon, Glyph leftIcon)
        {
            var row = Theme.Table(3, 1);
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 8));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            row.Controls.Add(Tile(left, leftDetail, leftIcon), 0, 0);
            row.Controls.Add(Tile(right, rightDetail, rightIcon), 2, 0);
            return row;
        }

        private static Control Tile(string title, string detail, Glyph icon)
        {
            var card = Theme.Card(2, 2);
            card.Padding = new Padding(18, 16, 18, 18);
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62));
            Theme.Rows(card, 34, -1);
            var badge = new Badge(icon);
            card.Controls.Add(badge, 1, 0);
            card.SetRowSpan(badge, 2);
            card.Controls.Add(Theme.Label(title, 15, true, Theme.Wine), 0, 0);
            var label = Theme.Label(detail, 10, false, Theme.Muted);
            label.AutoEllipsis = false;
            label.TextAlign = ContentAlignment.TopRight;
            card.Controls.Add(label, 0, 1);
            return card;
        }
    }
}
