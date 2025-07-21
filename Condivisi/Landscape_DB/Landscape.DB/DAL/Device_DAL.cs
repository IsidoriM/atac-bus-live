using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DML.DeviceFilter;

namespace Landscape.DB.DAL
{
    public class Device_DAL : DALBase
    {
        public Device_DAL()
        {
        }

        public SqlDataReader DeviceGet(         int UserID,
                                                int DeviceID,
                                                int DeviceClassID,
                                                int SiteID,
                                                int LocationID,
                                                int DeviceBrandID,
                                                int DeviceTypeID,
                                                int DeviceModelID,
                                                int PageNumber,
                                                int PageSize,
                                                String DeviceName,
                                                String DeviceTypeName,
                                                String DeviceSerialNumb)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "DeviceGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;
                oComm.Parameters.Add("@DeviceClassID", SqlDbType.Int).Value = DeviceClassID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = LocationID;
                oComm.Parameters.Add("@DeviceBrandID", SqlDbType.Int).Value = DeviceBrandID;
                oComm.Parameters.Add("@DeviceTypeID", SqlDbType.Int).Value = DeviceTypeID;
                oComm.Parameters.Add("@DeviceModelID", SqlDbType.Int).Value = DeviceModelID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@DeviceName", SqlDbType.VarChar).Value = DeviceName;
                oComm.Parameters.Add("@DeviceTypeName", SqlDbType.VarChar).Value = DeviceTypeName;
                oComm.Parameters.Add("@DeviceSerialNumb", SqlDbType.VarChar).Value = DeviceSerialNumb;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int DeviceUpd(int UserID, Device Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DeviceUpd";

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Item.DeviceID;
            oComm.Parameters.Add("@DeviceName", SqlDbType.VarChar).Value = Item.DeviceName;
            oComm.Parameters.Add("@DeviceDescr", SqlDbType.VarChar).Value = Item.DeviceDescr;
            oComm.Parameters.Add("@DeviceSerialNumb", SqlDbType.VarChar).Value = Item.DeviceSerialNumb;

            if (Item.DeviceParentID>0)
                oComm.Parameters.Add("@DeviceParentID", SqlDbType.Int).Value = Item.DeviceParentID;

            if (Item.Device2ParentID > 0)
                oComm.Parameters.Add("@Device2ParentID", SqlDbType.Int).Value = Item.Device2ParentID;

            oComm.Parameters.Add("@DeviceDeviceModelID", SqlDbType.Int).Value = Item.DeviceDeviceModelID;
            oComm.Parameters.Add("@DeviceLocationID", SqlDbType.Int).Value = Item.DeviceLocationID;

            oComm.Parameters.Add("@DeviceSubLocationID", SqlDbType.Int).Value = Item.DeviceSubLocationID;

            if (Item.DevicePmlDeviceID > 0)
                oComm.Parameters.Add("@DevicePmlDeviceID", SqlDbType.Int).Value = Item.DevicePmlDeviceID;

            if (Item.DeviceTagID > 0)
                oComm.Parameters.Add("@DeviceTagID", SqlDbType.Int).Value = Item.DeviceTagID;

            oComm.Parameters.Add("@DeviceShowPlan", SqlDbType.Bit).Value = Item.DeviceShowPlan;
            oComm.Parameters.Add("@DeviceShowTree", SqlDbType.Bit).Value = Item.DeviceShowTree;
            oComm.Parameters.Add("@DeviceSkipParentAttribs", SqlDbType.Bit).Value = Item.DeviceSkipParentAttribs;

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


        public int DevicePosUpd(int DeviceID, int DevicePlanPosX, int DevicePlanPosY, bool IsSubPlan)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DevicePosUpd";

            oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;
            oComm.Parameters.Add("@DevicePlanPosX", SqlDbType.Int).Value = DevicePlanPosX;
            oComm.Parameters.Add("@DevicePlanPosY", SqlDbType.Int).Value = DevicePlanPosY;
            oComm.Parameters.Add("@IsSubPlan", SqlDbType.Int).Value = IsSubPlan;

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

        public int DeviceModelSet(int DeviceID, int DeviceModelID)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DeviceModelSet";

            oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;
            oComm.Parameters.Add("@DeviceModelID", SqlDbType.Int).Value = DeviceModelID;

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


        public int DeviceLinkUpd(int DeviceID, int DeviceLinkID)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DeviceLinkUpd";

            oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;

            if (DeviceLinkID>0)
                oComm.Parameters.Add("@DeviceLinkID", SqlDbType.Int).Value = DeviceLinkID;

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

        public int DeviceDel(int UserID, int DeviceID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DeviceDel";

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;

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

        public SqlDataReader DeviceFilterGet(int userId, DeviceFilter filter)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "DeviceFilterGet"; 

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                oComm.Parameters.Add("@DeviceName", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.DeviceName) ? (object)filter.DeviceName : DBNull.Value;
                oComm.Parameters.Add("@DeviceDescr", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.DeviceDescr) ? (object)filter.DeviceDescr : DBNull.Value;
                oComm.Parameters.Add("@DeviceSerialNumb", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.DeviceSerialNumb) ? (object)filter.DeviceSerialNumb : DBNull.Value;
                oComm.Parameters.Add("@DeviceDeviceModelID", SqlDbType.Int).Value = filter.DeviceDeviceModelID != null ? (object)filter.DeviceDeviceModelID : DBNull.Value;
                oComm.Parameters.Add("@DeviceLocationID", SqlDbType.Int).Value = filter.DeviceLocationID != null ? (object)filter.DeviceLocationID : DBNull.Value;
                oComm.Parameters.Add("@DeviceLocationName", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.DeviceLocationName) ? (object)filter.DeviceLocationName : DBNull.Value;
                oComm.Parameters.Add("@DeviceModelName", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.DeviceModelName) ? (object)filter.DeviceModelName : DBNull.Value;
                oComm.Parameters.Add("@DeviceOnMaintenance", SqlDbType.Bit).Value = filter.DeviceOnMaintenance != null ? (object)filter.DeviceOnMaintenance : DBNull.Value;

                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = filter.DeviceID.HasValue ? (object)filter.DeviceID.Value : DBNull.Value;
                oComm.Parameters.Add("@SiteName", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.SiteName) ? (object)filter.SiteName : DBNull.Value;
                //oComm.Parameters.Add("@RegionID", SqlDbType.Int).Value = filter.RegionID.HasValue ? (object)filter.RegionID.Value : DBNull.Value;
                //oComm.Parameters.Add("@ProvinceID", SqlDbType.Int).Value = filter.ProvinceID.HasValue ? (object)filter.ProvinceID.Value : DBNull.Value;

                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = filter.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = filter.PageSize;

                oComm.Parameters.Add("@OrderByField", SqlDbType.VarChar, 50).Value = !string.IsNullOrEmpty(filter.OrderByField) ? (object)filter.OrderByField : "DeviceName";
                oComm.Parameters.Add("@OrderByDir", SqlDbType.VarChar, 4).Value = !string.IsNullOrEmpty(filter.OrderByDir) ? (object)filter.OrderByDir.ToUpper() : "ASC";

                // DeviceTenantIDs
                DataTable tvpTenant = new DataTable();
                tvpTenant.Columns.Add("Value", typeof(int));
                if (filter.DeviceTenantIDs != null)
                {
                    foreach (int id in filter.DeviceTenantIDs)
                        tvpTenant.Rows.Add(id);
                }
                SqlParameter tvpTenantParam = oComm.Parameters.Add("@DeviceTenantIDs", SqlDbType.Structured);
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

                // DeviceModelDeviceTypeIDs
                DataTable tvpDevType = new DataTable();
                tvpDevType.Columns.Add("Value", typeof(int));
                if (filter.DeviceModelDeviceTypeIDs != null)
                {
                    foreach (int id in filter.DeviceModelDeviceTypeIDs)
                        tvpDevType.Rows.Add(id);
                }
                SqlParameter tvpDevTypeParam = oComm.Parameters.Add("@DeviceModelDeviceTypeIDs", SqlDbType.Structured);
                tvpDevTypeParam.TypeName = "dbo.Table_INT";
                tvpDevTypeParam.Value = tvpDevType;

                oReader = oComm.ExecuteReader();

                return oReader;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public int PmlParent(int DeviceID)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.Text;
            oComm.CommandText = "SELECT dbo.PmlParent(@DeviceID)";
            oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;
            oComm.Transaction = DAL_Tran;

            try
            {
                return int.Parse(oComm.ExecuteScalar().ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}
