using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class StatePriorityColor_DAL : DALBase
    {
        public StatePriorityColor_DAL()
        {
        }

        public SqlDataReader StatePriorityColorGet(int StatePriorityColorID, int PageNumber, int PageSize, String StatePriorityName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatePriorityColorGet";
                oComm.Parameters.Add("@StatePriorityColorID", SqlDbType.Int).Value = StatePriorityColorID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@StatePriorityName", SqlDbType.VarChar).Value = StatePriorityName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int StatePriorityColorUpd(StatePriorityColor Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatePriorityColorUpd";

            oComm.Parameters.Add("@StatePriorityColorID", SqlDbType.Int).Value = Item.StatePriorityColorID;
            oComm.Parameters.Add("@StatePriorityColorIsArea", SqlDbType.Bit).Value = Item.StatePriorityColorIsArea;
            oComm.Parameters.Add("@StatePriorityColorAreaAlarm", SqlDbType.Bit).Value = Item.StatePriorityColorAreaAlarm;
            oComm.Parameters.Add("@StatePriorityColorStatePriorityID", SqlDbType.Int).Value = Item.StatePriorityColorStatePriorityID;
            oComm.Parameters.Add("@StatePriorityColorAlarmStateID", SqlDbType.Int).Value = Item.StatePriorityColorAlarmStateID;

            if (Item.StatePriorityColorText.Length > 0)
                oComm.Parameters.Add("@StatePriorityColorText", SqlDbType.VarChar).Value = Item.StatePriorityColorText;

            if (Item.StatePriorityColorBg.Length > 0)
                oComm.Parameters.Add("@StatePriorityColorBg", SqlDbType.VarChar).Value = Item.StatePriorityColorBg;

            if (Item.StatePriorityColorMarker.Length > 0)
                oComm.Parameters.Add("@StatePriorityColorMarker", SqlDbType.VarChar).Value = Item.StatePriorityColorMarker;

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

        public int StatePriorityColorDel(int StatePriorityColorID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatePriorityColorDel";
            oComm.Parameters.Add("@StatePriorityColorID", SqlDbType.Int).Value = StatePriorityColorID;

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
