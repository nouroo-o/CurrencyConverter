using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.UI
{
    internal sealed class LoginForm : Form
    {
        private readonly TextBox username = Theme.TextBox();
        private readonly TextBox password = Theme.TextBox();
        private readonly Label error = Theme.Label("", 10, true, Theme.Warning);

        public LoginForm()
        {
            Text = "Currency Converter Application";
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(780, 480);
            BackColor = Theme.Canvas;

            var split = Theme.Table(2, 1);
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            split.Controls.Add(BuildBrand(), 0, 0);
            split.Controls.Add(BuildFields(), 1, 0);
            Controls.Add(split);
            Shown += (sender, e) => ActiveControl = username;
        }

        private static Control BuildBrand()
        {
            var brand = new BrandPanel(0) { Dock = DockStyle.Fill, Margin = Padding.Empty, Coins = true };
            var layout = Theme.Table(1, 5);
            Theme.Rows(layout, 70, 48, 58, 50, -1);
            layout.Padding = new Padding(28, 14, 28, 14);
            layout.BackColor = Color.Transparent;
            layout.Controls.Add(Theme.Label("محوّل العملات", 12, true, Color.FromArgb(246, 205, 126)), 0, 0);
            layout.Controls.Add(Theme.Label("أسعار وتحويلات", 21, true, Color.White), 0, 1);
            layout.Controls.Add(Theme.Label("في مكان واحد", 21, true, Color.White), 0, 2);
            layout.Controls.Add(Theme.Label("يعمل دون اتصال بالإنترنت", 11, false, Color.FromArgb(231, 196, 204)), 0, 3);
            brand.Controls.Add(layout);
            return brand;
        }

        private Control BuildFields()
        {
            var layout = Theme.Card(1, 10);
            layout.Padding = new Padding(34, 22, 34, 24);
            Theme.Rows(layout, 46, 30, 12, 28, 46, 28, 46, 14, 50, -1);
            layout.Controls.Add(Theme.Label("نظام تحويل العملات", 22, true, Theme.Wine), 0, 0);
            layout.Controls.Add(Theme.Label("اكتب اسم المستخدم Admin، ثم كلمة المرور.", 10, false, Theme.Muted), 0, 1);
            layout.Controls.Add(Theme.Label("اسم المستخدم", 11, true), 0, 3);
            layout.Controls.Add(Theme.Label("كلمة المرور", 11, true), 0, 5);

            username.AccessibleName = "اسم المستخدم";
            username.MaxLength = 80;
            username.TabIndex = 0;
            password.AccessibleName = "كلمة المرور";
            password.TabIndex = 1;
            password.MaxLength = 80;
            password.UseSystemPasswordChar = true;

            var userBox = new InputWell(username) { TabIndex = 0, TabStop = false };
            var placeholder = Theme.Label("Admin", 12, false, Theme.Muted);
            placeholder.RightToLeft = RightToLeft.No;
            placeholder.Dock = DockStyle.None;
            placeholder.BackColor = Color.White;
            placeholder.Cursor = Cursors.IBeam;
            placeholder.TabStop = false;
            placeholder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            userBox.Controls.Add(placeholder);
            placeholder.BringToFront();
            userBox.Resize += (sender, e) => placeholder.SetBounds(userBox.Width - 91, 8, 80, userBox.Height - 14);
            username.TextChanged += (sender, e) => placeholder.Visible = username.TextLength == 0;
            username.Leave += (sender, e) => placeholder.Visible = username.TextLength == 0;
            placeholder.Click += (sender, e) => username.Focus();

            var passwordBox = new InputWell(password) { TabIndex = 1, TabStop = false };
            userBox.Anchor = passwordBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            layout.Controls.Add(userBox, 0, 4);
            layout.Controls.Add(passwordBox, 0, 6);
            var submit = Theme.Button("تسجيل الدخول", true);
            submit.Dock = DockStyle.Fill;
            submit.TabIndex = 2;
            submit.Click += SignIn;
            layout.Controls.Add(submit, 0, 8);
            layout.Controls.Add(error, 0, 9);
            AcceptButton = submit;

            var frame = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = new Padding(14, 18, 14, 12) };
            frame.Controls.Add(layout);
            return frame;
        }

        private void SignIn(object sender, EventArgs e)
        {
            string user = username.Text.Trim();
            if (user == "Admin" && MatchesDemoPassword(password.Text))
            {
                DialogResult = DialogResult.OK;
                return;
            }

            bool missingUser = user.Length == 0;
            bool missingPassword = password.TextLength == 0;
            error.Text = missingUser ? "اكتب Admin في خانة اسم المستخدم؛ النص الرمادي مثال فقط."
                : missingPassword ? "اكتب كلمة المرور في الخانة. ستظهر على شكل نقاط."
                : "اسم المستخدم أو كلمة المرور غير صحيحة.";
            password.Clear();
            if (missingUser) username.Focus();
            else password.Focus();
        }

        private static bool MatchesDemoPassword(string input)
        {
            const string expected = "123";
            if (input.Length != expected.Length) return false;
            for (int i = 0; i < input.Length; i++)
            {
                char digit = input[i];
                // نقبل الأرقام العربية والفارسية دون تغيير قيمة كلمة المرور التجريبية.
                if (digit >= '٠' && digit <= '٩') digit = (char)('0' + digit - '٠');
                else if (digit >= '۰' && digit <= '۹') digit = (char)('0' + digit - '۰');
                if (digit != expected[i]) return false;
            }
            return true;
        }
    }
}
