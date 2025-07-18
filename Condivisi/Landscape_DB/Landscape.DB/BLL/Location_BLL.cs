using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;
using Landscape.DB.DML.LocationFilter;

namespace Landscape.DB.BLL
{
    public class Location_BLL : BLLBase
    {
        private Location_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Location_BLL()
        {
            ItemDAL = new Location_DAL();
        }

        public List<Location> LocationGet(int UserID, int TenantID, int LocationID, int ParentLocationID, int SiteID, int PlanID, int PageNumber, int PageSize, String LocationName)
        {
            Location _Item = default(Location);
            List<Location> Lista = new List<Location>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.LocationGet(UserID, TenantID, LocationID, ParentLocationID, SiteID, PlanID, PageNumber, PageSize, LocationName);
                while (oReader.Read())
                {
                    _Item = new Location();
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

        public List<Location> LocationUserGet(int UserID)
        {
            Location _Item = default(Location);
            List<Location> Lista = new List<Location>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.LocationUserGet(UserID);
                while (oReader.Read())
                {
                    _Item = new Location();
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

        public List<LocationInfo> LocationInfoGet(int UserID, int TenantID, int LocationID, bool GetThumbs)
        {
            LocationInfo _Item = default(LocationInfo);
            List<LocationInfo> Lista = new List<LocationInfo>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.LocationInfoGet(UserID, TenantID, LocationID, GetThumbs);
                while (oReader.Read())
                {
                    _Item = new LocationInfo();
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

        public List<Location> LocationPlanThumbGet(int UserID, int LocationID, int ParentLocationID, int SiteID, int PlanID)
        {
            Location _Item = default(Location);
            List<Location> Lista = new List<Location>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.LocationPlanThumbGet(UserID, LocationID, ParentLocationID, SiteID, PlanID);
                while (oReader.Read())
                {
                    _Item = new Location();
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

        public List<Location> LocationPlanImageGet(int UserID, int LocationID, int SiteID, int PlanID)
        {
            Location _Item = default(Location);
            List<Location> Lista = new List<Location>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.LocationPlanImageGet(UserID, LocationID, SiteID, PlanID);
                while (oReader.Read())
                {
                    _Item = new Location();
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

        public List<LocationTenant> LocationTenantGet(int LocationID)
        {
            LocationTenant _Item = default(LocationTenant);
            List<LocationTenant> Lista = new List<LocationTenant>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.LocationTenantGet(LocationID);
                while (oReader.Read())
                {
                    _Item = new LocationTenant();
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

        public int LocationUpd(int UserID, Location Item)
        {
            return ItemDAL.LocationUpd(UserID, Item);
        }

        public List<LocationFilterResultDTO> LocationFilterGet(int userId, LocationFilter filter, out int totalPages, out int totalCount)
        {
            totalPages = 0;
            totalCount = 0;

            List<LocationFilterResultDTO> result = new List<LocationFilterResultDTO>();

            try
            {
                using (SqlDataReader reader = ItemDAL.LocationFilterGet(userId, filter))
                {
                    while (reader.Read())
                    {
                        LocationFilterResultDTO dto = new LocationFilterResultDTO
                        {
                            LocationID = Util.NullNumberToZero(reader["LocationID"]),
                            LocationName = Util.NullStringToEmpty(reader["LocationName"]),
                            LocationDescr = Util.NullStringToEmpty(reader["LocationDescr"]),
                            LocationSiteID = Util.NullNumberToZero(reader["LocationSiteID"]),

                            LocationPlanID = Util.NullNumberToZero(reader["LocationPlanID"]),
                            ParentLocationID = Util.NullNumberToZero(reader["ParentLocationID"]),

                            SiteID = Util.NullNumberToZero(reader["SiteID"]), 
                            SiteName = Util.NullStringToEmpty(reader["SiteName"]),
                            SiteDescr = Util.NullStringToEmpty(reader["SiteDescr"]),
                            SiteCityID = Util.NullNumberToZero(reader["SiteCityID"]), 
                            CityName = Util.NullStringToEmpty(reader["CityName"]),
                            EnelSaitID = Util.NullStringToEmpty(reader["EnelSaitID"]),
                            EnelSourceID = Util.NullStringToEmpty(reader["EnelSourceID"]),

                            ProvinceID = Util.NullNumberToZero(reader["ProvinceID"]), 
                            ProvinceName = Util.NullStringToEmpty(reader["ProvinceName"]),
                            RegionID = Util.NullNumberToZero(reader["RegionID"]),     
                            RegionName = Util.NullStringToEmpty(reader["RegionName"]),

                            TenantID = Util.NullNumberToZero(reader["TenantID"]),
                            TenantName = Util.NullStringToEmpty(reader["TenantName"]),

                            RowNum = Util.NullNumberToZero(reader["RowNum"])
                        };

                        if (totalCount == 0) 
                        {
                            totalCount = Util.NullNumberToZero(reader["_TotalCount"]);
                            totalPages = Util.NullNumberToZero(reader["_TotalPages"]);
                        }

                        result.Add(dto);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Errore nel BLL durante il recupero delle Location.", ex);
            }

            return result;
        }

        public int LocationDel(int UserID, int LocationID)
        {
            return ItemDAL.LocationDel(UserID, LocationID);
        }

        Location PopulateFromReader(SqlDataReader dr)
        {
            Location Item = new Location();
            Item.LocationID = Util.NullNumberToZero(dr["LocationID"]);
            Item.ParentLocationID = Util.NullNumberToZero(dr["ParentLocationID"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.LocationDescr = Util.NullStringToEmpty(dr["LocationDescr"]);
            Item.LocationSiteID = Util.NullNumberToZero(dr["LocationSiteID"]);
            Item.LocationPlanID = Util.NullNumberToZero(dr["LocationPlanID"]);
            Item.LocationLatitude = Util.NullDoubleToZero(dr["LocationLatitude"]);
            Item.LocationLongitude = Util.NullDoubleToZero(dr["LocationLongitude"]);
            Item.LocationViewID = Util.NullNumberToZero(dr["LocationViewID"]);

            if (Util.ColumnExists(dr, "PlanFileName"))
                Item.PlanFileName = Util.NullStringToEmpty(dr["PlanFileName"]);

            if (Util.ColumnExists(dr, "SiteName"))
                Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);

            if (Util.ColumnExists(dr, "TotalCount"))
                Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);

            if (Util.ColumnExists(dr, "TotalPages"))
                Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);

            if (Util.ColumnExists(dr,"PlanThumb"))
                Item.PlanThumb = !dr.IsDBNull(dr.GetOrdinal("PlanThumb")) ? dr.GetSqlBinary(dr.GetOrdinal("PlanThumb")).Value : null;

            if (Util.ColumnExists(dr, "PlanImage"))
                Item.PlanImage = !dr.IsDBNull(dr.GetOrdinal("PlanImage")) ? dr.GetSqlBinary(dr.GetOrdinal("PlanImage")).Value : null;

            if (Util.ColumnExists(dr, "AlarmCount"))
                Item.AlarmCount = Util.NullNumberToZero(dr["AlarmCount"]);

            if (Util.ColumnExists(dr, "SiteTenantID"))
                Item.SiteTenantID = Util.NullNumberToZero(dr["SiteTenantID"]);

            if (Util.ColumnExists(dr, "SiteTenantName"))
                Item.SiteTenantName = Util.NullStringToEmpty(dr["SiteTenantName"]);

            return Item;
        }

        LocationInfo PopulateInfoFromReader(SqlDataReader dr)
        {
            LocationInfo Item = new LocationInfo();
            Item.LocationID = Util.NullNumberToZero(dr["LocationID"]);
            Item.LocationSiteID = Util.NullNumberToZero(dr["LocationSiteID"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.LocationDescr = Util.NullStringToEmpty(dr["LocationDescr"]);
            Item.Areas = Util.NullNumberToZero(dr["Area"]);
            Item.Devices = Util.NullNumberToZero(dr["Device"]);
            Item.Sensors = Util.NullNumberToZero(dr["Sensor"]);
            Item.PMLs = Util.NullNumberToZero(dr["PML"]);
            Item.Alarms = Util.NullNumberToZero(dr["Alarm"]);
            Item.ParentLocationID = Util.NullNumberToZero(dr["ParentLocationID"]);
            Item.ParentLocationName = Util.NullStringToEmpty(dr["ParentLocationName"]);
            Item.HasChildren = Util.NullBooleanToFalse(dr["HasChildren"]);
            Item.MultiAttribStatePriorityID = Util.NullNumberToZero(dr["MultiAttribStatePriorityID"]);
            Item.StatePriorityColorBg = Util.NullStringToEmpty(dr["StatePriorityColorBg"]);

            if (Util.ColumnExists(dr, "PlanThumb"))
                Item.PlanThumb = !dr.IsDBNull(dr.GetOrdinal("PlanThumb")) ? dr.GetSqlBinary(dr.GetOrdinal("PlanThumb")).Value : null;

            return Item;
        }

        LocationTenant PopulateTenantsFromReader(SqlDataReader dr)
        {
            LocationTenant Item = new LocationTenant();
            Item.TenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.LocationID = Util.NullNumberToZero(dr["LocationID"]);
            Item.LocationTenantID = Util.NullNumberToZero(dr["LocationTenantID"]);
            return Item;
        }
    }
}
