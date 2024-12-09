using System;
using System.Collections.Generic;

namespace PSIM2.DB.DML
{
    public class StatusAlarmStateUpdParam
    {
        #region attributes
        int _DeviceID;
        int _StatusID;
        int _AlarmStateID;
        #endregion

        #region properties
        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public int StatusID
        {
            get { return _StatusID; }
            set { _StatusID = value; }
        }
        public int AlarmStateID
        {
            get { return _AlarmStateID; }
            set { _AlarmStateID = value; }
        }
        #endregion
    }
}
