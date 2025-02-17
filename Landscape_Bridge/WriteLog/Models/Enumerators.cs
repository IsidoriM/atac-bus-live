using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WriteLog.Models
{
    public static class Enumerators
    {
        public enum LevelVar
        {
            FATAL = 1, ERROR = 2, WARN = 3, INFO = 4
        }

        public enum TipoEsito
        {
            OK,
            KO,
            NF
        };
    }
}
