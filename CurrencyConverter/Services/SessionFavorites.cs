using System;
using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    internal sealed class SessionFavorites
    {
        private readonly List<Tuple<string, string>> pairs = new List<Tuple<string, string>>();
        public IReadOnlyList<Tuple<string, string>> Pairs { get { return pairs.AsReadOnly(); } }

        public bool Add(string from, string to)
        {
            if (String.IsNullOrEmpty(from) || String.IsNullOrEmpty(to)) return false;
            var pair = Tuple.Create(from, to);
            if (pairs.Contains(pair)) return false;
            pairs.Add(pair);
            return true;
        }

        public bool Remove(Tuple<string, string> pair) { return pairs.Remove(pair); }
        public void Clear() { pairs.Clear(); }
    }
}
