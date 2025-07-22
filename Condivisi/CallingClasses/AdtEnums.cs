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
    BADGE = 1,
    ACS_USER_BADGE = 2,
    INTERNAL = 3,
    USER = 4,
    SITE = 5,
    LOCATION = 6,
    DEVICE = 7,
    ACS_GROUP = 8,
    ACS_CATEGORY = 9,
    ACS_BADGE_CATEGORY = 10,
    ACS_USER = 11,
    ACS_CATEGORY_GROUP = 12,
    ACS_TIME_CATEGORY = 13,
    ACS_DEVICE_GROUP = 14
}
