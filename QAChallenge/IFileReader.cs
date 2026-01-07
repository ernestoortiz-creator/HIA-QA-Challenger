namespace QAChallenge
{
    public interface IFileReader
    {
        FileInformation GetFileData(byte[] fileData);
    }
}