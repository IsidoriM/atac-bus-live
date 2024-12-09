using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class NotifyLevelGroup_DAL : DALBase
    {
        public NotifyLevelGroup_DAL()
        {
        }

        public SqlDataReader NotifyLevelGroupGet(int TenantID, int NotifyLevelID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "NotifyLevelGroupGet";
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@NotifyLevelID", SqlDbType.Int).Value = NotifyLevelID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int NotifyLevelGroupAdd(int TenantID, int LevelID, NotifyLevelGroupAddParam param)
        {
            DataRow row;
            SqlCommand oComm = null;
            var table = new DataTable();
            table.Columns.Add("Value", typeof(int));

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "NotifyLevelGroupAdd";
            oComm.Parameters.Add("@NotifyLevelID", SqlDbType.Int).Value = LevelID;
            oComm.Parameters.Add("@NotifyGroupID", SqlDbType.Int).Value = param.NotifyGroupID;
            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;

            foreach (int t in param.ActionIds)
            {
                row = table.NewRow();
                row["Value"] = t;
                table.Rows.Add(row);
            }

            var parameter = oComm.CreateParameter();
            parameter.TypeName = "Table_INT";
            parameter.Value = table;
            parameter.ParameterName = "@ActionIds";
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

        public int NotifyLevelGroupDelAll(int TenantID, int NotifyLevelID)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "NotifyLevelGroupDelAll";
            oComm.Parameters.Add("@NotifyLevelID", SqlDbType.Int).Value = NotifyLevelID;
            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;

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
