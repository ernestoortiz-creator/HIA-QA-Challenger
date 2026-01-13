using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace QAChallenge
{
    // Parses Provider B "closing report" text files.
    internal static class ProviderBClosingReportParser
    {
        private const string PrefixStats = "STATS";
        private const string PrefixRevenue = "REVENUE";
        private const string PrefixTax = "TAX";
        private const string Separator = "|";

        private static readonly Regex TwoColumnRowRegex = new Regex(
            @"^(?<name>[^\d]+?)\s{2,}(?<value>[-\d,]+(?:\.\d+)?)\b",
            RegexOptions.Compiled);

        private enum Section
        {
            None,
            Revenue,
            Stats,
            Tax,
            Forecast
        }

        public static FileInformation ParseClosingReportText(string content)
        {
            var result = new FileInformation();
            var data = new List<FileData>();

            var lines = SplitLines(content)
                .Select(l => l.TrimEnd())
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .ToList();

            Section current = Section.None;

            foreach (var rawLine in lines)
            {
                var line = rawLine.Trim();

                if (line.IndexOf("CLOSING DAY REPORT", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    var dateString = parts.LastOrDefault();

                    if (DateTime.TryParse(dateString, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                        result.Date = dt;

                    continue;
                }

                if (line.StartsWith("-"))
                    continue;
                // Section switches
                if (line.Equals("REVENUE", StringComparison.OrdinalIgnoreCase)) { current = Section.Revenue; continue; }
                if (line.Equals("STATS", StringComparison.OrdinalIgnoreCase)) { current = Section.Stats; continue; }
                if (line.Equals("TAX", StringComparison.OrdinalIgnoreCase)) { current = Section.Tax; continue; }

                if (line.Equals("FORECASTS", StringComparison.OrdinalIgnoreCase) ||
                    line.Equals("FORECAST", StringComparison.OrdinalIgnoreCase))
                {
                    current = Section.Forecast;
                    continue;
                }
                // Skip headers, totals, and anything under forecasts
                if (line.IndexOf("NET VALUE", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    line.StartsWith("TOTAL", StringComparison.OrdinalIgnoreCase) ||
                    current == Section.Forecast)
                {
                    continue;
                }

                switch (current)
                {
                    case Section.Revenue:
                        if (TryParseTwoColumnRow(line, out var revName, out var revVal))
                            Add(data, PrefixRevenue, revName, revVal);
                        break;

                    case Section.Stats:
                        if (TryParseTwoColumnRow(line, out var statName, out var statVal))
                            Add(data, PrefixStats, statName, statVal);
                        break;

                    case Section.Tax:
                        if (TryParseTwoColumnRow(line, out var taxName, out var taxVal))
                            Add(data, PrefixTax, taxName, taxVal);
                        break;
                }
            }

            result.Data = data;
            return result;
        }

        private static IEnumerable<string> SplitLines(string content)
        {
            using (var reader = new StringReader(content ?? string.Empty))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                    yield return line;
            }
        }

        private static bool TryParseTwoColumnRow(string line, out string name, out decimal value)
        {
            name = null;
            value = default(decimal);

            var match = TwoColumnRowRegex.Match(line ?? string.Empty);
            if (!match.Success) return false;

            name = (match.Groups["name"].Value ?? string.Empty).Trim();
            var valueRaw = (match.Groups["value"].Value ?? string.Empty).Trim();

            return TryParseDecimal(valueRaw, out value);
        }

        private static bool TryParseDecimal(string input, out decimal value)
        {
            input = (input ?? string.Empty).Trim();
            return decimal.TryParse(
                input,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture,
                out value);
        }

        private static void Add(List<FileData> list, string prefix, string name, decimal value)
        {
            list.Add(new FileData
            {
                Attribute = prefix + Separator + NormalizeKey(name),
                Value = value
            });
        }

        private static string NormalizeKey(string input)
        {
            return (input ?? string.Empty).Trim().ToUpperInvariant();
        }
    }
}
