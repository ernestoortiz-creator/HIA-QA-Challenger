using System;
using System.Collections.Generic;

namespace QAChallenge
{
    public class FileInformation
    {
        public DateTime Date { get; set; }
        public List<FileData> Data { get; set; } = new List<FileData>();
    }
}