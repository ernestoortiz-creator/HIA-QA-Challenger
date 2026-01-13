using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace QAChallenge
{
    // Parses POS data from the restaurant revenue report
    // Each row becomes a "POS|<CONCEPT>" attribute.
    internal static class ProviderBPosCsvParser
    {
        private const string PrefixPos = "POS";
        private const string Separator = "|";

        public static FileInformation ParsePosCsv(string csv)
        {
            var result = new FileInformation();
            var data = new List<FileData>();

            var lines = SplitLines(csv)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .ToList();

            foreach (var line in lines.Skip(1))
            {
                var parts = line.Split(new[] { ',' }, 4);
                if (parts.Length < 4) continue;

                var dateString = parts[1]?.Trim();
                var concept = parts[2]?.Trim();
                var amountString = parts[3]?.Trim();

                if (result.Date == default(DateTime) &&
                    DateTime.TryParse(dateString, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                {
                    result.Date = dt;
                }

                if (string.IsNullOrWhiteSpace(concept) || string.IsNullOrWhiteSpace(amountString))
                    continue;

                if (TryParseDecimal(amountString, out var amount))
                    Add(data, concept, amount);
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

        private static bool TryParseDecimal(string input, out decimal value)
        {
            input = (input ?? string.Empty).Trim();
            return decimal.TryParse(
                input,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture,
                out value);
        }

        private static void Add(List<FileData> list, string concept, decimal value)
        {
            list.Add(new FileData
            {
                Attribute = PrefixPos + Separator + NormalizeKey(concept),
                Value = value
            });
        }

        private static string NormalizeKey(string input)
        {
            return (input ?? string.Empty).Trim().ToUpperInvariant();
        }
    }
}
