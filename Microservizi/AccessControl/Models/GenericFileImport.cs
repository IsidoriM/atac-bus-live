using System;
using System.Collections.Generic;

namespace Landscape.AccessControl.Models
{
    public class GenericFileImport
    {
        public string RequestID { get; set; }
        public string FileName { get; set; }
        public byte[] Data { get; set; }
        public DateTime RequestDate { get; set; }
        public int UserID { get; set; }

        public int RowsToImport { get; set; }
        public int RowsWithErrors { get; set; }
        public FileRowError[] RowsErrors { get; set; }
        public string ErrorMessage { get; set; }
        public int Status { get; set; }
    }

    public class FileRowError
    {
        public int RowIndex { get; set; }
        public string ErrMessage { get; set; }

        public FileRowError(int row, string error)
        {
            RowIndex = row;
            ErrMessage = error;
        }
    }

    public enum FileStatus
    {
        PARSING = 1,
        PARSED = 2,
        PROCESSING = 3,
        PROCESSED = 4,
        ERROR = 5,

    }
}
