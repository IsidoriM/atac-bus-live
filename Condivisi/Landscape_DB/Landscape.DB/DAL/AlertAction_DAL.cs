using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class AlertAction_DAL : DALBase
    {
        public AlertAction_DAL()
        {
        }

        public SqlDataReader AlertActionGet(int AlertActionID, int AlertActionAlertID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AlertActionGet";
                oComm.Parameters.Add("@AlertActionID", SqlDbType.Int).Value = AlertActionID;
                oComm.Parameters.Add("@AlertActionAlertID", SqlDbType.Int).Value = AlertActionAlertID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int AlertActionUpd(AlertAction Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AlertActionUpd";

            if (Item.AlertActionID>0)
                oComm.Parameters.Add("@AlertActionID", SqlDbType.Int).Value = Item.AlertActionID;

            oComm.Parameters.Add("@AlertActionText", SqlDbType.VarChar).Value = Item.AlertActionText;
            oComm.Parameters.Add("@AlertActionAlertID", SqlDbType.Int).Value = Item.AlertActionAlertID;
            oComm.Parameters.Add("@AlertActionCommandTypeID", SqlDbType.Int).Value = Item.AlertActionCommandTypeID;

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

        public int AlertActionDel(int AlertActionID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AlertActionDel";
            oComm.Parameters.Add("@AlertActionID", SqlDbType.Int).Value = AlertActionID;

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
