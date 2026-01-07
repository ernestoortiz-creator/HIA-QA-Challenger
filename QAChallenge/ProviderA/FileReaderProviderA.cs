using System.IO;
using System.Xml.Serialization;

namespace QAChallenge
{
    public class FileReaderProviderA : IFileReader
    {
        public const string PrefixStats = "STATS";
        public const string PrefixRevenue = "REVENUE";
        public const string Separator = "|";

        public FileInformation GetFileData(byte[] fileData)
        {
            FileInformation f = new FileInformation();

            // TODO: Implement logic here

            return f;
        }
    }
}