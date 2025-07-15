using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Landscape.DB.DML
{
    public class Site
    {
        #region attributes
        int?    _SiteID;
        String  _SiteName;
        string _SiteAddress;
        String  _SiteDescr;
        Double  _SiteLatitude;
        Double  _SiteLongitude;
        int     _SiteImgIconID;
        int     _SiteCityID;
        int     _SiteTenantID;
        string  _SiteTenantName;

        string  _CityName;
        int     _RegionID;
        string  _RegionName;

        int     _CityProvinceID;
        string  _ProvinceName;

        int     _SiteSubtypeID;
        string _SiteSubtypeName;

        string _EnelSaitID;
        string _EnelSourceID;

        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        [Key]
        [JsonAlias("Sito ID")]
        public int? SiteID
        {
            get { return _SiteID; }
            set { _SiteID = value; }
        }

        [JsonAlias("Sito Indirizzo")]
        public string SiteAddress
        {
            get { return _SiteAddress; }
            set { _SiteAddress = value; }
        }

        [JsonAlias("Nome Sito")]
        public String SiteName
        {
            get { return _SiteName; }
            set { _SiteName = value; }
        }

        [JsonAlias("Descrizione Sito")]
        public String SiteDescr
        {
            get { return _SiteDescr; }
            set { _SiteDescr = value; }
        }

        [JsonAlias("Latitudine")]
        public Double SiteLatitude
        {
            get { return _SiteLatitude; }
            set { _SiteLatitude = value; }
        }

        [JsonAlias("Longitudine")]
        public Double SiteLongitude
        {
            get { return _SiteLongitude; }
            set { _SiteLongitude = value; }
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

        [JsonAlias("Sito Tipo")]
        public string SiteSubtypeName
        {
            get { return _SiteSubtypeName; }
            set { _SiteSubtypeName = value; }
        }
        public int SiteImgIconID
        {
            get { return _SiteImgIconID; }
            set { _SiteImgIconID = value; }
        }
        public int SiteCityID
        {
            get { return _SiteCityID; }
            set { _SiteCityID = value; }
        }

        [JsonAlias("Nome Citta")]
        public string CityName
        {
            get { return _CityName; }
            set { _CityName = value; }
        }

        public int RegionID
        {
            get { return _RegionID; }
            set { _RegionID = value; }
        }

        [JsonAlias("Regione")]
        public string RegionName
        {
            get { return _RegionName; }
            set { _RegionName = value; }
        }
        public int CityProvinceID
        {
            get { return _CityProvinceID; }
            set { _CityProvinceID = value; }
        }

        [JsonAlias("Provincia")]
        public string ProvinceName
        {
            get { return _ProvinceName; }
            set { _ProvinceName = value; }
        }
        public int SiteSubtypeID
        {
            get { return _SiteSubtypeID; }
            set { _SiteSubtypeID = value; }
        }

        [JsonAlias("Enel Sait ID")]
        public string EnelSaitID
        {
            get { return _EnelSaitID; }
            set { _EnelSaitID = value; }
        }

        [JsonAlias("Enel Source ID")]
        public string EnelSourceID
        {
            get { return _EnelSourceID; }
            set { _EnelSourceID = value; }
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
