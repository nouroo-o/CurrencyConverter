using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CurrencyConverter.UI
{
    internal static class Theme
    {
        public static readonly Color Canvas = Color.FromArgb(243, 236, 229);
        public static readonly Color Face = Color.FromArgb(255, 252, 249);
        public static readonly Color Wine = Color.FromArgb(96, 30, 58);
        public static readonly Color WineDeep = Color.FromArgb(58, 16, 37);
        public static readonly Color Accent = Color.FromArgb(132, 40, 72);
        public static readonly Color AccentLight = Color.FromArgb(172, 66, 97);
        public static readonly Color Blush = Color.FromArgb(248, 231, 230);
        public static readonly Color Gold = Color.FromArgb(214, 166, 86);
        public static readonly Color Text = Color.FromArgb(52, 30, 38);
        public static readonly Color Muted = Color.FromArgb(116, 92, 98);
        public static readonly Color Line = Color.FromArgb(234, 222, 214);
        public static readonly Color Warning = Color.FromArgb(166, 82, 12);
        public const string FontName = "Times New Roman";
        private static readonly Font[] Fonts = new Font[60];

        public static Font Font(int size, bool bold = false)
        {
            int index = size * 2 + (bold ? 1 : 0);
            // خط Times يظهر أصغر من غيره، لذلك نزيد الحجم نقطة واحدة.
            return Fonts[index] ?? (Fonts[index] = new Font(FontName, size + 1, bold ? FontStyle.Bold : FontStyle.Regular));
        }

        public static Label Label(string text, int size = 11, bool bold = false, Color? color = null)
        {
            return new Label
            {
                Text = text, Font = Font(size, bold), ForeColor = color ?? Text,
                RightToLeft = RightToLeft.Yes, TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill,
                UseCompatibleTextRendering = true,
                AutoEllipsis = true, Margin = Padding.Empty, BackColor = Color.Transparent
            };
        }

        public static SoftButton Button(string text, bool primary = false)
        {
            return new SoftButton(primary ? ButtonKind.Primary : ButtonKind.Secondary)
            {
                Text = text, Font = Font(11, true), RightToLeft = RightToLeft.Yes, Margin = Padding.Empty
            };
        }

        public static TableLayoutPanel Table(int columns, int rows)
        {
            return new SurfaceTable
            {
                ColumnCount = columns, RowCount = rows, Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.No, Margin = Padding.Empty, Padding = Padding.Empty,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };
        }

        public static void Rows(TableLayoutPanel table, params int[] heights)
        {
            foreach (int height in heights)
                table.RowStyles.Add(height < 0 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, height));
        }

        public static TableLayoutPanel Card(int columns, int rows)
        {
            return new SoftCard
            {
                ColumnCount = columns, RowCount = rows, Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.No, Margin = Padding.Empty, Padding = new Padding(24, 18, 24, 22),
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };
        }

        public static FlowLayoutPanel Actions()
        {
            return new SurfaceFlow
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, RightToLeft = RightToLeft.No,
                WrapContents = false, Margin = Padding.Empty, Padding = Padding.Empty
            };
        }

        public static void AddAction(FlowLayoutPanel bar, Button button, int width)
        {
            button.Width = width;
            button.Height = 42;
            button.Margin = new Padding(6, 0, 0, 0);
            bar.Controls.Add(button);
        }

        public static void Field(TableLayoutPanel table, int column, int row, string name, Control input)
        {
            var label = Label(name, 11, true);
            label.Margin = new Padding(8, 0, 8, 0);
            input.AccessibleName = name;
            var well = new InputWell(input);
            well.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            well.Margin = new Padding(8, 0, 8, 0);
            table.Controls.Add(label, column, row);
            table.Controls.Add(well, column, row + 1);
        }

        public static ComboBox Combo()
        {
            return new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList, IntegralHeight = false, DropDownHeight = 230,
                Font = Font(12), BackColor = Color.White, ForeColor = Text, RightToLeft = RightToLeft.Yes,
                FlatStyle = FlatStyle.Flat
            };
        }

        public static TextBox TextBox(bool readOnly = false)
        {
            return new TextBox
            {
                Font = Font(14), ForeColor = Text, BackColor = readOnly ? Blush : Color.White,
                BorderStyle = BorderStyle.FixedSingle, RightToLeft = RightToLeft.No, TextAlign = HorizontalAlignment.Right,
                ReadOnly = readOnly
            };
        }

        public static DataGridView Grid(params string[] titles)
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, Margin = Padding.Empty, RightToLeft = RightToLeft.Yes, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                AllowUserToOrderColumns = false, MultiSelect = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Face,
                BorderStyle = BorderStyle.None, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None, EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 36, GridColor = Line
            };
            grid.RowTemplate.Height = 29;
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Wine, ForeColor = Color.White, Font = Font(11, true), Alignment = DataGridViewContentAlignment.MiddleCenter,
                SelectionBackColor = Wine, SelectionForeColor = Color.White
            };
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                ForeColor = Text, BackColor = Face, Font = Font(11), Alignment = DataGridViewContentAlignment.MiddleCenter,
                SelectionBackColor = Color.FromArgb(242, 212, 217), SelectionForeColor = WineDeep
            };
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 244, 239);
            foreach (string title in titles)
                grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = title, SortMode = DataGridViewColumnSortMode.NotSortable });
            return grid;
        }

        public static string Date(DateTime date) { return date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture); }
        public static string Number(decimal number, string format) { return number.ToString(format, CultureInfo.InvariantCulture); }
    }

    internal abstract class AppPage : UserControl
    {
        protected AppPage(string title, string subtitle)
        {
            RightToLeft = RightToLeft.Yes;
            Dock = DockStyle.Fill;
            BackColor = Theme.Canvas;
            var layout = Theme.Table(1, 4);
            layout.Padding = new Padding(27, 14, 27, 16);
            Theme.Rows(layout, 47, 29, 17, -1);
            var heading = Theme.Label(title, 22, true, Theme.Wine);
            layout.Controls.Add(heading, 0, 0);
            layout.Controls.Add(Theme.Label(subtitle, 10, false, Theme.Muted), 0, 1);
            Body = new Panel { Dock = DockStyle.Fill, RightToLeft = RightToLeft.No, Margin = Padding.Empty };
            layout.Controls.Add(Body, 0, 3);
            // خط ذهبي قصير تحت العنوان.
            layout.Paint += (sender, e) => Soft.Gradient(e.Graphics,
                new Rectangle(layout.Width - 97, 94, 64, 4), 2, Theme.Gold, Color.FromArgb(178, 128, 56));
            Controls.Add(layout);
        }

        protected Panel Body { get; private set; }
        public virtual void OnOpened() { }

        protected void Put(Control control) { Body.Controls.Add(control); }

        protected void Notice(string text)
        {
            MessageBox.Show(this, text, "نظام تحويل العملات", MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }
}
