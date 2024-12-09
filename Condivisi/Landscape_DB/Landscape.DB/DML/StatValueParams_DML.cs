using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatValueParam
    {
        #region attributes
        DateTime    _DateStart;
        DateTime    _DateEnd;
        int         _SiteID;
        int         _LocationID;
        int         _DeviceID;
        int         _DeviceParentID;
        int         _AttribID;
        int         _DeviceModelID;
        int         _DeviceTypeID;
        int         _GroupMode; // 1: Day, 2: Week, 3: Month
        int         _FunctMode;
        int         _ChartMode;
        int         _ValueMin;
        int         _ValueMax;
        int         _RequestID;
        bool        _ForDevicePage;
        bool        _NoLegend;
        int         _PageNumber;
        int         _PageSize;
        #endregion

        #region properties
        public DateTime DateStart
        {
            get { return _DateStart; }
            set { _DateStart = value; }
        }
        public DateTime DateEnd
        {
            get { return _DateEnd; }
            set { _DateEnd = value; }
        }
        public int SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }
        public int LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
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
        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public int DeviceModelID
        {
            get { return _DeviceModelID; }
            set { _DeviceModelID = value; }
        }
        public int DeviceTypeID
        {
            get { return _DeviceTypeID; }
            set { _DeviceTypeID = value; }
        }
        public int GroupMode
        {
            get { return _GroupMode; }
            set { _GroupMode = value; }
        }
        public int FunctMode
        {
            get { return _FunctMode; }
            set { _FunctMode = value; }
        }
        public int ChartMode
        {
            get { return _ChartMode; }
            set { _ChartMode = value; }
        }
        public int ValueMin
        {
            get { return _ValueMin; }
            set { _ValueMin = value; }
        }
        public int ValueMax
        {
            get { return _ValueMax; }
            set { _ValueMax = value; }
        }
        public bool ForDevicePage
        {
            get { return _ForDevicePage; }
            set { _ForDevicePage = value; }
        }
        public bool NoLegend
        {
            get { return _NoLegend; }
            set { _NoLegend = value; }
        }
        public int RequestID
        {
            get { return _RequestID; }
            set { _RequestID = value; }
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
