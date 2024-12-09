using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusMaintenance
    {
        #region attributes
        int         _DeviceID;
        String      _DeviceName;
        int         _DeviceTypeID;
        String      _DeviceTypeName;
        int         _DeviceClassID;
        int         _LocationID;
        int         _DeviceTypeIconID;
        DateTime    _DeviceOnMaintenanceDate;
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
        public int DeviceTypeID
        {
            get { return _DeviceTypeID; }
            set { _DeviceTypeID = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public int DeviceClassID
        {
            get { return _DeviceClassID; }
            set { _DeviceClassID = value; }
        }
        public int LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public int DeviceTypeIconID
        {
            get { return _DeviceTypeIconID; }
            set { _DeviceTypeIconID = value; }
        }
        public DateTime DeviceOnMaintenanceDate
        {
            get { return _DeviceOnMaintenanceDate; }
            set { _DeviceOnMaintenanceDate = value; }
        }
        #endregion
    }
}
