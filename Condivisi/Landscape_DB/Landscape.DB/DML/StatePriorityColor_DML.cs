using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatePriorityColor
    {
        #region attributes
        int?    _StatePriorityColorID;
        bool    _StatePriorityColorIsArea;
        bool    _StatePriorityColorAreaAlarm;
        int?    _StatePriorityColorStatePriorityID;
        int?    _StatePriorityColorAlarmStateID;
        String  _StatePriorityColorText;
        String  _StatePriorityColorBg;
        String  _StatePriorityColorMarker;
        String  _StatePriorityName;
        String  _AlarmStateName;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int? StatePriorityColorID
        {
            get { return _StatePriorityColorID; }
            set { _StatePriorityColorID = value; }
        }
        public bool StatePriorityColorIsArea
        {
            get { return _StatePriorityColorIsArea; }
            set { _StatePriorityColorIsArea = value; }
        }
        public bool StatePriorityColorAreaAlarm
        {
            get { return _StatePriorityColorAreaAlarm; }
            set { _StatePriorityColorAreaAlarm = value; }
        }
        public int? StatePriorityColorStatePriorityID
        {
            get { return _StatePriorityColorStatePriorityID; }
            set { _StatePriorityColorStatePriorityID = value; }
        }
        public int? StatePriorityColorAlarmStateID
        {
            get { return _StatePriorityColorAlarmStateID; }
            set { _StatePriorityColorAlarmStateID = value; }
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
        public String StatePriorityName
        {
            get { return _StatePriorityName; }
            set { _StatePriorityName = value; }
        }
        public String AlarmStateName
        {
            get { return _AlarmStateName; }
            set { _AlarmStateName = value; }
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
