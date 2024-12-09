using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.PML
{
    public class EdgeStatusUpd
    {
        public string PmlName;
        public StatusUpdParams Status;

        public EdgeStatusUpd(string pmlName, StatusUpdParams status)
        {
            PmlName = pmlName;
            Status = status;
        }
    }
}
