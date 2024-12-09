using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class LocationInfo
    {
        #region attributes
        int?    _LocationID;
        String  _LocationName;
        String  _LocationDescr;
        byte[]  _PlanThumb;
        int     _Areas;
        int     _Devices;
        int     _Sensors;
        int     _PMLs;
        int     _Alarms;
        int     _ParentLocationID;
        int     _LocationSiteID;
        String  _ParentLocationName;
        bool    _HasChildren;
        int     _MultiAttribStatePriorityID;
        String  _StatePriorityColorBg;
        #endregion

        #region properties
        public int? LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
        }
        public String LocationDescr
        {
            get { return _LocationDescr; }
            set { _LocationDescr = value; }
        }
        public int Devices
        {
            get { return _Devices; }
            set { _Devices = value; }
        }
        public byte[] PlanThumb
        {
            get { return _PlanThumb; }
            set { _PlanThumb = value; }
        }
        public int Areas
        {
            get { return _Areas; }
            set { _Areas = value; }
        }
        public int LocationSiteID
        {
            get { return _LocationSiteID; }
            set { _LocationSiteID = value; }
        }
        public int Sensors
        {
            get { return _Sensors; }
            set { _Sensors = value; }
        }
        public int PMLs
        {
            get { return _PMLs; }
            set { _PMLs = value; }
        }
        public int Alarms
        {
            get { return _Alarms; }
            set { _Alarms = value; }
        }
        public int ParentLocationID
        {
            get { return _ParentLocationID; }
            set { _ParentLocationID = value; }
        }
        public String ParentLocationName
        {
            get { return _ParentLocationName; }
            set { _ParentLocationName = value; }
        }
        public bool HasChildren
        {
            get { return _HasChildren; }
            set { _HasChildren = value; }
        }
        public int MultiAttribStatePriorityID
        {
            get { return _MultiAttribStatePriorityID; }
            set { _MultiAttribStatePriorityID = value; }
        }
        public String StatePriorityColorBg
        {
            get { return _StatePriorityColorBg; }
            set { _StatePriorityColorBg = value; }
        }
        #endregion
    }
}
