using System;
using System.IO;
using QAChallenge;
using Xunit;

namespace QAChallengeTest
{
    public class SampleFileBReaderTest
    {
        private const string Path = "assets";
        private const string SampleFile = "samplefileB1.txt";

        [Fact]
        public void GetFileData_ShouldReadSampleFileAndReturnData()
        {
            FileReaderProviderB reader = new FileReaderProviderB();
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = System.IO.Path.GetFullPath(System.IO.Path.Combine(baseDirectory, "..", ".."));
            string filePath = System.IO.Path.Combine(projectRoot, Path, SampleFile);

            // Ensure the file exists before attempting to read
            Assert.True(File.Exists(filePath), $"Test file not found at: {System.IO.Path.GetFullPath(filePath)}");

            byte[] fileBytes = File.ReadAllBytes(filePath);
            FileInformation result = reader.GetFileData(fileBytes);

            // TODO: Implement tests here.
        }
    }
}