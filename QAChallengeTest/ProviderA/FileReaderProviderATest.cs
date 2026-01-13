using System;
using System.IO;
using QAChallenge;
using Xunit;

namespace QAChallengeTest
{
    public class FileReaderProviderATest
    {
        private const string Path = "assets";
        private const string SampleFile = "samplefileA1.xml";

        [Fact]
        public void GetFileData_ShouldReadSampleFileAndReturnData()
        {
            FileReaderProviderA readerProviderA = new FileReaderProviderA();
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = System.IO.Path.GetFullPath(System.IO.Path.Combine(baseDirectory, "..", ".."));
            string filePath = System.IO.Path.Combine(projectRoot, Path, SampleFile);


            // Ensure the file exists before attempting to read
            Assert.True(File.Exists(filePath), $"Test file not found at: {System.IO.Path.GetFullPath(filePath)}");

            byte[] fileBytes = File.ReadAllBytes(filePath);
            FileInformation result = readerProviderA.GetFileData(fileBytes);

            Assert.Equal(new DateTime(2025, 01, 10), result.Date);
            Assert.True(result.Data.FindAll(data => data.Attribute == FileReaderProviderA.PrefixStats + FileReaderProviderA.Separator + "TOTAL RESERVATIONS").Count == 1);
            Assert.True(result.Data.FindAll(data => data.Attribute == FileReaderProviderA.PrefixStats + FileReaderProviderA.Separator + "TOTAL RESERVATIONS BY GROUP").Count == 1);
            Assert.True(result.Data.FindAll(data => data.Attribute == FileReaderProviderA.PrefixStats + FileReaderProviderA.Separator + "OCCUPIED ROOMS").Count == 1);
            Assert.True(result.Data.FindAll(data => data.Attribute == FileReaderProviderA.PrefixRevenue + FileReaderProviderA.Separator + "AMEX").Count == 1);
            Assert.True(result.Data.FindAll(data => data.Attribute == FileReaderProviderA.PrefixRevenue + FileReaderProviderA.Separator + "MASTER CARD").Count == 1);
            Assert.True(result.Data.FindAll(data => data.Attribute == FileReaderProviderA.PrefixRevenue + FileReaderProviderA.Separator + "VISA").Count == 1);

            Assert.True(result.Data.Find(data => data.Attribute == FileReaderProviderA.PrefixStats + FileReaderProviderA.Separator + "TOTAL RESERVATIONS").Value == 10);
            Assert.True(result.Data.Find(data => data.Attribute == FileReaderProviderA.PrefixStats + FileReaderProviderA.Separator + "TOTAL RESERVATIONS BY GROUP").Value == 20);
            Assert.True(result.Data.Find(data => data.Attribute == FileReaderProviderA.PrefixStats + FileReaderProviderA.Separator + "OCCUPIED ROOMS").Value == 50);
            Assert.True(result.Data.Find(data => data.Attribute == FileReaderProviderA.PrefixRevenue + FileReaderProviderA.Separator + "AMEX").Value == 2322.23M);
            Assert.True(result.Data.Find(data => data.Attribute == FileReaderProviderA.PrefixRevenue + FileReaderProviderA.Separator + "MASTER CARD").Value == 211222.23M);
            Assert.True(result.Data.Find(data => data.Attribute == FileReaderProviderA.PrefixRevenue + FileReaderProviderA.Separator + "VISA").Value == 21128.23M);

        }
    }
}