using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Site_BLL : BLLBase
    {
        private Site_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Site_BLL()
        {
            ItemDAL = new Site_DAL();
        }

        public List<Site> SiteGet(int UserID, int TenantID, int SiteID, String SiteName, string ProvinceName, string RegionName, string OrderBy, int PageNumber, int PageSize)
        {
            Site _Item = default(Site);
            List<Site> Lista = new List<Site>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SiteGet(UserID, TenantID, SiteID, SiteName, ProvinceName, RegionName, OrderBy, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new Site();
                    _Item = PopulateFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public List<Site> SiteUserGet(int UserID)
        {
            Site _Item = default(Site);
            List<Site> Lista = new List<Site>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SiteUserGet(UserID);
                while (oReader.Read())
                {
                    _Item = new Site();
                    _Item = PopulateFromReaderUser(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public List<SiteInfo> SiteInfoGet(int UserID, int TenantID, int SiteID)
        {
            SiteInfo _Item = default(SiteInfo);
            List<SiteInfo> Lista = new List<SiteInfo>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SiteInfoGet(UserID, TenantID, SiteID);
                while (oReader.Read())
                {
                    _Item = new SiteInfo();
                    _Item = PopulateInfoFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public List<SiteTenant> SiteTenantGet(int SiteID)
        {
            SiteTenant _Item = default(SiteTenant);
            List<SiteTenant> Lista = new List<SiteTenant>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SiteTenantGet(SiteID);
                while (oReader.Read())
                {
                    _Item = new SiteTenant();
                    _Item = PopulateTenantsFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public int SiteUpd(Site Item)
        {
            return ItemDAL.SiteUpd(Item);
        }

        public int SitePositionUpd(Site Item)
        {
            return ItemDAL.SitePositionUpd(Item);
        }

        public int SiteDel(int SiteID)
        {
            return ItemDAL.SiteDel(SiteID);
        }

        Site PopulateFromReader(SqlDataReader dr)
        {
            Site Item = new Site();
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.SiteDescr = Util.NullStringToEmpty(dr["SiteDescr"]);
            Item.SiteLongitude = Util.NullDoubleToZero(dr["SiteLongitude"]);
            Item.SiteLatitude = Util.NullDoubleToZero(dr["SiteLatitude"]);
            Item.SiteImgIconID = Util.NullNumberToZero(dr["SiteImgIconID"]);
            Item.SiteCityID = Util.NullNumberToZero(dr["SiteCityID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            if (Util.ColumnExists(dr, "TenantID")) Item.TenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.Tenants = Util.NullStringToEmpty(dr["Tenants"]);
            Item.SiteCityID = Util.NullNumberToZero(dr["SiteCityID"]);
            Item.CityName = Util.NullStringToEmpty(dr["CityName"]);
            Item.RegionID = Util.NullNumberToZero(dr["RegionID"]);
            Item.RegionName = Util.NullStringToEmpty(dr["RegionName"]);
            Item.CityProvinceID = Util.NullNumberToZero(dr["CityProvinceID"]);
            Item.ProvinceName = Util.NullStringToEmpty(dr["ProvinceName"]);
            return Item;
        }

        Site PopulateFromReaderUser(SqlDataReader dr)
        {
            Site Item = new Site();
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.SiteDescr = Util.NullStringToEmpty(dr["SiteDescr"]);
            Item.SiteLongitude = Util.NullDoubleToZero(dr["SiteLongitude"]);
            Item.SiteLatitude = Util.NullDoubleToZero(dr["SiteLatitude"]);
            Item.SiteImgIconID = Util.NullNumberToZero(dr["SiteImgIconID"]);
            Item.SiteCityID = Util.NullNumberToZero(dr["SiteCityID"]);
            return Item;
        }

        SiteInfo PopulateInfoFromReader(SqlDataReader dr)
        {
            SiteInfo Item = new SiteInfo();
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.SiteDescr = Util.NullStringToEmpty(dr["SiteDescr"]);
            Item.SiteLongitude = Util.NullDoubleToZero(dr["SiteLongitude"]);
            Item.SiteLatitude = Util.NullDoubleToZero(dr["SiteLatitude"]);
            Item.SiteImgIconID = Util.NullNumberToZero(dr["SiteImgIconID"]);
            Item.Areas = Util.NullNumberToZero(dr["Area"]);
            Item.Devices = Util.NullNumberToZero(dr["Device"]);
            Item.Sensors = Util.NullNumberToZero(dr["Sensor"]);
            Item.PMLs = Util.NullNumberToZero(dr["PML"]);
            Item.Alarms = Util.NullNumberToZero(dr["Alarm"]);
            Item.MultiAttribStatePriorityID = Util.NullNumberToZero(dr["MultiAttribStatePriorityID"]);
            Item.StatePriorityColorBg = Util.NullStringToEmpty(dr["StatePriorityColorBg"]);
            return Item;
        }

        SiteTenant PopulateTenantsFromReader(SqlDataReader dr)
        {
            SiteTenant Item = new SiteTenant();
            Item.TenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteTenantID = Util.NullNumberToZero(dr["SiteTenantID"]);
            return Item;
        }
    }
}
