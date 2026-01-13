using System;

namespace QAChallenge
{
    // Provider B can send either:
    // a legacy plain text file (v1)
    // a zip container with multiple reports (v2)
    // This class stays intentionally small so it just routes the bytes to the right handler.
    public class FileReaderProviderB : IFileReader
    {
        public FileInformation GetFileData(byte[] fileData)
        {
            if (fileData == null) throw new ArgumentNullException(nameof(fileData));

            return LooksLikeZip(fileData)
                ? ProviderBZipReader.ParseZipContainer(fileData)
                : ProviderBClosingReportParser.ParseClosingReportText(ProviderBZipReader.DecodeText(fileData));
        }

        private static bool LooksLikeZip(byte[] bytes)
        {
            return bytes.Length >= 2 && bytes[0] == (byte)'P' && bytes[1] == (byte)'K';
        }
    }
}
