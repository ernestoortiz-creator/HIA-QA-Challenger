using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace QAChallenge
{
     // This Handles zip traversal only
    // If Provider B adds more files to the zip later, just update the classifier + add a parser
    internal static class ProviderBZipReader
    {
        public static FileInformation ParseZipContainer(byte[] zipBytes)
        {
            var merged = new FileInformation();
            var allData = new List<FileData>();

            using (var ms = new MemoryStream(zipBytes))
            using (var archive = new ZipArchive(ms, ZipArchiveMode.Read, leaveOpen: false))
            {
                foreach (var entry in archive.Entries)
                {
                    if (entry == null || string.IsNullOrWhiteSpace(entry.Name))
                        continue;

                    var kind = ProviderBZipEntryClassifier.Classify(entry.Name);
                    if (kind == ProviderBZipEntryKind.Disclaimer || kind == ProviderBZipEntryKind.Unknown)
                        continue;

                    var content = ReadEntryAsText(entry);

                    if (kind == ProviderBZipEntryKind.ClosingReport)
                    {
                        var closing = ProviderBClosingReportParser.ParseClosingReportText(content);

                        merged.Date = closing.Date;
                        allData.AddRange(closing.Data);
                        continue;
                    }

                    if (kind == ProviderBZipEntryKind.PosReport)
                    {
                        var pos = ProviderBPosCsvParser.ParsePosCsv(content);

                        if (merged.Date == default(DateTime) && pos.Date != default(DateTime))
                            merged.Date = pos.Date;

                        allData.AddRange(pos.Data);
                        continue;
                    }
                }
            }

            merged.Data = ProviderBMergePolicy.Apply(allData);
            return merged;
        }

        public static string DecodeText(byte[] bytes)
        {
            using (var ms = new MemoryStream(bytes))
            using (var sr = new StreamReader(ms, detectEncodingFromByteOrderMarks: true))
            {
                return sr.ReadToEnd();
            }
        }

        private static string ReadEntryAsText(ZipArchiveEntry entry)
        {
            using (var stream = entry.Open())
            using (var sr = new StreamReader(stream, detectEncodingFromByteOrderMarks: true))
            {
                return sr.ReadToEnd();
            }
        }
    }
}
