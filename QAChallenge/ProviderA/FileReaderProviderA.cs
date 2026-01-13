using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace QAChallenge
{
    public class FileReaderProviderA : IFileReader
    {
        public const string PrefixStats = "STATS";
        public const string PrefixRevenue = "REVENUE";
        public const string Separator = "|";

        public FileInformation GetFileData(byte[] fileData)
        {
            if (fileData == null) throw new ArgumentNullException(nameof(fileData));

            var result = new FileInformation();
            string xml = ReadUtf8String(fileData);
            var doc = XDocument.Parse(xml); 

            var generatedAt = doc.Descendants("GeneratedAt").Select(e => e.Value).FirstOrDefault();
            if (DateTime.TryParse(generatedAt, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            {
            result.Date = dt.Date;
            }

             // STATS parsing
            foreach (var statNode in doc.Descendants("Statistics"))
            {
                var name = statNode.Element("Name")?.Value;
                var value = statNode.Element("Value")?.Value;
                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(value)) continue;

                if (TryParseDecimal(value, out var v))
                {
                    result.Data.Add(new FileData
                    {
                        Attribute = PrefixStats + Separator + NormalizeKey(name),
                        Value = v
                    });
                }
            }
            // REVENUE parsing
            foreach (var revenueNode in doc.Descendants("Revenue"))
            {
                var source = revenueNode.Element("Source")?.Value;
                var amount = revenueNode.Element("Amount")?.Value;
                if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(amount)) continue;

                if (TryParseDecimal(amount, out var v))
                {
                    result.Data.Add(new FileData
                    {
                        Attribute = PrefixRevenue + Separator + NormalizeKey(source),
                        Value = v
                    });
                }
            }

        return result;
        }

        private static string ReadUtf8String(byte[] bytes)
        {
            using (var ms = new MemoryStream(bytes))
            using (var sr = new StreamReader(ms, detectEncodingFromByteOrderMarks: true))
            {
                return sr.ReadToEnd();
            }
        }

        private static string NormalizeKey(string input)
        {
            return (input ?? string.Empty).Trim().ToUpperInvariant();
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
    }
}