using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace WriteLog.Models
{
    [Table("LogLandscape")]
    public partial class LogLandscape
    {
        public long id { get; set; }

        public DateTime DateLog { get; set; }

        public string IpAdress { get; set; }

        public string UserLog { get; set; }

        public string Microservice { get; set; }

        public string LevelLog { get; set; }

        public string Thread { get; set; }

        public string Logger { get; set; }

        public string Message { get; set; }

        public string Exception { get; set; }
    }
}
