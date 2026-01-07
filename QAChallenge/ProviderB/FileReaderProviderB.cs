using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QAChallenge
{
    public class FileReaderProviderB : IFileReader
    {
        private static string PrefixStats = "STATS";
        private static string PrefixRevenue = "REVENUE";
        private static string Separator = "-";

        public FileInformation GetFileData(byte[] fileData)
        {
            FileInformation fileInformation = new FileInformation();
            string content = Encoding.UTF8.GetString(fileData);
            List<string> lines = content
                .Split(new[] {"", "\r", "\n"}, StringSplitOptions.None)
                .ToList()
                .FindAll(line => line.Trim() != "");


            Info? infoState = null;
            foreach (string line in lines)
            {
                if (line.Contains("CLOSING DAY REPORT"))
                {
                    string[] parts = line.Split(' ');
                    string dateString = parts[parts.Length - 1];
                    if (DateTime.TryParse(dateString, out DateTime reportDate))
                    {
                        fileInformation.Date = reportDate;
                    }

                    continue;
                }

                if (line.Contains("-------"))
                {
                    continue;
                }

                if (line.Trim() == "REVENUE")
                {
                    infoState = Info.Revenue;
                    continue;
                }

                if (line.Trim() == "STATS")
                {
                    infoState = Info.Stats;
                    continue;
                }

                if (line.IndexOf("TOTAL", StringComparison.Ordinal) >= 0 ||
                    line.IndexOf("NET VALUE", StringComparison.Ordinal) >= 0)
                {
                    continue;
                }

                if (infoState == Info.Revenue)
                {
                    string name = line.Substring(0, 17);
                    string value = line.Substring(18, 20);
                    fileInformation.Data.Add(new FileData()
                    {
                        Attribute = PrefixRevenue + Separator + name.Trim(),
                        Value = Decimal.Parse(value)
                    });
                }
                else if (infoState == Info.Stats)
                {
                    string name = line.Substring(0, 19);
                    string value = line.Substring(20, 14);
                    fileInformation.Data.Add(new FileData()
                    {
                        Attribute = PrefixStats + Separator + name.Trim(),
                        Value = Decimal.Parse(value)
                    });
                }
            }

            return fileInformation;
        }


        private enum Info
        {
            Revenue,
            Stats
        }
    }
}