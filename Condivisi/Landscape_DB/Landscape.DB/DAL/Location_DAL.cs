using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DML.LocationFilter;

namespace Landscape.DB.DAL
{
    public class Location_DAL : DALBase
    {
        public Location_DAL()
        {
        }

        public SqlDataReader LocationGet(int UserID, int TenantID, int LocationID, int ParentLocationID, int SiteID, int PlanID, int PageNumber, int PageSize, String LocationName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "LocationGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = LocationID;
                oComm.Parameters.Add("@ParentLocationID", SqlDbType.Int).Value = ParentLocationID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;
                oComm.Parameters.Add("@PlanID", SqlDbType.Int).Value = PlanID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@LocationName", SqlDbType.VarChar).Value = LocationName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader LocationUserGet(int UserID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "LocationUserGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public SqlDataReader LocationTenantGet(int LocationID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "LocationTenantGet";
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = LocationID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader LocationInfoGet(int UserID, int TenantID, int LocationID, bool GetThumbs)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "LocationInfoGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = LocationID;
                oComm.Parameters.Add("@GetThumbs", SqlDbType.Bit).Value = GetThumbs;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader LocationPlanThumbGet(int UserID, int LocationID, int ParentLocationID, int SiteID, int PlanID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "LocationPlanThumbGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = LocationID;
                oComm.Parameters.Add("@ParentLocationID", SqlDbType.Int).Value = ParentLocationID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;
                oComm.Parameters.Add("@PlanID", SqlDbType.Int).Value = PlanID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader LocationPlanImageGet(int UserID, int LocationID, int SiteID, int PlanID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "LocationPlanImageGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = LocationID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;
                oComm.Parameters.Add("@PlanID", SqlDbType.Int).Value = PlanID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int LocationUpd(int UserID, Location Item)
        {
            DataRow row;
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "LocationUpd";

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = Item.LocationID;

            if (Item.ParentLocationID>0)
                oComm.Parameters.Add("@ParentLocationID", SqlDbType.Int).Value = Item.ParentLocationID;

            oComm.Parameters.Add("@LocationName", SqlDbType.VarChar).Value = Item.LocationName;
            oComm.Parameters.Add("@LocationDescr", SqlDbType.VarChar).Value = Item.LocationDescr;
            oComm.Parameters.Add("@LocationSiteID", SqlDbType.Int).Value = Item.LocationSiteID;

            if(Item.LocationPlanID>0)
                oComm.Parameters.Add("@LocationPlanID", SqlDbType.Int).Value = Item.LocationPlanID;

            if(Item.LocationLatitude != 0)
                oComm.Parameters.Add("@LocationLatitude", SqlDbType.Float).Value = Item.LocationLatitude;

            if (Item.LocationLongitude != 0)
                oComm.Parameters.Add("@LocationLongitude", SqlDbType.Float).Value = Item.LocationLongitude;

            if (Item.LocationViewID != 0)
                oComm.Parameters.Add("@LocationViewID", SqlDbType.Int).Value = Item.LocationViewID;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader LocationFilterGet(int userId, LocationFilter filter)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn; 
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "LocationFilterGet"; 

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = filter.LocationID != null ? (object)filter.LocationID : DBNull.Value;
                oComm.Parameters.Add("@LocationName", SqlDbType.VarChar, 64).Value = !string.IsNullOrEmpty(filter.LocationName) ? (object)filter.LocationName : DBNull.Value;
                oComm.Parameters.Add("@LocationSiteID", SqlDbType.Int).Value = filter.LocationSiteID != null ? (object)filter.LocationSiteID : DBNull.Value;
                oComm.Parameters.Add("@SiteName", SqlDbType.VarChar, 64).Value = !string.IsNullOrEmpty(filter.SiteName) ? (object)filter.SiteName : DBNull.Value;
                oComm.Parameters.Add("@SiteCityID", SqlDbType.Int).Value = filter.SiteCityID != null ? (object)filter.SiteCityID : DBNull.Value;
                //oComm.Parameters.Add("@ProvinceID", SqlDbType.Int).Value = filter.ProvinceID != null ? (object)filter.ProvinceID : DBNull.Value;
                //oComm.Parameters.Add("@RegionID", SqlDbType.Int).Value = filter.RegionID != null ? (object)filter.RegionID : DBNull.Value;
                oComm.Parameters.Add("@EnelSaitID", SqlDbType.VarChar, 64).Value = !string.IsNullOrEmpty(filter.EnelSaitID) ? (object)filter.EnelSaitID : DBNull.Value;
                oComm.Parameters.Add("@EnelSourceID", SqlDbType.VarChar, 64).Value = !string.IsNullOrEmpty(filter.EnelSourceID) ? (object)filter.EnelSourceID : DBNull.Value;

                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = filter.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = filter.PageSize;

                oComm.Parameters.Add("@OrderByField", SqlDbType.VarChar, 50).Value = !string.IsNullOrEmpty(filter.OrderByField) ? (object)filter.OrderByField : "LocationName";
                oComm.Parameters.Add("@OrderByDir", SqlDbType.VarChar, 4).Value = !string.IsNullOrEmpty(filter.OrderByDir) ? (object)filter.OrderByDir.ToUpper() : "ASC";

                //TenantIDs
                DataTable tvp = new DataTable();
                tvp.Columns.Add("Value", typeof(int)); 
                if (filter.TenantIDs != null)
                {
                    foreach (int id in filter.TenantIDs)
                    {
                        tvp.Rows.Add(id);
                    }
                }
                SqlParameter tvpParam = oComm.Parameters.Add("@TenantIDs", SqlDbType.Structured);
                tvpParam.TypeName = "dbo.Table_INT"; 
                tvpParam.Value = tvp;

                // ProvinceIDs
                DataTable tvpProvince = new DataTable();
                tvpProvince.Columns.Add("Value", typeof(int));
                if (filter.ProvinceIDs != null)
                {
                    foreach (int id in filter.ProvinceIDs)
                        tvpProvince.Rows.Add(id);
                }
                SqlParameter tvpProvinceParam = oComm.Parameters.Add("@ProvinceIDs", SqlDbType.Structured);
                tvpProvinceParam.TypeName = "dbo.Table_INT";
                tvpProvinceParam.Value = tvpProvince;

                // RegionIDs
                DataTable tvpRegion = new DataTable();
                tvpRegion.Columns.Add("Value", typeof(int));
                if (filter.RegionIDs != null)
                {
                    foreach (int id in filter.RegionIDs)
                        tvpRegion.Rows.Add(id);
                }
                SqlParameter tvpRegionParam = oComm.Parameters.Add("@RegionIDs", SqlDbType.Structured);
                tvpRegionParam.TypeName = "dbo.Table_INT";
                tvpRegionParam.Value = tvpRegion;


                oReader = oComm.ExecuteReader();

                return oReader;
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante il recupero dei dati delle Location.", ex);
            }
        }


        public int LocationDel(int UserID, int LocationID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "LocationDel";
            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = LocationID;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}
