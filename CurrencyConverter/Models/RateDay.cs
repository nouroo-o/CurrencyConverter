using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace CurrencyConverter.Models
{
    internal sealed class RateDay
    {
        private readonly Dictionary<string, decimal> rates;

        public RateDay(DateTime date, Dictionary<string, decimal> rates)
        {
            Date = date.Date;
            this.rates = new Dictionary<string, decimal>(rates, StringComparer.Ordinal);
            Rates = new ReadOnlyDictionary<string, decimal>(this.rates);
        }

        public DateTime Date { get; private set; }
        public IReadOnlyDictionary<string, decimal> Rates { get; private set; }

        public List<string> CurrencyCodes()
        {
            return rates.Keys.OrderBy(code => code == "USD" ? 0 : 1)
                .ThenBy(code => code, StringComparer.Ordinal).ToList();
        }
    }

    internal sealed class RatePoint
    {
        public RatePoint(DateTime date, decimal rate)
        {
            Date = date;
            Rate = rate;
        }

        public DateTime Date { get; private set; }
        public decimal Rate { get; private set; }
    }

    internal sealed class RateSeries
    {
        public RateSeries(List<RatePoint> points, int missingDays)
        {
            Points = points.AsReadOnly();
            MissingDays = missingDays;
        }

        public IReadOnlyList<RatePoint> Points { get; private set; }
        public int MissingDays { get; private set; }
        public decimal? Minimum { get { return Points.Count == 0 ? (decimal?)null : Points.Min(p => p.Rate); } }
        public decimal? Maximum { get { return Points.Count == 0 ? (decimal?)null : Points.Max(p => p.Rate); } }
    }
}
