using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatCountParam
    {
        #region attributes
        DateTime _DateStart;
        DateTime _DateEnd;
        int _DeviceID;
        int _AttribID;
        int _GroupMode; // 1: Day, 2: Week, 3: Month
        int _ChartMode;
        int _RequestID;
        bool _NoLegend;
        String _typeExport;
        int _PageNumber;
        int _PageSize;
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
        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public int GroupMode
        {
            get { return _GroupMode; }
            set { _GroupMode = value; }
        }
        public int ChartMode
        {
            get { return _ChartMode; }
            set { _ChartMode = value; }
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
        public String TypeExport
        {
            get { return _typeExport; }
            set { _typeExport = value; }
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
