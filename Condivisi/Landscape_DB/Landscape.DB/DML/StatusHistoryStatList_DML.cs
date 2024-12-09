using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    [Serializable]
    public class StatusHistoryStatList : ICloneable
    {
        #region attributes
        int         _StatusHistoryID;
        int         _StatusHistoryDeviceID;
		DateTime	_StatusHistoryDate;
		DateTime	_StatusHistoryEndDate;
		int         _StatusHistoryAttribID;
        int         _StatusHistoryMultiAttribID;
        int         _StatusHistoryMultiAttribStateID;
        int         _Duration;
        String      _AlarmDescr;
        String      _MultiAttribStateName;
        String      _DeviceName;
        String      _DeviceModelName;
        String      _DeviceTypeName;
        String      _LocationName;
        String      _SiteName;
        String      _AttribName;
        #endregion

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        #region properties
        public int StatusHistoryID
        {
            get { return _StatusHistoryID; }
            set { _StatusHistoryID = value; }
        }
        public int StatusHistoryDeviceID
        {
            get { return _StatusHistoryDeviceID; }
            set { _StatusHistoryDeviceID = value; }
        }
        public DateTime StatusHistoryDate
        {
            get { return _StatusHistoryDate; }
            set { _StatusHistoryDate = value; }
        }
        public DateTime StatusHistoryEndDate
        {
            get { return _StatusHistoryEndDate; }
            set { _StatusHistoryEndDate = value; }
        }
        public int StatusHistoryAttribID
        {
            get { return _StatusHistoryAttribID; }
            set { _StatusHistoryAttribID = value; }
        }
        public int StatusHistoryMultiAttribID
        {
            get { return _StatusHistoryMultiAttribID; }
            set { _StatusHistoryMultiAttribID = value; }
        }
        public int StatusHistoryMultiAttribStateID
        {
            get { return _StatusHistoryMultiAttribStateID; }
            set { _StatusHistoryMultiAttribStateID = value; }
        }
        public int Duration
        {
            get { return _Duration; }
            set { _Duration = value; }
        }
        public String AlarmDescr
        {
            get { return _AlarmDescr; }
            set { _AlarmDescr = value; }
        }
        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public String DeviceModelName
        {
            get { return _DeviceModelName; }
            set { _DeviceModelName = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
        }
        public String SiteName
        {
            get { return _SiteName; }
            set { _SiteName = value; }
        }
        public String AttribName
        {
            get { return _AttribName; }
            set { _AttribName = value; }
        }
        #endregion
    }
}
