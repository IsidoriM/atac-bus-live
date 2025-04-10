using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.LogAcsFileImport
{
    public class LogAcsFileImportDetail
    {
        public int Id { get; set; }
        public int ImportLogId { get; set; }
        public int RowIndex { get; set; }
        public string RowErrMessage { get; set; }
        public bool IsRowImportedOk { get; set; }
        public string ValidationStatus { get; set; }
        public string OriginalData { get; set; }
    }
}
