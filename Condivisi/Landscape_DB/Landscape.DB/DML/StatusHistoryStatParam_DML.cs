using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusHistoryStatParam
    {
        #region attributes
        int         _CountMode;
        int         _GroupMode;
        int         _TimeMode;
        DateTime    _DateFrom;
        DateTime    _DateTo;
        String      _DeviceID;
        String      _DeviceTypeID;
        String      _DeviceModelID;
        String      _LocationID;
        String      _SiteID;
        String      _AttribID;
        String      _MultiAttribStateID;
        bool        _AddCharts;
        int         _ChartType;
        int         _PageNumber;
        int         _PageSize;
        #endregion

        #region properties
        public int CountMode
        {
            get { return _CountMode; }
            set { _CountMode = value; }
        }
        public int GroupMode
        {
            get { return _GroupMode; }
            set { _GroupMode = value; }
        }
        public int TimeMode
        {
            get { return _TimeMode; }
            set { _TimeMode = value; }
        }
        public DateTime DateFrom
        {
            get { return _DateFrom; }
            set { _DateFrom = value; }
        }
        public DateTime DateTo
        {
            get { return _DateTo; }
            set { _DateTo = value; }
        }
        public String DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public String DeviceTypeID
        {
            get { return _DeviceTypeID; }
            set { _DeviceTypeID = value; }
        }
        public String DeviceModelID
        {
            get { return _DeviceModelID; }
            set { _DeviceModelID = value; }
        }
        public String LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public String SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }
        public String AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public String MultiAttribStateID
        {
            get { return _MultiAttribStateID; }
            set { _MultiAttribStateID = value; }
        }
        public bool AddCharts
        {
            get { return _AddCharts; }
            set { _AddCharts = value; }
        }
        public int ChartType
        {
            get { return _ChartType; }
            set { _ChartType = value; }
        }
        public int PageNumber
        {
            get { return _PageNumber; }
            set { _PageNumber = value; }
        }
        public int PageSize
        {
            get { return _PageSize; }
            set { _PageSize = value; }
        }
        #endregion
    }
}
