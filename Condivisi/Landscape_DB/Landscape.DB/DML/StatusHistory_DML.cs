using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusHistory
    {
        #region attributes
        int         _StatusHistoryID;
        DateTime?   _StatusHistoryDate;
        DateTime?   _StatusHistoryEndDate;
        int         _Elapsed;
        int         _UserID;
        String      _UserName;
        int         _DeviceID;
        String      _DeviceName;
        String      _DeviceSerialNumb;
        int         _DeviceTypeID;
        String      _DeviceTypeName;
        int         _IconId;
        int         _DeviceModelID;
        String      _DeviceModelName;
        int         _DeviceClassID;
        String      _DeviceClassName;
        int         _TagID;
        String      _TagName;
        int         _AttribID;
        String      _AttribName;
        int         _ValueTypeID;
        int         _MultiAttribID;
        String      _MultiAttribName;
        int         _MultiAttribStateID;
        String      _MultiAttribStateName;
        int         _StatusHistoryValueInteger;
        Decimal     _StatusHistoryValueDecimal;
        String      _StatusHistoryValueVarchar;
        DateTime?   _StatusHistoryValueDateTime;
        String      _DisplayValue;
        String      _ValueTypeRegEx;
        bool        _ValueMandatory;
        int         _StatePriorityID;
        int         _AlarmStateID;
        String      _AlarmStateName;
        String      _StatePriorityColorText;
        String      _StatePriorityColorBg;
        String      _StatePriorityColorMarker;
        int         _CamRecRequestID;
        int         _SiteID;
        String      _SiteName;
        int         _LocationID;
        String      _LocationName;
        int         _PlanID;
        String      _PlanName;
        String      _StatusHistoryInfo;
        int         _StatusHistoryStatusID;
        int         _DeviceParentID;
        int         _NodeLevel;
        string         _MultiAttribStateClassDescr;
        String      _MultiAttribStateClassName;
        int         _StatusHistoryMultiAttribStateClassID;
        DateTime?   _StatusHistoryFeedbackDate;
        int         _StatusHistoryUserFeedbackID;
        string         _StatusHistoryUserFeedbackName;
        int         _StatusHistoryUserFeedbackRole;
        DateTime?   _StatusHistoryUserFeedbackDate;
        int         _TotalPages;
        int         _TotalCount;
        #endregion

        #region properties
        public int StatusHistoryID
        {
            get { return _StatusHistoryID; }
            set { _StatusHistoryID = value; }
        }
        public DateTime? StatusHistoryDate
        {
            get { return _StatusHistoryDate; }
            set { _StatusHistoryDate = value; }
        }
        public DateTime? StatusHistoryEndDate
        {
            get { return _StatusHistoryEndDate; }
            set { _StatusHistoryEndDate = value; }
        }
        public int Elapsed
        {
            get { return _Elapsed; }
            set { _Elapsed = value; }
        }
        public int UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }
        public String UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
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
        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public String AttribName
        {
            get { return _AttribName; }
            set { _AttribName = value; }
        }
        public int ValueTypeID
        {
            get { return _ValueTypeID; }
            set { _ValueTypeID = value; }
        }
        public int MultiAttribID
        {
            get { return _MultiAttribID; }
            set { _MultiAttribID = value; }
        }
        public String MultiAttribName
        {
            get { return _MultiAttribName; }
            set { _MultiAttribName = value; }
        }
        public int MultiAttribStateID
        {
            get { return _MultiAttribStateID; }
            set { _MultiAttribStateID = value; }
        }
        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
        }
        public int StatusHistoryValueInteger
        {
            get { return _StatusHistoryValueInteger; }
            set { _StatusHistoryValueInteger = value; }
        }
        public Decimal StatusHistoryValueDecimal
        {
            get { return _StatusHistoryValueDecimal; }
            set { _StatusHistoryValueDecimal = value; }
        }
        public String StatusHistoryValueVarchar
        {
            get { return _StatusHistoryValueVarchar; }
            set { _StatusHistoryValueVarchar = value; }
        }
        public DateTime? StatusHistoryValueDateTime
        {
            get { return _StatusHistoryValueDateTime; }
            set { _StatusHistoryValueDateTime = value; }
        }
        public String DisplayValue
        {
            get { return _DisplayValue; }
            set { _DisplayValue = value; }
        }
        public String ValueTypeRegEx
        {
            get { return _ValueTypeRegEx; }
            set { _ValueTypeRegEx = value; }
        }
        public bool ValueMandatory
        {
            get { return _ValueMandatory; }
            set { _ValueMandatory = value; }
        }
        public int StatePriorityID
        {
            get { return _StatePriorityID; }
            set { _StatePriorityID = value; }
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
        public String StatePriorityColorText
        {
            get { return _StatePriorityColorText; }
            set { _StatePriorityColorText = value; }
        }
        public String StatePriorityColorBg
        {
            get { return _StatePriorityColorBg; }
            set { _StatePriorityColorBg = value; }
        }
        public String StatePriorityColorMarker
        {
            get { return _StatePriorityColorMarker; }
            set { _StatePriorityColorMarker = value; }
        }
        public int CamRecRequestID
        {
            get { return _CamRecRequestID; }
            set { _CamRecRequestID = value; }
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

        public String StatusHistoryInfo
        {
            get { return _StatusHistoryInfo; }
            set { _StatusHistoryInfo = value; }
        }
        public int DeviceParentID
        {
            get { return _DeviceParentID; }
            set { _DeviceParentID = value; }
        }
        public int StatusHistoryStatusID
        {
            get { return _StatusHistoryStatusID; }
            set { _StatusHistoryStatusID = value; }
        }
        public int NodeLevel
        {
            get { return _NodeLevel; }
            set { _NodeLevel = value; }
        }
        public string MultiAttribStateClassDescr
        {
            get { return _MultiAttribStateClassDescr; }
            set { _MultiAttribStateClassDescr = value; }
        }
        public String MultiAttribStateClassName
        {
            get { return _MultiAttribStateClassName; }
            set { _MultiAttribStateClassName = value; }
        }
        public int StatusHistoryMultiAttribStateClassID
        {
            get { return _StatusHistoryMultiAttribStateClassID; }
            set { _StatusHistoryMultiAttribStateClassID = value; }
        }
        public DateTime? StatusHistoryFeedbackDate
        {
            get { return _StatusHistoryFeedbackDate; }
            set { _StatusHistoryFeedbackDate = value; }
        }

        public int StatusHistoryUserFeedbackID
        {
            get { return _StatusHistoryUserFeedbackID; }
            set { _StatusHistoryUserFeedbackID = value; }
        }
        public string StatusHistoryUserFeedbackName
        {
            get { return _StatusHistoryUserFeedbackName; }
            set { _StatusHistoryUserFeedbackName = value; }
        }
        public int StatusHistoryUserFeedbackRole
        {
            get { return _StatusHistoryUserFeedbackRole; }
            set { _StatusHistoryUserFeedbackRole = value; }
        }
        public DateTime? StatusHistoryUserFeedbackDate
        {
            get { return _StatusHistoryUserFeedbackDate; }
            set { _StatusHistoryUserFeedbackDate = value; }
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
