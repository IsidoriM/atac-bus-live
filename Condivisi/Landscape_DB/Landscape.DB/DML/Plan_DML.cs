using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Plan
    {
        #region attributes
        int?        _PlanID;
        String      _PlanName;
        String      _PlanDescr;
        String      _PlanFileName;
        int         _PlanSiteID;
        byte[]      _PlanImage;
        byte[]      _PlanThumb;
        DateTime    _PlanDeleteDate;
        String      _SiteName;
        int         _TotalPages;
        int         _TotalCount;
        #endregion

        #region properties
        public int? PlanID
        {
            get { return _PlanID; }
            set { _PlanID = value; }
        }
        public String PlanName
        {
            get { return _PlanName; }
            set { _PlanName = value; }
        }
        public String PlanFileName
        {
            get { return _PlanFileName; }
            set { _PlanFileName = value; }
        }
        public String PlanDescr
        {
            get { return _PlanDescr; }
            set { _PlanDescr = value; }
        }
        public int PlanSiteID
        {
            get { return _PlanSiteID; }
            set { _PlanSiteID = value; }
        }
        public byte[] PlanImage
        {
            get { return _PlanImage; }
            set { _PlanImage = value; }
        }
        public byte[] PlanThumb
        {
            get { return _PlanThumb; }
            set { _PlanThumb = value; }
        }
        public DateTime PlanDeleteDate
        {
            get { return _PlanDeleteDate; }
            set { _PlanDeleteDate = value; }
        }
        public String SiteName
        {
            get { return _SiteName; }
            set { _SiteName = value; }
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
