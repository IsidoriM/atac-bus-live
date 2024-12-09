using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusAlarm
    {
        #region attributes
        int         _StatusID;
        DateTime?   _StatusUpdate;
        int         _Elapsed;
        int         _AreaID;
        int         _DeviceID;
        String      _DeviceName;
        bool        _IsArea;
        String      _StatusDescr;
        bool        _AlarmArea;
        String      _DeviceSerialNumb;
        int         _DeviceTypeID;
        String      _DeviceTypeName;
        int         _IconId;
        int         _StatusAttribID;
        int         _StatusMultiAttribID;
        String      _MultiAttribName;
        int         _StatusMultiAttribStateID;
        String      _MultiAttribStateName;
        int         _MultiAttribStatePriorityID;
        int         _StatePriorityID;
        String      _StatePriorityName;
        int         _AlarmStateID;
        String      _AlarmStateName;
        int         _StatusProcedureID;
        bool        _StatusProcedureMandatory;
        String      _MarkerColor;
        String      _TextColor;
        String      _TextBgColor;
        int         _StatusStatusHistoryID;
        int         _CamRecRequestID;
        int         _DeviceModelID;
        String      _DeviceModelName;
        int         _DeviceClassID;
        String      _DeviceClassName;
        int         _TagID;
        String      _TagName;
        int         _SiteID;
        String      _SiteName;
        int         _LocationID;
        String      _LocationName;
        int         _SubLocationID;
        int         _ParentLocationID;
        int         _PlanID;
        String      _PlanName;
        int         _DeviceParentID;
        int         _NodeLevel;
        #endregion

        #region properties
        public int StatusID
        {
            get { return _StatusID; }
            set { _StatusID = value; }
        }
        public DateTime? StatusUpdate
        {
            get { return _StatusUpdate; }
            set { _StatusUpdate = value; }
        }
        public int Elapsed
        {
            get { return _Elapsed; }
            set { _Elapsed = value; }
        }
        public int AreaID
        {
            get { return _AreaID; }
            set { _AreaID = value; }
        }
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
        public bool IsArea
        {
            get { return _IsArea; }
            set { _IsArea = value; }
        }
        public String StatusDescr
        {
            get { return _StatusDescr; }
            set { _StatusDescr = value; }
        }
        public bool AlarmArea
        {
            get { return _AlarmArea; }
            set { _AlarmArea = value; }
        }
        public String DeviceSerialNumb
        {
            get { return _DeviceSerialNumb; }
            set { _DeviceSerialNumb = value; }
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
        public int IconId
        {
            get { return _IconId; }
            set { _IconId = value; }
        }
        public int StatusAttribID
        {
            get { return _StatusAttribID; }
            set { _StatusAttribID = value; }
        }
        public int StatusMultiAttribID
        {
            get { return _StatusMultiAttribID; }
            set { _StatusMultiAttribID = value; }
        }
        public String MultiAttribName
        {
            get { return _MultiAttribName; }
            set { _MultiAttribName = value; }
        }
        public int StatusMultiAttribStateID
        {
            get { return _StatusMultiAttribStateID; }
            set { _StatusMultiAttribStateID = value; }
        }
        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
        }
        public int MultiAttribStatePriorityID
        {
            get { return _MultiAttribStatePriorityID; }
            set { _MultiAttribStatePriorityID = value; }
        }
        public int StatePriorityID
        {
            get { return _StatePriorityID; }
            set { _StatePriorityID = value; }
        }
        public String StatePriorityName
        {
            get { return _StatePriorityName; }
            set { _StatePriorityName = value; }
        }
        public int AlarmStateID
        {
            get { return _AlarmStateID; }
            set { _AlarmStateID = value; }
        }
        public String AlarmStateName
        {
            get { return _AlarmStateName; }
            set { _AlarmStateName = value; }
        }
        public int StatusProcedureID
        {
            get { return _StatusProcedureID; }
            set { _StatusProcedureID = value; }
        }
        public bool StatusProcedureMandatory
        {
            get { return _StatusProcedureMandatory; }
            set { _StatusProcedureMandatory = value; }
        }
        public String MarkerColor
        {
            get { return _MarkerColor; }
            set { _MarkerColor = value; }
        }
        public String TextColor
        {
            get { return _TextColor; }
            set { _TextColor = value; }
        }
        public String TextBgColor
        {
            get { return _TextBgColor; }
            set { _TextBgColor = value; }
        }
        public int StatusStatusHistoryID
        {
            get { return _StatusStatusHistoryID; }
            set { _StatusStatusHistoryID = value; }
        }
        public int CamRecRequestID
        {
            get { return _CamRecRequestID; }
            set { _CamRecRequestID = value; }
        }
        public int DeviceModelID
        {
            get { return _DeviceModelID; }
            set { _DeviceModelID = value; }
        }
        public String DeviceModelName
        {
            get { return _DeviceModelName; }
            set { _DeviceModelName = value; }
        }
        public int DeviceClassID
        {
            get { return _DeviceClassID; }
            set { _DeviceClassID = value; }
        }
        public String DeviceClassName
        {
            get { return _DeviceClassName; }
            set { _DeviceClassName = value; }
        }
        public int TagID
        {
            get { return _TagID; }
            set { _TagID = value; }
        }
        public String TagName
        {
            get { return _TagName; }
            set { _TagName = value; }
        }
        public int SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }
        public String SiteName
        {
            get { return _SiteName; }
            set { _SiteName = value; }
        }
        public int LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
        }
        public int SubLocationID
        {
            get { return _SubLocationID; }
            set { _SubLocationID = value; }
        }
        public int ParentLocationID
        {
            get { return _ParentLocationID; }
            set { _ParentLocationID = value; }
        }
        public int PlanID
        {
            get { return _PlanID; }
            set { _PlanID = value; }
        }
        public String PlanName
        {
            get { return _PlanName; }
            set { _PlanName = value; }
        }
        public int DeviceParentID
        {
            get { return _DeviceParentID; }
            set { _DeviceParentID = value; }
        }
        public int NodeLevel
        {
            get { return _NodeLevel; }
            set { _NodeLevel = value; }
        }
        #endregion
    }
}


