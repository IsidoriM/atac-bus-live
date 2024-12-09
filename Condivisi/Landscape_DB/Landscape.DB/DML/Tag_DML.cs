using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Tag
    {
        #region attributes
        int     _TagID;
        String  _TagName;
        String  _TagDescr;
        int     _TagDeviceTypeID;
        String  _DeviceTypeName;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int TagID
        {
            get { return _TagID; }
            set { _TagID = value; }
        }
        public String TagName
        {
            get { return _TagName; }
            set { _TagName = value; }
        }
        public String TagDescr
        {
            get { return _TagDescr; }
            set { _TagDescr = value; }
        }
        public int TagDeviceTypeID
        {
            get { return _TagDeviceTypeID; }
            set { _TagDeviceTypeID = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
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
