using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class DeviceStatusIcon
    {
        #region attributes
        int?    _DeviceStatusIconID;
        int     _DeviceStatusIconDeviceTypeID;
	    int     _DeviceStatusIconMultiAttribStateID;
        int     _DeviceStatusIconIconID;
        String  _DeviceTypeName;
        String  _MultiAttribStateName;
        String  _IconName;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int? DeviceStatusIconID
        {
            get { return _DeviceStatusIconID; }
            set { _DeviceStatusIconID = value; }
        }
        public int DeviceStatusIconDeviceTypeID
        {
            get { return _DeviceStatusIconDeviceTypeID; }
            set { _DeviceStatusIconDeviceTypeID = value; }
        }
        public int DeviceStatusIconMultiAttribStateID
        {
            get { return _DeviceStatusIconMultiAttribStateID; }
            set { _DeviceStatusIconMultiAttribStateID = value; }
        }
        public int DeviceStatusIconIconID
        {
            get { return _DeviceStatusIconIconID; }
            set { _DeviceStatusIconIconID = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
        }
        public String IconName
        {
            get { return _IconName; }
            set { _IconName = value; }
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
