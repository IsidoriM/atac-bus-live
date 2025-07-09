using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public enum AdtAction
{
    LOGIN = 1,
    ADD = 2,
    UPD = 3,
    DEL = 4,
    GENERIC_MICROSERVICE_CALL = 5,
    GENERIC_BRIDGE_CALL =6
}

public enum AdtType
{
   INFO = 1,
   WARNING = 2,
   ERROR = 3,
   DEBUG = 4
}

public enum AdtEntityType
{
   CHIAVE = 1,
   ASSEGNAZ_CHIAVE = 2
}
