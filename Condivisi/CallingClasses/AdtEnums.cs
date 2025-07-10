using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public enum AdtAction
{
    LOGIN_SUCCESS = 1,
    ADD = 2,
    UPD = 3,
    DEL = 4,
    GENERIC_MICROSERVICE_CALL = 5,
    GENERIC_BRIDGE_CALL = 6,
    LOGIN_DENIED = 7,
    CHANGE_PASSWORD = 8,
    CHANGE_ROLE = 9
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
    ASSEGNAZ_CHIAVE = 2,
    INTERNO = 3,
    USER = 4
}
