using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class DeviceModel
    {
        #region attributes
        int?        _DeviceModelID;
        String      _DeviceModelName;
        String      _DeviceModelDescr;
        int         _DeviceModelDeviceTypeID;
        String      _DeviceTypeName;
        int         _DeviceModelDeviceBrandID;
        DateTime    _DeviceModelDeleteDate;
        int         _DeviceModelImgIconID;
        int         _TotalPages;
        int         _TotalCount;
        #endregion

        #region properties
        public int? DeviceModelID
        {
            get { return _DeviceModelID; }
            set { _DeviceModelID = value; }
        }
        public String DeviceModelName
        {
            get { return _DeviceModelName; }
            set { _DeviceModelName = value; }
        }
        public String DeviceModelDescr
        {
            get { return _DeviceModelDescr; }
            set { _DeviceModelDescr = value; }
        }
        public int DeviceModelDeviceTypeID
        {
            get { return _DeviceModelDeviceTypeID; }
            set { _DeviceModelDeviceTypeID = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public int DeviceModelDeviceBrandID
        {
            get { return _DeviceModelDeviceBrandID; }
            set { _DeviceModelDeviceBrandID = value; }
        }
        public DateTime DeviceModelDeleteDate
        {
            get { return _DeviceModelDeleteDate; }
            set { _DeviceModelDeleteDate = value; }
        }
        public int DeviceModelImgIconID
        {
            get { return _DeviceModelImgIconID; }
            set { _DeviceModelImgIconID = value; }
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
