using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class TreeNode_DAL : DALBase
    {
        public TreeNode_DAL()
        {
        }

        public SqlDataReader TreeNodeGetParent(int ChildrenDeviceModelID, int SiteID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "TreeNodeGetParent";
                oComm.Parameters.Add("@ChildrenDeviceModelID", SqlDbType.Int).Value = ChildrenDeviceModelID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader TreeNodeGet(int TreeNodeID, int PageNumber, int PageSize, String DeviceTypeName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "TreeNodeGet";
                oComm.Parameters.Add("@TreeNodeID", SqlDbType.Int).Value = TreeNodeID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@DeviceTypeName", SqlDbType.VarChar).Value = DeviceTypeName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int TreeNodeUpd(TreeNode Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "TreeNodeUpd";

            oComm.Parameters.Add("@TreeNodeID", SqlDbType.Int).Value = Item.TreeNodeID;
            oComm.Parameters.Add("@DeviceTypeID", SqlDbType.Int).Value = Item.TreeNodeDeviceTypeID;
            oComm.Parameters.Add("@ParentDeviceTypeID", SqlDbType.Int).Value = Item.TreeNodeParentDeviceTypeID;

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

        public int TreeNodeDel(int TreeNodeID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "TreeNodeDel";
            oComm.Parameters.Add("@TreeNodeID", SqlDbType.Int).Value = TreeNodeID;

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


        public int TreeNodeChkAdd(int TreeNodeDeviceTypeID, int TreeNodeParentDeviceTypeID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "TreeNodeChkAdd";
            oComm.Parameters.Add("@TreeNodeDeviceTypeID", SqlDbType.Int).Value = TreeNodeDeviceTypeID;
            oComm.Parameters.Add("@TreeNodeParentDeviceTypeID", SqlDbType.Int).Value = TreeNodeParentDeviceTypeID;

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
