using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Web.Script.Serialization;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    internal sealed class ImportReport
    {
        public int Loaded { get; set; }
        public List<string> Errors { get; } = new List<string>();
    }

    internal sealed class RateArchive
    {
        private const int MaxJsonLength = 128 * 1024;
        private readonly SortedList<DateTime, RateDay> days = new SortedList<DateTime, RateDay>();
        private readonly string bundledFolder;
        private readonly string importFolder;
        private readonly JavaScriptSerializer json = new JavaScriptSerializer
        {
            MaxJsonLength = MaxJsonLength,
            RecursionLimit = 12
        };

        public RateArchive(string bundledFolder, string importFolder)
        {
            this.bundledFolder = bundledFolder;
            this.importFolder = importFolder;
        }

        public IEnumerable<RateDay> Days { get { return days.Values; } }
        public RateDay Latest { get { return days.Count == 0 ? null : days.Values[days.Count - 1]; } }

        public RateDay Find(DateTime date)
        {
            RateDay day;
            return days.TryGetValue(date.Date, out day) ? day : null;
        }

        public ImportReport Load()
        {
            days.Clear();
            var report = new ImportReport();
            LoadFolder(bundledFolder, "مجلد الأسعار المرفقة", true, report);
            LoadFolder(importFolder, "مجلد الأسعار المستوردة", false, report);
            return report;
        }

        public ImportReport Import(IEnumerable<string> paths)
        {
            var report = new ImportReport();
            ReadFiles(paths.OrderBy(path => path, StringComparer.OrdinalIgnoreCase), true, report);
            return report;
        }

        private void LoadFolder(string folder, string label, bool required, ImportReport report)
        {
            try
            {
                if (!Directory.Exists(folder))
                {
                    if (required) report.Errors.Add("لم يتم العثور على " + label + ".");
                    return;
                }
                var paths = Directory.GetFiles(folder, "*.json").OrderBy(path => path, StringComparer.OrdinalIgnoreCase);
                ReadFiles(paths, false, report);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException)
            {
                report.Errors.Add("تعذّر فتح " + label + ".");
            }
        }

        private void ReadFiles(IEnumerable<string> paths, bool persist, ImportReport report)
        {
            foreach (string path in paths)
            {
                try
                {
                    string contents;
                    using (var stream = File.OpenRead(path))
                    {
                        if (stream.Length > MaxJsonLength) throw new InvalidDataException("حجم الملف أكبر من المسموح به.");
                        using (var reader = new StreamReader(stream, new UTF8Encoding(false, true)))
                            contents = reader.ReadToEnd();
                    }
                    RateDay day = ReadDay(contents);
                    if (persist) SaveImport(day.Date, contents);
                    days[day.Date] = day;
                    report.Loaded++;
                }
                catch (InvalidDataException ex)
                {
                    report.Errors.Add(Path.GetFileName(path) + ": " + ex.Message);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException)
                {
                    report.Errors.Add(Path.GetFileName(path) + ": تعذّرت قراءة الملف أو حفظه. تحقق من صلاحيات الوصول.");
                }
                catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is FormatException || ex is OverflowException)
                {
                    report.Errors.Add(Path.GetFileName(path) + ": الملف لا يحتوي على JSON صالح للأسعار.");
                }
            }
        }

        private RateDay ReadDay(string contents)
        {
            var fields = json.DeserializeObject(contents) as Dictionary<string, object>;
            object rawDate, rawBase, rawRates;
            DateTime date;
            if (fields == null || !fields.TryGetValue("date", out rawDate) ||
                !DateTime.TryParseExact(rawDate as string, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                throw new InvalidDataException("اكتب التاريخ داخل الملف بصيغة yyyy-MM-dd.");
            if (!fields.TryGetValue("base", out rawBase) || !String.Equals(rawBase as string, "USD", StringComparison.Ordinal))
                throw new InvalidDataException("يجب أن تكون العملة الأساسية USD.");
            if (!fields.TryGetValue("rates", out rawRates) || !(rawRates is Dictionary<string, object>))
                throw new InvalidDataException("قائمة الأسعار مفقودة أو غير صحيحة.");

            var rates = new Dictionary<string, decimal>(StringComparer.Ordinal);
            foreach (var entry in (Dictionary<string, object>)rawRates)
            {
                if (entry.Key.Length != 3 || !entry.Key.All(c => c >= 'A' && c <= 'Z'))
                    throw new InvalidDataException("رمز العملة يجب أن يتكون من ثلاثة أحرف إنجليزية كبيرة.");
                if (!(entry.Value is int || entry.Value is long || entry.Value is decimal || entry.Value is double))
                    throw new InvalidDataException("السعر يجب أن يكون رقماً موجباً: " + entry.Key);
                decimal rate = Convert.ToDecimal(entry.Value, CultureInfo.InvariantCulture);
                if (rate <= 0) throw new InvalidDataException("السعر يجب أن يكون رقماً موجباً: " + entry.Key);
                rates.Add(entry.Key, rate);
            }
            decimal usd;
            if (!rates.TryGetValue("USD", out usd) || usd != 1m)
                throw new InvalidDataException("سعر USD يجب أن يساوي 1.");
            return new RateDay(date, rates);
        }

        private void SaveImport(DateTime date, string contents)
        {
            Directory.CreateDirectory(importFolder);
            string target = Path.Combine(importFolder, date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".json");
            string temporary = Path.Combine(importFolder, Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                File.WriteAllText(temporary, contents, new UTF8Encoding(false));
                // إذا كان التاريخ موجوداً، نبدل ملفه فقط بعد اكتمال كتابة النسخة الجديدة.
                if (File.Exists(target)) File.Replace(temporary, target, null);
                else File.Move(temporary, target);
            }
            finally
            {
                if (File.Exists(temporary)) File.Delete(temporary);
            }
        }
    }
}
