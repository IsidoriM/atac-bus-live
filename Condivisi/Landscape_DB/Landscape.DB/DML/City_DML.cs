using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class City
    {
        #region attributes
        int     _CityID;
        String  _CityName;
        int     _CityProvinceID;
        Double  _CityLatitude;
        Double  _CityLongitude;
        int     _RegionID;
        String  _RegionName;
        int     _TenantID;
        String  _TenantName;
        String  _TenantCodTerr;

        #endregion

        #region properties
        public int CityID
        {
            get { return _CityID; }
            set { _CityID = value; }
        }
        public String CityName
        {
            get { return _CityName; }
            set { _CityName = value; }
        }
        public int CityProvinceID
        {
            get { return _CityProvinceID; }
            set { _CityProvinceID = value; }
        }
        public Double CityLatitude
        {
            get { return _CityLatitude; }
            set { _CityLatitude = value; }
        }
        public Double CityLongitude
        {
            get { return _CityLongitude; }
            set { _CityLongitude = value; }
        }
        public int RegionID
        {
            get { return _RegionID; }
            set { _RegionID = value; }
        }
        public String RegionName
        {
            get { return _RegionName; }
            set { _RegionName = value; }
        }
        public int TenantID
        {
            get { return _TenantID; }
            set { _TenantID = value; }
        }
        public String TenantName
        {
            get { return _TenantName; }
            set { _TenantName = value; }
        }
        public String TenantCodTerr
        {
            get { return _TenantCodTerr; }
            set { _TenantCodTerr = value; }
        }
        #endregion
    }
}
