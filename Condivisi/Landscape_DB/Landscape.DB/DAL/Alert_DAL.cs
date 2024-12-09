using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Alert_DAL : DALBase
    {
        public Alert_DAL()
        {
        }

        public SqlDataReader AlertGet(int AlertID, int AlertSiteID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AlertGet";
                oComm.Parameters.Add("@AlertID", SqlDbType.Int).Value = AlertID;
                oComm.Parameters.Add("@AlertSiteID", SqlDbType.Int).Value = AlertSiteID;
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

        public int AlertUpd(Alert Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AlertUpd";

            if (Item.AlertID>0)
                oComm.Parameters.Add("@AlertID", SqlDbType.Int).Value = Item.AlertID;

            oComm.Parameters.Add("@AlertName", SqlDbType.VarChar).Value = Item.AlertName;
            oComm.Parameters.Add("@AlertDescr", SqlDbType.VarChar).Value = Item.AlertDescr;
            oComm.Parameters.Add("@AlertMessage", SqlDbType.VarChar).Value = Item.AlertMessage;
            oComm.Parameters.Add("@AlertAttribID", SqlDbType.Int).Value = Item.AlertAttribID;

            if (Item.AlertDeviceID > 0)
                oComm.Parameters.Add("@AlertDeviceID", SqlDbType.Int).Value = Item.AlertDeviceID;

            if (Item.AlertDeviceTypeID > 0)
                oComm.Parameters.Add("@AlertDeviceTypeID", SqlDbType.Int).Value = Item.AlertDeviceTypeID;

            if (Item.AlertDeviceModelID > 0)
                oComm.Parameters.Add("@AlertDeviceModelID", SqlDbType.Int).Value = Item.AlertDeviceModelID;

            oComm.Parameters.Add("@AlertMultiAttribStateID", SqlDbType.Int).Value = Item.AlertMultiAttribStateID;
            oComm.Parameters.Add("@AlertCloseMultiAttribStateID", SqlDbType.Int).Value = Item.AlertCloseMultiAttribStateID;
            oComm.Parameters.Add("@AlertSiteID", SqlDbType.Int).Value = Item.AlertSiteID;
            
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

        public int AlertDel(int AlertID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AlertDel";
            oComm.Parameters.Add("@AlertID", SqlDbType.Int).Value = AlertID;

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
