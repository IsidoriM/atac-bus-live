using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.LogAcsFileImport
{
    public class LogAcsFileImport
    {
        public int Id { get; set; }
        public DateTime DateLog { get; set; }
        public string Microservice { get; set; }
        public string ImportType { get; set; }
        public string EntityTargeted { get; set; }
        public ImportStatus ImportStatus { get; set; }
        public LevelLog LevelLog { get; set; }
        public string Thread { get; set; }
        public string Logger { get; set; }
        public int LogOperatorUserID { get; set; }
        public string Message { get; set; }
        public int RowsToImport { get; set; }
        public int RowsWithErrors { get; set; }
        public string FileName { get; set; }
        public string FileMimeType { get; set; }
        public byte[] FileData { get; set; }


        public string FullName { get; set; }


    }
    public enum ImportStatus
    {
        PENDING,
        PARSING,
        PARSED,
        ERROR,
        COMPLETED
    }

    public enum LevelLog
    {
        INFO,
        WARN,
        ERROR,
        DEBUG
    }
}
