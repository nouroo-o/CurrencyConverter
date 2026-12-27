using System;
using System.IO;
using System.Windows.Forms;
using CurrencyConverter.Services;
using CurrencyConverter.UI;

namespace CurrencyConverter
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var archive = new RateArchive(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CurrencyConverter", "Rates"));
            var service = new CurrencyService(archive);
            ImportReport startup = null;
            while (true)
            {
                using (var login = new LoginForm())
                    if (login.ShowDialog() != DialogResult.OK) return;

                if (startup == null) startup = archive.Load();
                using (var main = new MainForm(service, new SessionFavorites(), startup))
                {
                    main.ShowDialog();
                    if (!main.SignedOut) return;
                }
            }
        }
    }
}
