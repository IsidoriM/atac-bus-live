using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class EmmaAlarm
    {
        #region attributes
        int     _EmmaAlarmMultiAttribStateID;
        String  _EmmaAlarmCdService;
        String  _EmmaAlarmCdScenario;
        int     _EmmaAlarmMode;
        bool    _EmmaOnlyEvent;
        #endregion

        #region properties
        public int EmmaAlarmMultiAttribStateID
        {
            get { return _EmmaAlarmMultiAttribStateID; }
            set { _EmmaAlarmMultiAttribStateID = value; }
        }
        public String EmmaAlarmCdService
        {
            get { return _EmmaAlarmCdService; }
            set { _EmmaAlarmCdService = value; }
        }
        public String EmmaAlarmCdScenario
        {
            get { return _EmmaAlarmCdScenario; }
            set { _EmmaAlarmCdScenario = value; }
        }
        public int EmmaAlarmMode
        {
            get { return _EmmaAlarmMode; }
            set { _EmmaAlarmMode = value; }
        }
        public bool EmmaOnlyEvent
        {
            get { return _EmmaOnlyEvent; }
            set { _EmmaOnlyEvent = value; }
        }
        #endregion
    }
}
