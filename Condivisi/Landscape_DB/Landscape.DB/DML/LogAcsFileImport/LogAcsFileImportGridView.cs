using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.LogAcsFileImport
{
    public class LogAcsFileImportGridView
    {
        public int Id { get; set; }
        public DateTime DateLog { get; set; }
        public string Microservice { get; set; }
        public string ImportStatus { get; set; }
        public string Logger { get; set; }
        public string FullName { get; set; } 
        public string Message { get; set; }
        public bool HasAttachment { get; set; }

    }
}
