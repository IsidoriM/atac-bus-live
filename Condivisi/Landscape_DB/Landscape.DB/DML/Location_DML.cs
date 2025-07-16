using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Landscape.DB.DML
{
    public class Location
    {
        #region attributes
        int?    _LocationID;
        int     _ParentLocationID;
        String  _LocationName;
        String  _PlanFileName;
        String  _LocationDescr;
        int     _LocationSiteID;
        int     _LocationPlanID;
        byte[]  _PlanThumb;
        byte[]  _PlanImage;
        String  _SiteName;
        Double  _LocationLatitude;
        Double  _LocationLongitude;
        int     _SiteTenantID;
        string  _SiteTenantName;
        int     _LocationViewID;
        int     _TotalPages;
        int     _TotalCount;
        int     _AlarmCount;
        String  _Tenants;
        #endregion

        #region properties
        [Key]
        [JsonAlias("Ubicazione ID")]
        public int? LocationID
        {
            get { return _LocationID; }
            set { _LocationID = value; }
        }
        public int ParentLocationID
        {
            get { return _ParentLocationID; }
            set { _ParentLocationID = value; }
        }

        [JsonAlias("Nome Ubicazione")]
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
        }
        public String PlanFileName
        {
            get { return _PlanFileName; }
            set { _PlanFileName = value; }
        }

        [JsonAlias("Descrizione Ubicazione")]
        public String LocationDescr
        {
            get { return _LocationDescr; }
            set { _LocationDescr = value; }
        }
        public int LocationSiteID
        {
            get { return _LocationSiteID; }
            set { _LocationSiteID = value; }
        }
        public int LocationPlanID
        {
            get { return _LocationPlanID; }
            set { _LocationPlanID = value; }
        }
        public byte[] PlanThumb
        {
            get { return _PlanThumb; }
            set { _PlanThumb = value; }
        }
        public byte[] PlanImage
        {
            get { return _PlanImage; }
            set { _PlanImage = value; }
        }

        [JsonAlias("Nome Sito")]
        public String SiteName
        {
            get { return _SiteName; }
            set { _SiteName = value; }
        }
        public int AlarmCount
        {
            get { return _AlarmCount; }
            set { _AlarmCount = value; }
        }

        [JsonAlias("Latitudine")]
        public double LocationLatitude
        {
            get { return _LocationLatitude; }
            set { _LocationLatitude = value; }
        }

        [JsonAlias("Longitudine")]
        public double LocationLongitude
        {
            get { return _LocationLongitude; }
            set { _LocationLongitude = value; }
        }
        public int LocationViewID
        {
            get { return _LocationViewID; }
            set { _LocationViewID = value; }
        }
        public int SiteTenantID
        {
            get { return _SiteTenantID; }
            set { _SiteTenantID = value; }
        }
        public string SiteTenantName
        {
            get { return _SiteTenantName; }
            set { _SiteTenantName = value; }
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
