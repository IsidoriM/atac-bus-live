using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Device_DAL : DALBase
    {
        public Device_DAL()
        {
        }

        public SqlDataReader DeviceGet(         int UserID,
                                                int TenantID,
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
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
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

        public int DeviceUpd(int TenantID, Device Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DeviceUpd";

            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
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

        public int DeviceDel(int DeviceID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "DeviceDel";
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
