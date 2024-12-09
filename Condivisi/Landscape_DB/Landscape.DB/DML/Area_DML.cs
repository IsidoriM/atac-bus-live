using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Area
    {
        #region attributes
        int     _AreaID;
        String  _AreaName;
        String  _AreaDescr;
        bool    _AreaIsPhysical;
        int     _AreaLocationID;
        int     _AreaSiteID;
        String  _AreaPolygon;
        int     _AreaIconID;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int AreaID
        {
            get { return _AreaID; }
            set { _AreaID = value; }
        }
        public String AreaName
        {
            get { return _AreaName; }
            set { _AreaName = value; }
        }
        public String AreaDescr
        {
            get { return _AreaDescr; }
            set { _AreaDescr = value; }
        }
        public bool AreaIsPhysical
        {
            get { return _AreaIsPhysical; }
            set { _AreaIsPhysical = value; }
        }
        public int AreaLocationID
        {
            get { return _AreaLocationID; }
            set { _AreaLocationID = value; }
        }
        public int AreaSiteID
        {
            get { return _AreaSiteID; }
            set { _AreaSiteID = value; }
        }
        public String AreaPolygon
        {
            get { return _AreaPolygon; }
            set { _AreaPolygon = value; }
        }
        public int AreaIconID
        {
            get { return _AreaIconID; }
            set { _AreaIconID = value; }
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
