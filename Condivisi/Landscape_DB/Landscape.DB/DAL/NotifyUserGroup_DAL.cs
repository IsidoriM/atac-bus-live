using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DAL
{
    internal class NotifyUserGroup_DAL : DALBase
    {
        public NotifyUserGroup_DAL()
        {
        }

        public SqlDataReader NotifyUserGroupGet(int NotifyUserGroupID, int NotifyUserID, int NotifyGroupID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "NotifyUserGroupGet";
                oComm.Parameters.Add("@NotifyUserGroupID", SqlDbType.Int).Value = NotifyUserGroupID;
                oComm.Parameters.Add("@NotifyUserID", SqlDbType.Int).Value = NotifyUserID;
                oComm.Parameters.Add("@NotifyGroupID", SqlDbType.Int).Value = NotifyGroupID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;

                oComm.Transaction = DAL_Tran;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int NotifyUserGroupUpd(int TenantID, NotifyUserGroup Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "NotifyUserGroupUpd";

            if (Item.NotifyUserGroupID > 0)
                oComm.Parameters.Add("@NotifyUserGroupID", SqlDbType.Int).Value = Item.NotifyUserGroupID;
            oComm.Parameters.Add("@NotifyUserID", SqlDbType.Int).Value = Item.NotifyUserID;
            oComm.Parameters.Add("@NotifyGroupID", SqlDbType.Int).Value = Item.NotifyGroupID;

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

        public int NotifyUserGroupDel(int NotifyUserGroupID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "NotifyUserGroupDel";
            oComm.Parameters.Add("@NotifyUserGroupID", SqlDbType.Int).Value = NotifyUserGroupID;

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
