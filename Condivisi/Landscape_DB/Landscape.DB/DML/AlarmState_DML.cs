using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AlarmState
    {
        #region attributes
        int     _AlarmStateID;
        String  _AlarmStateName;
        String  _AlarmStateDescr;
        #endregion

        #region properties
        public int AlarmStateID
        {
            get { return _AlarmStateID; }
            set { _AlarmStateID = value; }
        }
        public String AlarmStateName
        {
            get { return _AlarmStateName; }
            set { _AlarmStateName = value; }
        }
        public String AlarmStateDescr
        {
            get { return _AlarmStateDescr; }
            set { _AlarmStateDescr = value; }
        }
        #endregion
    }
}
