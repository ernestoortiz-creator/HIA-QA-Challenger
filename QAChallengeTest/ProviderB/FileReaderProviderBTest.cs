using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using QAChallenge;
using Xunit;

namespace QAChallengeTest
{
    public class SampleFileBReaderTest
    {
        private const string AssetsFolder = "assets";
        private const string SampleFileV1 = "samplefileB1.txt";
        private const string SampleZipV2 = "sampleFileB2.zip"; 

        [Fact]
        public void GetFileData_V1_Txt_ShouldReadSampleFileAndReturnExpectedData()
        {
            var reader = new FileReaderProviderB();

            var filePath = ResolveAssetPath(SampleFileV1);
            Assert.True(File.Exists(filePath), $"Test file not found at: {Path.GetFullPath(filePath)}");

            var bytes = File.ReadAllBytes(filePath);
            var result = reader.GetFileData(bytes);

            Assert.NotNull(result);
            Assert.NotEqual(default(DateTime), result.Date);
            Assert.NotNull(result.Data);

            // v1 should only contain STATS and REVENUE (based on sampleFileB1.txt)
            Assert.All(result.Data, d =>
                Assert.True(
                    d.Attribute.StartsWith("STATS|", StringComparison.OrdinalIgnoreCase) ||
                    d.Attribute.StartsWith("REVENUE|", StringComparison.OrdinalIgnoreCase),
                    $"Unexpected attribute: {d.Attribute}"
                ));

            AssertValue(result, "REVENUE|AMEX", 23241.00m);
            AssertValue(result, "REVENUE|VISA", 122241.00m);

            AssertValue(result, "STATS|OCCUPIED ROOMS", 12m);
            AssertValue(result, "STATS|RESERVED ROOMS", 23m);
            AssertValue(result, "STATS|CANCELED ROOMS", 23m);

            Assert.Equal(5, result.Data.Count);
        }

        [Fact]
        public void GetFileData_V2_Zip_ShouldMergeClosingReportTaxAndPos_AndDiscardForecastAndDisclaimer()
        {
            var reader = new FileReaderProviderB();

            var zipPath = ResolveZipPath();
            Assert.True(File.Exists(zipPath), $"Zip file not found at: {Path.GetFullPath(zipPath)}");

            var zipBytes = File.ReadAllBytes(zipPath);
            var result = reader.GetFileData(zipBytes);

            Assert.NotNull(result);
            Assert.NotEqual(default(DateTime), result.Date);
            Assert.NotNull(result.Data);
            Assert.NotEmpty(result.Data);

            // Should include all prefixes
            Assert.Contains(result.Data, d => d.Attribute.StartsWith("STATS|", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(result.Data, d => d.Attribute.StartsWith("REVENUE|", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(result.Data, d => d.Attribute.StartsWith("TAX|", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(result.Data, d => d.Attribute.StartsWith("POS|", StringComparison.OrdinalIgnoreCase));

            // Must discard forecasts
            Assert.DoesNotContain(result.Data, d => d.Attribute.IndexOf("FORECAST", StringComparison.OrdinalIgnoreCase) >= 0);

            // Validate closing report known values (from your sampleFileClosingReport.txt)
            AssertValue(result, "REVENUE|AMEX", 23241.00m);
            AssertValue(result, "REVENUE|VISA", 122241.00m);

            AssertValue(result, "STATS|OCCUPIED ROOMS", 12m);
            AssertValue(result, "STATS|RESERVED ROOMS", 23m);
            AssertValue(result, "STATS|CANCELED ROOMS", 23m);

            AssertValue(result, "TAX|ROOM SALES TAX", 23.02m);
            AssertValue(result, "TAX|MISC STATE SALES TAX", 345.22m);
            AssertValue(result, "TAX|COUNTY/CITY TAX", 23.32m);

            // POS: read expected values directly from the CSV inside the zip
            var expectedPos = ReadExpectedPosFromZip(zipBytes);
            foreach (var kvp in expectedPos)
            {
                AssertValue(result, kvp.Key, kvp.Value);
            }
        }

        private static string ResolveZipPath()
        {
            var explicitPath = ResolveAssetPath(SampleZipV2);
            if (File.Exists(explicitPath)) return explicitPath;

            // fallback: any zip in assets
            var assets = ResolveAssetPath("");
            var zips = Directory.GetFiles(assets, "*.zip");
            Assert.True(zips.Length > 0, $"No .zip files found in assets folder: {assets}");
            return zips[0];
        }

        private static string ResolveAssetPath(string fileName)
        {
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var projectRoot = Path.GetFullPath(Path.Combine(baseDirectory, "..", ".."));
            return Path.Combine(projectRoot, AssetsFolder, fileName);
        }

        private static void AssertValue(FileInformation info, string attribute, decimal expected)
        {
            var item = info.Data.SingleOrDefault(x =>
                string.Equals(x.Attribute, attribute, StringComparison.OrdinalIgnoreCase));

            Assert.NotNull(item);
            Assert.Equal(expected, item.Value);
        }

        private static Dictionary<string, decimal> ReadExpectedPosFromZip(byte[] zipBytes)
        {
            var expected = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            using (var ms = new MemoryStream(zipBytes))
            using (var archive = new ZipArchive(ms, ZipArchiveMode.Read, leaveOpen: false))
            {
                var entry = archive.Entries.FirstOrDefault(e =>
                    e.Name.IndexOf("RevenueRestaurantReport", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    e.Name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase));

                Assert.NotNull(entry);

                using (var stream = entry.Open())
                using (var sr = new StreamReader(stream, detectEncodingFromByteOrderMarks: true))
                {
                    var lines = new List<string>();
                    string line;
                    while ((line = sr.ReadLine()) != null)
                        if (!string.IsNullOrWhiteSpace(line))
                            lines.Add(line);

                    // header: Report,Date,Concept,Amount
                    foreach (var row in lines.Skip(1))
                    {
                        var parts = row.Split(new[] { ',' }, 4);
                        if (parts.Length < 4) continue;

                        var concept = (parts[2] ?? string.Empty).Trim();
                        var amountRaw = (parts[3] ?? string.Empty).Trim();

                        if (string.IsNullOrWhiteSpace(concept) || string.IsNullOrWhiteSpace(amountRaw))
                            continue;

                        if (!decimal.TryParse(amountRaw,
                            NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands,
                            CultureInfo.InvariantCulture,
                            out var amount))
                            continue;

                        var key = "POS|" + concept.Trim().ToUpperInvariant();
                        expected[key] = amount;
                    }
                }
            }

            return expected;
        }
    }
}
