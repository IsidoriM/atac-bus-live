using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Location_DAL : DALBase
    {
        public Location_DAL()
        {
        }

        public SqlDataReader LocationGet(int UserID, int TenantID, int LocationID, int ParentLocationID, int SiteID, int PlanID, int PageNumber, int PageSize, String LocationName, String SiteName)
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
                oComm.Parameters.Add("@SiteName", SqlDbType.VarChar).Value = LocationName;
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

        public SqlDataReader LocationInfoGet(int TenantID, int LocationID, bool GetThumbs)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "LocationInfoGet";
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

        public SqlDataReader LocationPlanThumbGet(int UserID, int TenantID, int LocationID, int ParentLocationID, int SiteID, int PlanID)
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
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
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

        public SqlDataReader LocationPlanImageGet(int UserID, int TenantID, int LocationID, int SiteID, int PlanID)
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
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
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

        public int LocationUpd(Location Item)
        {
            DataRow row;
            SqlCommand oComm = null;

            var table = new DataTable();
            table.Columns.Add("Value", typeof(int));

            foreach (int t in Item.LocationTenants)
            {
                row = table.NewRow();
                row["Value"] = t;
                table.Rows.Add(row);
            }

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "LocationUpd";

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

            var parameter = oComm.CreateParameter();
            parameter.TypeName = "Table_INT";
            parameter.Value = table;
            parameter.ParameterName = "@Tenants";
            oComm.Parameters.Add(parameter);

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

        public int LocationDel(int LocationID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "LocationDel";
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
