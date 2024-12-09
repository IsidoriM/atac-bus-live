using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class NotifyLevelSet_DAL : DALBase
    {
        public NotifyLevelSet_DAL()
        {
        }

        public SqlDataReader NotifyLevelSetGet(int TenantID, int NotifyLevelSetID, int DeviceID, int SiteID, int LocationID, int PageNumber, int PageSize, String DeviceName, String MultiAttribName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "NotifyLevelSetGet";
                oComm.Parameters.Add("@NotifyLevelSetID", SqlDbType.Int).Value = NotifyLevelSetID;
                if (DeviceID > 0)
                    oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;

                if (SiteID > 0)
                    oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;

                if (LocationID > 0)
                    oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = LocationID;

                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@DeviceName", SqlDbType.VarChar).Value = DeviceName;
                oComm.Parameters.Add("@MultiAttribName", SqlDbType.VarChar).Value = MultiAttribName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader NotifyEdgeDeviceGet()
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "NotifyEdgeDeviceGet";

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader NotifyEdgeUsersGet(int NotifyGroupID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "NotifyEdgeUsersGet";
                oComm.Parameters.Add("@NotifyGroupID", SqlDbType.Int).Value = NotifyGroupID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int NotifyLevelSetUpd(NotifyLevelSet Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "NotifyLevelSetUpd";

            if(Item.NotifyLevelSetID > 0)
                oComm.Parameters.Add("@NotifyLevelSetID", SqlDbType.Int).Value = Item.NotifyLevelSetID;

            if (Item.NotifyLevelSetDeviceID > 0)
                oComm.Parameters.Add("@NotifyLevelSetDeviceID", SqlDbType.Int).Value = Item.NotifyLevelSetDeviceID;

            oComm.Parameters.Add("@NotifyLevelSetMultiAttribID", SqlDbType.Int).Value = Item.NotifyLevelSetMultiAttribID;
            oComm.Parameters.Add("@NotifyLevelSetMultiAttribStateID", SqlDbType.Int).Value = Item.NotifyLevelSetMultiAttribStateID;
            oComm.Parameters.Add("@NotifyLevelSetLevelID", SqlDbType.Int).Value = Item.NotifyLevelSetLevelID;
            oComm.Parameters.Add("@NotifyLevelSetDelay", SqlDbType.Int).Value = Item.NotifyLevelSetDelay;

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

        public int NotifyLevelSetChk(NotifyLevelSet Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "NotifyLevelSetChk";

            if (Item.NotifyLevelSetID > 0)
                oComm.Parameters.Add("@NotifyLevelSetID", SqlDbType.Int).Value = Item.NotifyLevelSetID;

            oComm.Parameters.Add("@NotifyLevelSetDeviceID", SqlDbType.Int).Value = Item.NotifyLevelSetDeviceID;
            oComm.Parameters.Add("@NotifyLevelSetMultiAttribID", SqlDbType.Int).Value = Item.NotifyLevelSetMultiAttribID;
            oComm.Parameters.Add("@NotifyLevelSetMultiAttribStateID", SqlDbType.Int).Value = Item.NotifyLevelSetMultiAttribStateID;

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

        public int NotifyLevelSetDel(int NotifyLevelID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "NotifyLevelSetDel";
            oComm.Parameters.Add("@NotifyLevelSetID", SqlDbType.Int).Value = NotifyLevelID;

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

        public int NotifyLevelSetFill(int DefaultLevelID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "NotifyLevelSetFill";
            oComm.Parameters.Add("@DefaultLevelID", SqlDbType.Int).Value = DefaultLevelID;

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
