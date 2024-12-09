using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AcsActiveGate
    {
        #region attributes
        int     _DeviceID;
        String  _DeviceName;
        String  _HWDeviceID;
        String  _HWGroupID;
        String  _AcsBadgeSN;
        String  _AcsBadgeCode;
        int     _AcsUserID;
        String  _AcsUserFullName;
        int     _DeviceParentID;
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
        public String HWDeviceID
        {
            get { return _HWDeviceID; }
            set { _HWDeviceID = value; }
        }
        public String HWGroupID
        {
            get { return _HWGroupID; }
            set { _HWGroupID = value; }
        }
        public String AcsBadgeSN
        {
            get { return _AcsBadgeSN; }
            set { _AcsBadgeSN = value; }
        }
        public String AcsBadgeCode
        {
            get { return _AcsBadgeCode; }
            set { _AcsBadgeCode = value; }
        }
        public int AcsUserID
        {
            get { return _AcsUserID; }
            set { _AcsUserID = value; }
        }
        public String AcsUserFullName
        {
            get { return _AcsUserFullName; }
            set { _AcsUserFullName = value; }
        }
        public int DeviceParentID
        {
            get { return _DeviceParentID; }
            set { _DeviceParentID = value; }
        }

        #endregion
    }
}
