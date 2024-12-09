using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AcsCommand
    {
        #region attributes
        int         _AcsCommandID;
        DateTime    _AcsCommandDate;
        DateTime?   _AcsCommandStartDate;
        DateTime?   _AcsCommandEndDate;
        int         _DeviceID;
        int         _DeviceParentID;
        String      _DeviceName;
        int         _PmlDeviceID;
        String      _DeviceHardwareID;
        int         _AcsCommandTypeID;
        String      _AcsCommandTypeName;
        int         _AcsBadgeID;
        String      _AcsBadgeCode;
        int         _AcsBadgeTypeID;
        #endregion

        #region properties
        public int AcsCommandID
        {
            get { return _AcsCommandID; }
            set { _AcsCommandID = value; }
        }
        public DateTime AcsCommandDate
        {
            get { return _AcsCommandDate; }
            set { _AcsCommandDate = value; }
        }
        public DateTime? AcsCommandStartDate
        {
            get { return _AcsCommandStartDate; }
            set { _AcsCommandStartDate = value; }
        }
        public DateTime? AcsCommandEndDate
        {
            get { return _AcsCommandEndDate; }
            set { _AcsCommandEndDate = value; }
        }
        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public int DeviceParentID
        {
            get { return _DeviceParentID; }
            set { _DeviceParentID = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public int PmlDeviceID
        {
            get { return _PmlDeviceID; }
            set { _PmlDeviceID = value; }
        }
        public String DeviceHardwareID
        {
            get { return _DeviceHardwareID; }
            set { _DeviceHardwareID = value; }
        }
        public int AcsCommandTypeID
        {
            get { return _AcsCommandTypeID; }
            set { _AcsCommandTypeID = value; }
        }
        public String AcsCommandTypeName
        {
            get { return _AcsCommandTypeName; }
            set { _AcsCommandTypeName = value; }
        }
        public int AcsBadgeID
        {
            get { return _AcsBadgeID; }
            set { _AcsBadgeID = value; }
        }
        public String AcsBadgeCode
        {
            get { return _AcsBadgeCode; }
            set { _AcsBadgeCode = value; }
        }
        public int AcsBadgeTypeID
        {
            get { return _AcsBadgeTypeID; }
            set { _AcsBadgeTypeID = value; }
        }
        #endregion
    }
}
