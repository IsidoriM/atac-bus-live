using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatValueResult
    {
        public List<StatValue> Data;
        public String LineChart;
        public int Count;
        public int RequestID;
    }
    public class StatValue
    {
        #region attributes

        DateTime? _ValueTime;
        int _NumbYear;
        int _NumbTime;
        String _DeviceName;
        String _AttribName;
        Decimal? _Value;
        String _LocationName;
        String _DeviceModelName;
        String _DeviceTypeName;
        String _DisplayTime;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public DateTime? ValueTime
        {
            get { return _ValueTime; }
            set { _ValueTime = value; }
        }
        public int NumbYear
        {
            get { return _NumbYear; }
            set { _NumbYear = value; }
        }
        public int NumbTime
        {
            get { return _NumbTime; }
            set { _NumbTime = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public String AttribName
        {
            get { return _AttribName; }
            set { _AttribName = value; }
        }
        public Decimal? Value
        {
            get { return _Value; }
            set { _Value = value; }
        }
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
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
        public String DisplayTime
        {
            get { return _DisplayTime; }
            set { _DisplayTime = value; }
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
