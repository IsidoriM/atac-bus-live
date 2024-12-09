using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class DeviceType
    {
        #region attributes
        int?        _DeviceTypeID;
        String      _DeviceTypeName;
        String      _DeviceTypeDescr;
        String      _DevicePageUrl;
	    int         _DeviceTypeDeviceClassID;
	    int         _DeviceTypeIconID;
        int         _DeviceTypeImgIconID;
        int        _TotalPages;
        int        _TotalCount;
        #endregion

        #region properties
        public int? DeviceTypeID
        {
            get { return _DeviceTypeID; }
            set { _DeviceTypeID = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public String DeviceTypeDescr
        {
            get { return _DeviceTypeDescr; }
            set { _DeviceTypeDescr = value; }
        }
        public String DevicePageUrl
        {
            get { return _DevicePageUrl; }
            set { _DevicePageUrl = value; }
        }
        public int DeviceTypeDeviceClassID
        {
            get { return _DeviceTypeDeviceClassID; }
            set { _DeviceTypeDeviceClassID = value; }
        }
        public int DeviceTypeIconID
        {
            get { return _DeviceTypeIconID; }
            set { _DeviceTypeIconID = value; }
        }
        public int DeviceTypeImgIconID
        {
            get { return _DeviceTypeImgIconID; }
            set { _DeviceTypeImgIconID = value; }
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
