using System;
using System.Collections.Generic;
using System.Linq;

namespace QAChallenge
{
    internal static class ProviderBMergePolicy
    {
        public static List<FileData> Apply(List<FileData> allData)
        {
            if (allData == null) return new List<FileData>();

            // Policy: last wins, case-insensitive key, then stable sort for deterministic output
            return allData
                .Where(d => d != null && !string.IsNullOrWhiteSpace(d.Attribute))
                .GroupBy(d => d.Attribute, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.Last())
                .OrderBy(d => d.Attribute, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
}
