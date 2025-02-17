using System;

namespace WriteLog.Models
{

    public partial class LogPar
    {
        public string Message { get; set; }
        public string Logger { get; set; }
    }

    public partial class LogParCom
    {
        public string IpAdress { get; set; }
        public string User { get; set; }
        public string Thread { get; set; }
        public string Microservizio {  get; set; }
    }

    public partial class LogDati
    {
        public LogPar App { get; set; }
        public LogParCom logCom { get; set; }
        public int Tipo { get; set; }
        public Exception Err { get; set; }
    }

}
