using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DML.SiteFilter;

namespace Landscape.DB.DAL
{
    public class Site_DAL : DALBase
    {
        public Site_DAL()
        {
        }

        public SqlDataReader SiteGet(int UserID, int SiteID, String SiteName, string ProvinceName, string RegionName, string OrderBy, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "SiteGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@SiteName", SqlDbType.VarChar).Value = SiteName;
                oComm.Parameters.Add("@ProvinceName", SqlDbType.VarChar).Value = ProvinceName;
                oComm.Parameters.Add("@RegionName", SqlDbType.VarChar).Value = RegionName;
                oComm.Parameters.Add("@OrderBy", SqlDbType.VarChar).Value = OrderBy;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader SiteUserGet(int UserID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "SiteUserGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader SiteInfoGet(int UserID, int TenantID, int SiteID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "SiteInfoGet";
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader RegionGet()
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "RegionGet";
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int SiteUpd(int UserID, Site Item)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "SiteUpd";

            oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = Item.SiteID;
            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@SiteName", SqlDbType.VarChar).Value = Item.SiteName;
            oComm.Parameters.Add("@SiteDescr", SqlDbType.VarChar).Value = Item.SiteDescr;
            oComm.Parameters.Add("@SiteAddress", SqlDbType.VarChar).Value = Item.SiteAddress;
            oComm.Parameters.Add("@SiteLatitude", SqlDbType.Float).Value = Item.SiteLatitude;
            oComm.Parameters.Add("@SiteLongitude", SqlDbType.Float).Value = Item.SiteLongitude;

            oComm.Parameters.Add("@EnelSourceID", SqlDbType.VarChar).Value = Item.EnelSourceID;
            oComm.Parameters.Add("@EnelSaitID", SqlDbType.VarChar).Value = Item.EnelSaitID;

            if (Item.SiteImgIconID>0)
                oComm.Parameters.Add("@SiteImgIconID", SqlDbType.Int).Value = Item.SiteImgIconID;

            if (Item.SiteCityID > 0)
                oComm.Parameters.Add("@SiteCityID", SqlDbType.Int).Value = Item.SiteCityID;

            if (Item.SiteSubtypeID > 0)
                oComm.Parameters.Add("@SiteSubtypeID", SqlDbType.Int).Value = Item.SiteSubtypeID;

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

        public SqlDataReader SiteSubtypeGet()
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "SiteSubtypeGet";

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader SiteTypeGet()
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "SiteTypeGet";

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public int SitePositionUpd(Site Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "SitePositionUpd";

            oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = Item.SiteID;
            oComm.Parameters.Add("@SiteLatitude", SqlDbType.Float).Value = Item.SiteLatitude;
            oComm.Parameters.Add("@SiteLongitude", SqlDbType.Float).Value = Item.SiteLongitude;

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

        public SqlDataReader SiteTenantGet(int SiteID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "SiteTenantGet";
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int SiteDel(int UserID, int SiteID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "SiteDel";
            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;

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

        public SqlDataReader SiteFilterGet(int userId, SiteFilter filter)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "SiteFilterGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = filter.SiteID;
                oComm.Parameters.Add("@SiteName", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.SiteName) ? (object)filter.SiteName : DBNull.Value;
                //oComm.Parameters.Add("@SiteSubtypeID", SqlDbType.Int).Value = filter.SiteSubtypeID != null ? (object)filter.SiteSubtypeID : DBNull.Value;
                //oComm.Parameters.Add("@RegionID", SqlDbType.Int).Value = filter.RegionID != null ? (object)filter.RegionID : DBNull.Value;
                //oComm.Parameters.Add("@ProvinceID", SqlDbType.Int).Value = filter.ProvinceID != null ? (object)filter.ProvinceID : DBNull.Value;
                oComm.Parameters.Add("@CityID", SqlDbType.Int).Value = filter.CityID != null ? (object)filter.CityID : DBNull.Value;
                oComm.Parameters.Add("@EnelSaitID", SqlDbType.VarChar, 100).Value = !string.IsNullOrEmpty(filter.EnelSaitID) ? (object)filter.EnelSaitID : DBNull.Value;
                oComm.Parameters.Add("@EnelSourceID", SqlDbType.VarChar, 100).Value = !string.IsNullOrEmpty(filter.EnelSourceID) ? (object)filter.EnelSourceID : DBNull.Value;


                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = filter.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = filter.PageSize;

                oComm.Parameters.Add("@OrderByField", SqlDbType.VarChar, 50).Value = !string.IsNullOrEmpty(filter.OrderByField) ? (object)filter.OrderByField : "SiteName";
                oComm.Parameters.Add("@OrderByDir", SqlDbType.VarChar, 4).Value = !string.IsNullOrEmpty(filter.OrderByDir) ? (object)filter.OrderByDir.ToUpper() : "ASC";

                // TenantIDs
                DataTable tvpTenant = new DataTable();
                tvpTenant.Columns.Add("Value", typeof(int));
                if (filter.TenantIDs != null)
                {
                    foreach (int id in filter.TenantIDs)
                        tvpTenant.Rows.Add(id);
                }
                SqlParameter tvpTenantParam = oComm.Parameters.Add("@TenantIDs", SqlDbType.Structured);
                tvpTenantParam.TypeName = "dbo.Table_INT";
                tvpTenantParam.Value = tvpTenant;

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

                // SiteSubtypeIDs
                DataTable tvpSubtype = new DataTable();
                tvpSubtype.Columns.Add("Value", typeof(int));
                if (filter.SiteSubtypeIDs != null)
                {
                    foreach (int id in filter.SiteSubtypeIDs)
                        tvpSubtype.Rows.Add(id);
                }
                SqlParameter tvpSubtypeParam = oComm.Parameters.Add("@SiteSubtypeIDs", SqlDbType.Structured);
                tvpSubtypeParam.TypeName = "dbo.Table_INT";
                tvpSubtypeParam.Value = tvpSubtype;

                // SiteTypeIDs
                DataTable tvpType = new DataTable();
                tvpType.Columns.Add("Value", typeof(int));
                if (filter.SiteTypeIDs != null)
                {
                    foreach (int id in filter.SiteTypeIDs)
                        tvpType.Rows.Add(id);
                }
                SqlParameter tvpTypeParam = oComm.Parameters.Add("@SiteTypeIDs", SqlDbType.Structured);
                tvpTypeParam.TypeName = "dbo.Table_INT";
                tvpTypeParam.Value = tvpType;

                oReader = oComm.ExecuteReader();

                return oReader;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }

}
