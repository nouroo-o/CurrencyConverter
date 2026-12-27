using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.UI
{
    internal sealed class HistoryPage : AppPage
    {
        private readonly ICurrencyService service;
        private readonly ComboBox currency = Theme.Combo();
        private readonly DateTimePicker from = Picker();
        private readonly DateTimePicker to = Picker();
        private readonly Button show = Theme.Button("عرض الرسم", true);
        private readonly RateChart chart = new RateChart();
        private readonly Label minimum = Metric();
        private readonly Label maximum = Metric();
        private readonly Label count = Metric();
        private readonly Label status = Theme.Label("", 10, false, Theme.Muted);
        private bool datesSet;

        public HistoryPage(ICurrencyService service)
            : base("التحليل التاريخي", "تتبّع سعر العملة مقابل 1 USD في الفترة التي تحددها.")
        {
            this.service = service;
            var card = Theme.Card(1, 7);
            Theme.Rows(card, 73, 46, 8, -1, 8, 46, 28);
            var filters = Theme.Table(3, 2);
            Theme.Rows(filters, 28, 45);
            for (int i = 0; i < 3; i++) filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            Theme.Field(filters, 2, 0, "العملة", currency);
            Theme.Field(filters, 1, 0, "من تاريخ", from);
            Theme.Field(filters, 0, 0, "إلى تاريخ", to);
            card.Controls.Add(filters, 0, 0);
            var actions = Theme.Actions();
            Theme.AddAction(actions, show, 144);
            card.Controls.Add(actions, 0, 1);
            chart.Dock = DockStyle.Fill;
            card.Controls.Add(chart, 0, 3);
            var metrics = Theme.Table(5, 1);
            for (int i = 0; i < 5; i++) metrics.ColumnStyles.Add(i % 2 == 0
                ? new ColumnStyle(SizeType.Percent, 100f / 3) : new ColumnStyle(SizeType.Absolute, 10));
            metrics.Controls.Add(maximum, 0, 0);
            metrics.Controls.Add(minimum, 2, 0);
            metrics.Controls.Add(count, 4, 0);
            card.Controls.Add(metrics, 0, 5);
            card.Controls.Add(status, 0, 6);
            show.Click += (sender, e) => DrawHistory();
            currency.SelectedIndexChanged += (sender, e) => ClearChart();
            from.ValueChanged += (sender, e) => ClearChart();
            to.ValueChanged += (sender, e) => ClearChart();
            ClearChart();
            Put(card);
        }

        public override void OnOpened()
        {
            string previous = currency.SelectedItem as string;
            currency.Items.Clear();
            foreach (string code in service.HistoryCurrencies()) currency.Items.Add(code);
            if (currency.Items.Count > 0)
            {
                currency.SelectedItem = previous ?? "ILS";
                if (currency.SelectedIndex < 0) currency.SelectedIndex = 0;
            }
            List<DateTime> dates = service.Dates();
            if (!datesSet && dates.Count > 0)
            {
                from.Value = SafeDate(from, dates[dates.Count - 1]);
                to.Value = SafeDate(to, dates[0]);
                datesSet = true;
            }
            show.Enabled = currency.Enabled = currency.Items.Count > 0;
            ClearChart();
            if (!show.Enabled) SetStatus("لا توجد أسعار لعملات أخرى غير الدولار ضمن البيانات.", true);
        }

        private static Label Metric()
        {
            var label = Theme.Label("", 11, true, Theme.Accent);
            label.BackColor = Theme.Blush;
            label.Padding = new Padding(8, 0, 13, 0);
            label.Resize += (sender, e) => label.Region = new System.Drawing.Region(Soft.Round(new Rectangle(0, 0, label.Width, label.Height), 13));
            return label;
        }

        private static DateTimePicker Picker()
        {
            return new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MM-yyyy", Font = Theme.Font(11),
                RightToLeft = RightToLeft.Yes, RightToLeftLayout = true, CalendarForeColor = Theme.Text, CalendarTitleBackColor = Theme.Wine,
                CalendarTitleForeColor = Color.White
            };
        }

        private static DateTime SafeDate(DateTimePicker picker, DateTime date)
        {
            return date < picker.MinDate ? picker.MinDate : date > picker.MaxDate ? picker.MaxDate : date;
        }

        private void DrawHistory()
        {
            ClearChart();
            string code = currency.SelectedItem as string;
            try
            {
                var series = service.Analyze(code, from.Value, to.Value);
                chart.SetSeries(code, from.Value.Date, to.Value.Date, series);
                count.Text = "عدد الأيام: " + series.Points.Count;
                if (series.Points.Count == 0)
                {
                    SetStatus("لا توجد بيانات لهذه العملة ضمن الفترة المحددة.", true);
                    return;
                }
                minimum.Text = "أدنى سعر: " + Theme.Number(series.Minimum.Value, "F4");
                maximum.Text = "أعلى سعر: " + Theme.Number(series.Maximum.Value, "F4");
                if (series.MissingDays > 0)
                    SetStatus("بيانات غير متوفرة لعدد " + series.MissingDays + " يوم ضمن الفترة. تُترك هذه الأيام بلا نقاط.", true);
                else SetStatus("يعرض الرسم سعر " + code + " مقابل 1 USD.", false);
            }
            catch (ArgumentException ex) { SetStatus(ex.Message, true); }
        }

        private void ClearChart()
        {
            chart.SetSeries(null, DateTime.Today, DateTime.Today, null);
            count.Text = "عدد الأيام: غير متاح";
            minimum.Text = "أدنى سعر: غير متاح";
            maximum.Text = "أعلى سعر: غير متاح";
            SetStatus("حدد العملة والفترة، ثم اضغط على عرض الرسم.", false);
        }

        private void SetStatus(string text, bool warning)
        {
            status.Text = text;
            status.ForeColor = warning ? Theme.Warning : Theme.Muted;
        }
    }
}
