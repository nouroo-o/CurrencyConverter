using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.UI
{
    internal sealed class RatesPage : AppPage
    {
        private readonly ICurrencyService service;
        private readonly ComboBox dates = Theme.Combo();
        private readonly DataGridView grid = Theme.Grid("الرمز", "العملة", "سعر الصرف لكل دولار");
        private readonly Label count = Theme.Label("عدد العملات: 0", 11, true, Theme.Accent);
        private readonly Label status = Theme.Label("", 10, false, Theme.Muted);
        private readonly List<DateTime> available = new List<DateTime>();
        private readonly ImportReport startup;
        private bool shownStartupWarnings;

        public RatesPage(ICurrencyService service, ImportReport startup)
            : base("أسعار العملات اليومية", "اختر تاريخاً لعرض سعر كل عملة مقابل دولار أمريكي واحد.")
        {
            this.service = service;
            this.startup = startup;
            var card = Theme.Card(1, 6);
            Theme.Rows(card, 28, 44, 7, -1, 30, 23);
            var above = Theme.Table(3, 2);
            Theme.Rows(above, 28, 44);
            above.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            above.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 15));
            above.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 189));
            Theme.Field(above, 2, 0, "تاريخ الأسعار", dates);
            var import = Theme.Button("استيراد", true);
            import.Anchor = AnchorStyles.Left;
            import.Width = 130;
            import.Height = 44;
            import.Margin = Padding.Empty;
            import.Click += ImportFiles;
            above.Controls.Add(import, 0, 1);
            card.Controls.Add(above, 0, 0);
            card.SetRowSpan(above, 2);
            grid.Columns[0].FillWeight = 55;
            grid.Columns[1].FillWeight = 100;
            grid.Columns[2].FillWeight = 112;
            grid.AccessibleName = "جدول أسعار العملات";
            card.Controls.Add(grid, 0, 3);
            card.Controls.Add(count, 0, 4);
            card.Controls.Add(status, 0, 5);
            dates.SelectedIndexChanged += (sender, e) => ShowDate();
            Put(card);
        }

        public override void OnOpened()
        {
            RefreshDates(SelectedDate);
            if (!shownStartupWarnings && startup != null && startup.Errors.Count > 0)
            {
                shownStartupWarnings = true;
                BeginInvoke((Action)(() => Notice(SummarizeErrors(startup.Errors))));
            }
        }

        private DateTime? SelectedDate
        {
            get
            {
                int index = dates.SelectedIndex;
                return index >= 0 && index < available.Count ? available[index] : (DateTime?)null;
            }
        }

        private void RefreshDates(DateTime? preferred)
        {
            dates.BeginUpdate();
            dates.Items.Clear();
            available.Clear();
            available.AddRange(service.Dates());
            foreach (DateTime date in available) dates.Items.Add(Theme.Date(date));
            int index = preferred.HasValue ? available.IndexOf(preferred.Value) : -1;
            if (available.Count > 0) dates.SelectedIndex = index >= 0 ? index : 0;
            dates.EndUpdate();
            dates.Enabled = available.Count > 0;
            ShowDate();
        }

        private void ShowDate()
        {
            grid.Rows.Clear();
            DateTime? selected = SelectedDate;
            RateDay day = selected.HasValue ? service.RatesOn(selected.Value) : null;
            if (day == null)
            {
                count.Text = "عدد العملات: 0";
                status.Text = "لا توجد أسعار. اضغط على استيراد لإضافة ملفات JSON.";
                return;
            }

            var rows = day.CurrencyCodes().Select(code => new object[]
            {
                code, CurrencyNames.ArabicName(code), Theme.Number(day.Rates[code], "F4")
            }).ToList();
            foreach (object[] row in rows) grid.Rows.Add(row);
            grid.ClearSelection();
            count.Text = "عدد العملات: " + rows.Count;
            status.Text = "تاريخ البيانات: " + Theme.Date(day.Date);
        }

        private void ImportFiles(object sender, EventArgs e)
        {
            using (var picker = new OpenFileDialog())
            {
                picker.Filter = "ملفات أسعار JSON (*.json)|*.json";
                picker.Title = "استيراد ملفات أسعار العملات";
                picker.Multiselect = true;
                picker.CheckFileExists = true;
                if (picker.ShowDialog(this) != DialogResult.OK) return;
                ImportReport report = service.Import(picker.FileNames);
                RefreshDates(report.Loaded > 0 && service.Latest != null ? (DateTime?)service.Latest.Date : SelectedDate);
                string message = "عدد الملفات التي تم استيرادها: " + report.Loaded;
                if (report.Errors.Count > 0) message += Environment.NewLine + Environment.NewLine + SummarizeErrors(report.Errors);
                Notice(message);
            }
        }

        private static string SummarizeErrors(List<string> errors)
        {
            string message = String.Join(Environment.NewLine, errors.Take(8));
            if (errors.Count > 8) message += Environment.NewLine + "أخطاء أخرى: " + (errors.Count - 8);
            return message;
        }
    }
}
