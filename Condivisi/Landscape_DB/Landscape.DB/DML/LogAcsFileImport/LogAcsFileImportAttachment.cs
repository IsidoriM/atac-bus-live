using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML.LogAcsFileImport
{
    public class LogAcsFileImportAttachment
    {
        public int Id { get; set; }
        public int ImportLogId { get; set; }
        public string FileType { get; set; }
        public string FileName { get; set; }
        public byte[] FileData { get; set; }
        public DateTime DateCreated { get; set; }
    }

}
