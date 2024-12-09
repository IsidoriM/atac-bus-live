using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusHistoryStat
    {
        #region attributes
        int         _Year;
        int         _Month;
        DateTime?   _Day;
        int         _Count;
        String      _DeviceName;
        String      _DeviceTypeName;
        String      _DeviceModelName;
        String      _LocationName;
        String      _SiteName;
        String      _AlarmDescr;
        int         _TotalCount;
        int         _TotalPages;
        #endregion

        #region properties
        public int Year
        {
            get { return _Year; }
            set { _Year = value; }
        }
        public int Month
        {
            get { return _Month; }
            set { _Month = value; }
        }
        public DateTime? Day
        {
            get { return _Day; }
            set { _Day = value; }
        }
        public int Count
        {
            get { return _Count; }
            set { _Count = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public String DeviceTypeName
        {
            get { return _DeviceTypeName; }
            set { _DeviceTypeName = value; }
        }
        public String DeviceModelName
        {
            get { return _DeviceModelName; }
            set { _DeviceModelName = value; }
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
        public String AlarmDescr
        {
            get { return _AlarmDescr; }
            set { _AlarmDescr = value; }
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
