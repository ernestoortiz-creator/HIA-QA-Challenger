using System;

namespace QAChallenge
{
    internal enum ProviderBZipEntryKind
    {
        Unknown = 0,
        Disclaimer = 1,
        ClosingReport = 2,
        PosReport = 3
    }
    // Router for zip entries.
    internal static class ProviderBZipEntryClassifier
    {
        public static ProviderBZipEntryKind Classify(string entryName)
        {
            if (string.IsNullOrWhiteSpace(entryName))
                return ProviderBZipEntryKind.Unknown;

            if (entryName.IndexOf("disclaimer", StringComparison.OrdinalIgnoreCase) >= 0)
                return ProviderBZipEntryKind.Disclaimer;

            // Closing report is a TXT
            if (entryName.IndexOf("ClosingReport", StringComparison.OrdinalIgnoreCase) >= 0 &&
                entryName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                return ProviderBZipEntryKind.ClosingReport;

            // Restaurant revenue report is POS data
            if (entryName.IndexOf("RevenueRestaurantReport", StringComparison.OrdinalIgnoreCase) >= 0 &&
                entryName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                return ProviderBZipEntryKind.PosReport;

            return ProviderBZipEntryKind.Unknown;
        }
    }
}
