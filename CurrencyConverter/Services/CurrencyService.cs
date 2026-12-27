using System;
using System.Collections.Generic;
using System.Linq;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    internal interface ICurrencyService
    {
        RateDay Latest { get; }
        List<DateTime> Dates();
        RateDay RatesOn(DateTime date);
        List<string> HistoryCurrencies();
        decimal GetRate(RateDay day, string from, string to);
        decimal ConvertAmount(RateDay day, string from, string to, decimal amount);
        RateSeries Analyze(string code, DateTime from, DateTime to);
        ImportReport Import(IEnumerable<string> files);
    }

    internal sealed class CurrencyService : ICurrencyService
    {
        private readonly RateArchive archive;

        public CurrencyService(RateArchive archive)
        {
            this.archive = archive;
        }

        public RateDay Latest { get { return archive.Latest; } }
        public List<DateTime> Dates() { return archive.Days.Select(day => day.Date).Reverse().ToList(); }
        public RateDay RatesOn(DateTime date) { return archive.Find(date); }
        public ImportReport Import(IEnumerable<string> files) { return archive.Import(files); }

        public List<string> HistoryCurrencies()
        {
            return archive.Days.SelectMany(day => day.Rates.Keys).Where(code => code != "USD")
                .Distinct(StringComparer.Ordinal).OrderBy(code => code, StringComparer.Ordinal).ToList();
        }

        public decimal GetRate(RateDay day, string from, string to)
        {
            decimal start, end;
            if (day == null || from == null || to == null || !day.Rates.TryGetValue(from, out start) ||
                !day.Rates.TryGetValue(to, out end))
                throw new ArgumentException("زوج العملات غير متاح في بيانات هذا التاريخ.");
            decimal rate = end / start;
            if (rate == 0m) throw new OverflowException();
            return rate;
        }

        public decimal ConvertAmount(RateDay day, string from, string to, decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException("amount", "أدخل مبلغاً أكبر من صفر.");
            // كل الأسعار مقابل الدولار، لذلك نقسم سعر العملة المطلوبة على سعر العملة الأصلية.
            return amount * GetRate(day, from, to);
        }

        public RateSeries Analyze(string code, DateTime from, DateTime to)
        {
            from = from.Date;
            to = to.Date;
            if (from > to) throw new ArgumentException("تاريخ البداية يجب ألا يكون بعد تاريخ النهاية.");
            if (String.IsNullOrEmpty(code) || code == "USD") throw new ArgumentException("اختر عملة للتحليل غير USD.");

            var points = new List<RatePoint>();
            foreach (RateDay day in archive.Days)
            {
                if (day.Date < from) continue;
                if (day.Date > to) break;
                decimal rate;
                if (day.Rates.TryGetValue(code, out rate)) points.Add(new RatePoint(day.Date, rate));
            }
            return new RateSeries(points, (to - from).Days + 1 - points.Count);
        }
    }

    internal static class CurrencyNames
    {
        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            { "USD", "دولار أمريكي" }, { "ILS", "شيكل" }, { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" }, { "SAR", "ريال سعودي" }, { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" }, { "QAR", "ريال قطري" }, { "BHD", "دينار بحريني" },
            { "OMR", "ريال عماني" }, { "TRY", "ليرة تركية" }, { "EUR", "يورو" },
            { "GBP", "جنيه إسترليني" }, { "JPY", "ين ياباني" }, { "CAD", "دولار كندي" }
        };

        public static string ArabicName(string code)
        {
            string name;
            return Names.TryGetValue(code, out name) ? name : code;
        }
    }
}
