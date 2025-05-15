using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusHistoryParam
    {
        #region attributes
        int _StatusHistoryID;
        int _DeviceID;
        bool _GetChildren;
        bool? _FromPML;
        int _DeviceClassID;
        int _DeviceTypeID;
        int _AttribID;
        int _MultiAttribStateID;
        int _MaxAlarmStateID;
        int _MaxPriorityID;
        int _DeviceModelID;
        int _SiteID;
        int _LocationID;
        int _PlanID;
        int _MaxRows;
        String _AttribList;
        DateTime? _DateMin;
        DateTime? _DateMax;
        int[] _Tenants;
        int _MultiAttribStateClassID;
        int _PageNumber;
        int _PageSize;
        int _UserID;
        #endregion

        #region properties
        public int StatusHistoryID
        {
            get { return _StatusHistoryID; }
            set { _StatusHistoryID = value; }
        }
        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }
        public bool GetChildren
        {
            get { return _GetChildren; }
            set { _GetChildren = value; }
        }
        public bool? FromPML
        {
            get { return _FromPML; }
            set { _FromPML = value; }
        }
        public int DeviceClassID
        {
            get { return _DeviceClassID; }
            set { _DeviceClassID = value; }
        }
        public int DeviceTypeID
        {
            get { return _DeviceTypeID; }
            set { _DeviceTypeID = value; }
        }
        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public int MultiAttribStateID
        {
            get { return _MultiAttribStateID; }
            set { _MultiAttribStateID = value; }
        }
        public int MaxAlarmStateID
        {
            get { return _MaxAlarmStateID; }
            set { _MaxAlarmStateID = value; }
        }
        public int MaxPriorityID
        {
            get { return _MaxPriorityID; }
            set { _MaxPriorityID = value; }
        }
        public int DeviceModelID
        {
            get { return _DeviceModelID; }
            set { _DeviceModelID = value; }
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
        public int PlanID
        {
            get { return _PlanID; }
            set { _PlanID = value; }
        }
        public DateTime? DateMin
        {
            get { return _DateMin; }
            set { _DateMin = value; }
        }
        public DateTime? DateMax
        {
            get { return _DateMax; }
            set { _DateMax = value; }
        }
        public int MaxRows
        {
            get { return _MaxRows; }
            set { _MaxRows = value; }
        }
        public String AttribList
        {
            get { return _AttribList; }
            set { _AttribList = value; }
        }
        public int[] Tenants
        {
            get { return _Tenants; }
            set { _Tenants = value; }
        }
        public int MultiAttribStateClassID
        {
            get { return _MultiAttribStateClassID; }
            set { _MultiAttribStateClassID = value; }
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
        public int UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }
        #endregion
    }
}
