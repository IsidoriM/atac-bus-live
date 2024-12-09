using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class NotifyLevelAllowDevice
    {
        #region attributes
        int     _DeviceID;
        String  _DeviceName;
        #endregion

        #region properties
        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        #endregion
    }
}