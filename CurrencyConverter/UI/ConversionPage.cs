using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.UI
{
    internal sealed class ConversionPage : AppPage
    {
        private readonly ICurrencyService service;
        private readonly SessionFavorites favorites;
        private readonly ComboBox from = Theme.Combo();
        private readonly ComboBox to = Theme.Combo();
        private readonly TextBox amount = Theme.TextBox();
        private readonly TextBox result = Theme.TextBox(true);
        private readonly Button convert = Theme.Button("تحويل", true);
        private readonly Button swap = Theme.Button("تبديل العملات");
        private readonly Button favorite = Theme.Button("إضافة للمفضلة");
        private readonly Label latest = Theme.Label("", 12, true, Theme.Accent);
        private readonly Label unit = Theme.Label("", 14, true, Theme.Accent);
        private readonly Label status = Theme.Label("", 10, false, Theme.Warning);
        private bool updating;

        public ConversionPage(ICurrencyService service, SessionFavorites favorites)
            : base("تحويل العملات", "التحويل يعتمد على أحدث يوم في أرشيف الأسعار.")
        {
            this.service = service;
            this.favorites = favorites;
            var stack = Theme.Table(1, 2);
            Theme.Rows(stack, 410, -1);
            var card = Theme.Card(3, 10);
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 12));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            Theme.Rows(card, 36, 8, 28, 48, 28, 48, 12, 48, 46, 34);
            Span(card, latest, 0);
            Theme.Field(card, 2, 2, "من عملة", from);
            Theme.Field(card, 0, 2, "إلى عملة", to);
            Theme.Field(card, 2, 4, "المبلغ", amount);
            Theme.Field(card, 0, 4, "المبلغ بعد التحويل", result);
            result.TabStop = false;
            amount.MaxLength = 42;
            var actions = Theme.Actions();
            Theme.AddAction(actions, convert, 124);
            Theme.AddAction(actions, swap, 154);
            Theme.AddAction(actions, favorite, 154);
            Span(card, actions, 7);
            unit.RightToLeft = RightToLeft.No;
            unit.BackColor = Theme.Blush;
            unit.Padding = new Padding(10, 0, 13, 0);
            unit.Margin = new Padding(8, 3, 8, 3);
            unit.Resize += (sender, e) => unit.Region = new System.Drawing.Region(Soft.Round(new Rectangle(0, 0, unit.Width, unit.Height), 12));
            Span(card, unit, 8);
            Span(card, status, 9);
            from.SelectedIndexChanged += (sender, e) => Recalculate(false);
            to.SelectedIndexChanged += (sender, e) => Recalculate(false);
            amount.TextChanged += (sender, e) => Recalculate(false);
            amount.KeyPress += FilterAmount;
            amount.KeyDown += (sender, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                Recalculate(true);
            };
            convert.Click += (sender, e) => Recalculate(true);
            swap.Click += (sender, e) => ExchangeCurrencies();
            favorite.Click += (sender, e) => SaveFavorite();
            stack.Controls.Add(card, 0, 0);
            Put(stack);
        }

        public override void OnOpened()
        {
            string oldFrom = from.SelectedItem as string;
            string oldTo = to.SelectedItem as string;
            RateDay day = service.Latest;
            updating = true;
            from.Items.Clear();
            to.Items.Clear();
            if (day != null)
            {
                foreach (string code in day.CurrencyCodes()) { from.Items.Add(code); to.Items.Add(code); }
                from.SelectedItem = oldFrom ?? "USD";
                to.SelectedItem = oldTo ?? "ILS";
                if (from.SelectedIndex < 0) from.SelectedIndex = 0;
                if (to.SelectedIndex < 0) to.SelectedIndex = to.Items.Count > 1 ? 1 : 0;
            }
            updating = false;
            from.Enabled = to.Enabled = amount.Enabled = convert.Enabled = swap.Enabled = favorite.Enabled = day != null;
            latest.Text = "أحدث تاريخ للأسعار: " + (day == null ? "غير متاح" : Theme.Date(day.Date));
            Recalculate(false);
        }

        public void SelectPair(string start, string end)
        {
            if (!from.Items.Contains(start) || !to.Items.Contains(end))
            {
                Notice("هذا الزوج غير متاح في أحدث ملف للأسعار.");
                return;
            }
            updating = true;
            from.SelectedItem = start;
            to.SelectedItem = end;
            amount.Clear();
            updating = false;
            Recalculate(false);
            amount.Focus();
        }

        private static void Span(TableLayoutPanel table, Control control, int row)
        {
            table.Controls.Add(control, 0, row);
            table.SetColumnSpan(control, 3);
        }

        private void ExchangeCurrencies()
        {
            updating = true;
            int start = from.SelectedIndex;
            from.SelectedIndex = to.SelectedIndex;
            to.SelectedIndex = start;
            updating = false;
            Recalculate(false);
        }

        private void SaveFavorite()
        {
            if (from.SelectedIndex < 0 || to.SelectedIndex < 0) return;
            bool added = favorites.Add((string)from.SelectedItem, (string)to.SelectedItem);
            SetStatus(added ? "تمت إضافة زوج العملات إلى المفضلة." : "هذا الزوج موجود في المفضلة بالفعل.", !added);
        }

        private void SetStatus(string message, bool warning)
        {
            status.ForeColor = warning ? Theme.Warning : Theme.Accent;
            status.Text = message;
        }

        private void Recalculate(bool requested)
        {
            if (updating) return;
            result.Clear();
            unit.Text = "";
            SetStatus("", false);
            RateDay day = service.Latest;
            if (day == null)
            {
                SetStatus("لا توجد أسعار متاحة. استورد ملف أسعار أولاً.", true);
                return;
            }
            string start = from.SelectedItem as string;
            string end = to.SelectedItem as string;
            if (start == null || end == null)
            {
                if (requested) SetStatus("اختر عملة المصدر والوجهة.", true);
                return;
            }
            try
            {
                decimal rate = service.GetRate(day, start, end);
                unit.Text = "1 " + start + " = " + Theme.Number(rate, "F6") + " " + end;
                decimal value;
                if (!TryAmount(amount.Text, out value))
                {
                    if (requested || amount.TextLength > 0)
                        SetStatus("أدخل مبلغاً رقمياً أكبر من صفر، مثل 100 أو 25.50.", true);
                    return;
                }
                decimal total = service.ConvertAmount(day, start, end, value);
                if (total == 0m) throw new OverflowException();
                result.Text = Theme.Number(total, total < 0.01m ? "0.00##########################" : "0.00");
            }
            catch (ArgumentException ex) { SetStatus(ex.Message, true); }
            catch (OverflowException) { SetStatus("نتيجة التحويل خارج نطاق الأرقام التي يمكن عرضها.", true); }
        }

        private static void FilterAmount(object sender, KeyPressEventArgs e)
        {
            if (Char.IsControl(e.KeyChar)) return;
            var box = (TextBox)sender;
            if (e.KeyChar == '.' || e.KeyChar == '٫')
            {
                string remaining = box.Text.Remove(box.SelectionStart, box.SelectionLength);
                e.Handled = remaining.IndexOfAny(new[] { '.', '٫' }) >= 0;
            }
            else e.Handled = Digit(e.KeyChar) == '\0';
        }

        internal static bool TryAmount(string text, out decimal amount)
        {
            var normalized = new StringBuilder();
            foreach (char c in text.Trim())
            {
                if (c == '.' || c == '٫') normalized.Append('.');
                else
                {
                    char digit = Digit(c);
                    if (digit == '\0') { amount = 0m; return false; }
                    normalized.Append(digit);
                }
            }
            return Decimal.TryParse(normalized.ToString(), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out amount) && amount > 0m;
        }

        private static char Digit(char c)
        {
            if (c >= '0' && c <= '9') return c;
            if (c >= '٠' && c <= '٩') return (char)('0' + c - '٠');
            if (c >= '۰' && c <= '۹') return (char)('0' + c - '۰');
            return '\0';
        }
    }
}
