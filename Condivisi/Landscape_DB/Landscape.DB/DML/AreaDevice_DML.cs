using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AreaDevice
    {
        #region attributes
        int?    _AreaDeviceID;
        int     _AreaDeviceAreaID;
        int     _AreaDeviceDeviceID;
        String  _AreaName;
        String  _DeviceName;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int? AreaDeviceID
        {
            get { return _AreaDeviceID; }
            set { _AreaDeviceID = value; }
        }
        public int AreaDeviceAreaID
        {
            get { return _AreaDeviceAreaID; }
            set { _AreaDeviceAreaID = value; }
        }
        public int AreaDeviceDeviceID
        {
            get { return _AreaDeviceDeviceID; }
            set { _AreaDeviceDeviceID = value; }
        }
        public String AreaName
        {
            get { return _AreaName; }
            set { _AreaName = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public int TotalPages
        {
            get { return _TotalPages; }
            set { _TotalPages = value; }
        }
        public int TotalCount
        {
            get { return _TotalCount; }
            set { _TotalCount = value; }
        }
        #endregion
    }
}
