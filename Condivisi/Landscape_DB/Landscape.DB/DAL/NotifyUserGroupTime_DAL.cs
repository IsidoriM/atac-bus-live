using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DAL
{
    internal class NotifyUserGroupTime_DAL : DALBase
    {
        public NotifyUserGroupTime_DAL()
        {
        }

        public SqlDataReader NotifyUserGroupTimeGet( int NotifyUserGroupID, int NotifyTimeID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "NotifyUserGroupTimeGet";
                oComm.Parameters.Add("@NotifyUserGroupID", SqlDbType.Int).Value = NotifyUserGroupID;
                oComm.Parameters.Add("@NotifyTimeID", SqlDbType.Int).Value = NotifyTimeID;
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

        public int NotifyUserGroupTimeUpd(int TenantID, NotifyUserGroupTime Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "NotifyUserGroupTimeUpd";

            //if (Item.NotifyUserGroupTimeID > 0)
            //    oComm.Parameters.Add("@NotifyUserGroupTimeID", SqlDbType.Int).Value = Item.NotifyUserGroupTimeID;

            //Comm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@NotifyUserGroupID", SqlDbType.Int).Value = Item.NotifyUserGroupID;
            oComm.Parameters.Add("@NotifyTimeID", SqlDbType.Int).Value = Item.NotifyTimeID;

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

        public int NotifyUserGroupTimeDel(int NotifyUserGroupTimeID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "NotifyUserGroupTimeDel";
            oComm.Parameters.Add("@NotifyUserGroupTimeID", SqlDbType.Int).Value = NotifyUserGroupTimeID;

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
