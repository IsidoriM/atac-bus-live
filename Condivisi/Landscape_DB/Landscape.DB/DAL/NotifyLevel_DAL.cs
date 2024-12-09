using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class NotifyLevel_DAL : DALBase
    {
        public NotifyLevel_DAL()
        {
        }

        public SqlDataReader NotifyLevelGet(int TenantID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "NotifyLevelGet";
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader NotifyLevelInfoGet(int TenantID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "NotifyLevelInfoGet";
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int NotifyLevelUpd(int TenantID, NotifyLevelUpdParam Item)
        {
            DataRow row;
            SqlCommand oComm = null;
            var table = new DataTable();
            table.Columns.Add("Value", typeof(int));

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "NotifyLevelUpd";

            if (Item.NotifyLevelID > 0)
                oComm.Parameters.Add("@NotifyLevelID", SqlDbType.Int).Value = Item.NotifyLevelID;

            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@NotifyLevelName", SqlDbType.VarChar).Value = Item.NotifyLevelName;
            oComm.Parameters.Add("@NotifyLevelDescr", SqlDbType.VarChar).Value = Item.NotifyLevelDescr;

            foreach (int t in Item.LocationsLevel)
            {
                row = table.NewRow();
                row["Value"] = t;
                table.Rows.Add(row);
            }
            var parameter = oComm.CreateParameter();
            parameter.TypeName = "Table_INT";
            parameter.Value = table;
            parameter.ParameterName = "@LocationsLevel";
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

        public int NotifyLevelDel(int NotifyLevelID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "NotifyLevelDel";
            oComm.Parameters.Add("@NotifyLevelID", SqlDbType.Int).Value = NotifyLevelID;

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
