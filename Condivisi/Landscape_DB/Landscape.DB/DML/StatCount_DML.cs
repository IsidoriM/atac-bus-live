using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatCount
    {
        #region attributes
        int _StatCountID;
        String _StatCountTime;
        String _StatCountEvent;
        int _StatCountDeviceID;
        int _StatCountAttributeID;
        decimal _StatCountAttributeValue;
        decimal? _StatCountExtraValue;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties

        public int StatCountID
        {
            get { return _StatCountID; }
            set { _StatCountID = value; }
        }
        public String StatCountTime
        {
            get { return _StatCountTime; }
            set { _StatCountTime = value; }
        }
        public String StatCountEvent
        {
            get { return _StatCountEvent; }
            set { _StatCountEvent = value; }
        }
        public int StatCountDeviceID
        {
            get { return _StatCountDeviceID; }
            set { _StatCountDeviceID = value; }
        }
        public int StatCountAttributeID
        {
            get { return _StatCountAttributeID; }
            set { _StatCountAttributeID = value; }
        }
        public decimal StatCountAttributeValue
        {
            get { return _StatCountAttributeValue; }
            set { _StatCountAttributeValue = value; }
        }
        public decimal? StatCountExtraValue
        {
            get { return _StatCountExtraValue; }
            set { _StatCountExtraValue = value; }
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
