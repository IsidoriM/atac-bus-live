using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class SiteInfo
    {
        #region attributes
        int?    _SiteID;
        String  _SiteName;
        String  _SiteDescr;
        Double  _SiteLatitude;
        Double  _SiteLongitude;
        int     _SiteImgIconID;
        int     _Areas;
        int     _Devices;
        int     _Sensors;
        int     _PMLs;
        int     _Alarms;
        int     _MultiAttribStatePriorityID;
        String  _StatePriorityColorBg;
        #endregion

        #region properties
        public int? SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }
        public String SiteName
        {
            get { return _SiteName; }
            set { _SiteName = value; }
        }
        public String SiteDescr
        {
            get { return _SiteDescr; }
            set { _SiteDescr = value; }
        }
        public Double SiteLatitude
        {
            get { return _SiteLatitude; }
            set { _SiteLatitude = value; }
        }
        public Double SiteLongitude
        {
            get { return _SiteLongitude; }
            set { _SiteLongitude = value; }
        }
        public int SiteImgIconID
        {
            get { return _SiteImgIconID; }
            set { _SiteImgIconID = value; }
        }
        public int Areas
        {
            get { return _Areas; }
            set { _Areas = value; }
        }
        public int Devices
        {
            get { return _Devices; }
            set { _Devices = value; }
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
