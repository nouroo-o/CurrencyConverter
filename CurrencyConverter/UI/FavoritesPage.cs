using System;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.UI
{
    internal sealed class FavoritesPage : AppPage
    {
        private readonly SessionFavorites favorites;
        private readonly Action<string, string> usePair;
        private readonly DataGridView grid = Theme.Grid("من عملة", "إلى عملة");
        private readonly Button use = Theme.Button("استخدام الزوج", true);
        private readonly Button remove = Theme.Button("حذف المحدد");
        private readonly Label status = Theme.Label("", 10, false, Theme.Muted);

        public FavoritesPage(SessionFavorites favorites, Action<string, string> usePair)
            : base("التحويلات المفضلة", "أزواج العملات التي حفظتها في هذه الجلسة.")
        {
            this.favorites = favorites;
            this.usePair = usePair;
            var card = Theme.Card(1, 5);
            Theme.Rows(card, 46, 10, -1, 34, 28);
            var actions = Theme.Actions();
            Theme.AddAction(actions, use, 150);
            Theme.AddAction(actions, remove, 131);
            grid.AccessibleName = "جدول أزواج العملات المفضلة";
            card.Controls.Add(actions, 0, 0);
            card.Controls.Add(grid, 0, 2);
            card.Controls.Add(Theme.Label("انقر نقرة مزدوجاً على الصف لاستخدام الزوج", 11, true, Theme.Accent), 0, 3);
            card.Controls.Add(status, 0, 4);
            use.Click += (sender, e) => OpenPair(SelectedPair());
            remove.Click += (sender, e) =>
            {
                var selected = SelectedPair();
                if (selected != null && favorites.Remove(selected)) OnOpened();
            };
            grid.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < grid.Rows.Count) OpenPair(grid.Rows[e.RowIndex].Tag as Tuple<string, string>);
            };
            grid.SelectionChanged += (sender, e) => UpdateButtons();
            Put(card);
        }

        public override void OnOpened()
        {
            grid.Rows.Clear();
            foreach (var pair in favorites.Pairs)
            {
                int index = grid.Rows.Add(pair.Item1, pair.Item2);
                grid.Rows[index].Tag = pair;
            }
            if (grid.Rows.Count > 0) grid.Rows[0].Selected = true;
            status.Text = grid.Rows.Count == 0 ? "لا توجد أزواج محفوظة. أضف زوجاً من قسم تحويل العملات."
                : "عدد الأزواج المحفوظة: " + grid.Rows.Count;
            UpdateButtons();
        }

        private Tuple<string, string> SelectedPair()
        {
            return grid.SelectedRows.Count == 0 ? null : grid.SelectedRows[0].Tag as Tuple<string, string>;
        }

        private void UpdateButtons() { use.Enabled = remove.Enabled = SelectedPair() != null; }

        private void OpenPair(Tuple<string, string> pair)
        {
            if (pair != null) usePair(pair.Item1, pair.Item2);
        }
    }
}
