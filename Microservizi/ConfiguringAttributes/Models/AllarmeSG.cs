using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Landscape.ConfiguringAttributes.Models
{
    public class AllarmeSGModel
    {
        public int IdImpiantoSrvSG { get; set; }
        public String HardwareId { get; set; }
        public String ZoneCodeId { get; set; }
        public String IdSiaMsg { get; set; }
        public String IdCNCTID { get; set; }
        public String FullMessage { get; set; }
    }
}