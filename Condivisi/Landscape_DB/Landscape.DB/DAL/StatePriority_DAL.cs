using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class StatePriority_DAL : DALBase
    {
        public StatePriority_DAL()
        {
        }

        public SqlDataReader StatePriorityGet(int StatePriorityID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatePriorityGet";
                oComm.Parameters.Add("@StatePriorityID", SqlDbType.Int).Value = StatePriorityID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int StatePriorityUpd(StatePriority Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatePriorityUpd";

            oComm.Parameters.Add("@StatePriorityID", SqlDbType.Int).Value = Item.StatePriorityID;
            oComm.Parameters.Add("@StatePriorityName", SqlDbType.VarChar).Value = Item.StatePriorityName;
            oComm.Parameters.Add("@StatePriorityDescr", SqlDbType.VarChar).Value = Item.StatePriorityDescr;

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

        public int StatePriorityDel(int StatePriorityID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatePriorityDel";
            oComm.Parameters.Add("@StatePriorityID", SqlDbType.Int).Value = StatePriorityID;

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
