using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.Utility;

namespace Landscape.DB.DAL
{
    public class StatCount_DAL : DALBase
    {
        public StatCount_DAL()
        {

        }

        public SqlDataReader StatCountGet(int StatCountID, string StatCountEvent, int StatCountDeviceID, int StatCountAttributeID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatCountGet";
                oComm.Parameters.Add("@StatCountID", SqlDbType.Int).Value = StatCountID;
                oComm.Parameters.Add("@StatCountEvent", SqlDbType.VarChar).Value = StatCountEvent;
                oComm.Parameters.Add("@StatCountDeviceID", SqlDbType.Int).Value = StatCountDeviceID;
                oComm.Parameters.Add("@StatCountAttributeID", SqlDbType.Int).Value = StatCountAttributeID;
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

        public int StatCountUpd(StatCount Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatCountUpd";

            if (Item.StatCountID > 0)
                oComm.Parameters.Add("@StatCountID", SqlDbType.Int).Value = Item.StatCountID;

            oComm.Parameters.Add("@StatCountEvent", SqlDbType.VarChar).Value = Item.StatCountEvent;
            oComm.Parameters.Add("@StatCountDeviceID", SqlDbType.Int).Value = Item.StatCountDeviceID;
            oComm.Parameters.Add("@StatCountAttributeID", SqlDbType.Int).Value = Item.StatCountAttributeID;
            oComm.Parameters.Add("@StatCountAttributeValue", SqlDbType.Decimal).Value = Item.StatCountAttributeValue;
            oComm.Parameters.Add("@StatCountExtraValue", SqlDbType.Decimal).Value = Item.StatCountExtraValue;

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

        public int StatCountEvent(StatCount Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatCountEvent";

            oComm.Parameters.Add("@StatCountEvent", SqlDbType.VarChar).Value = Item.StatCountEvent;
            oComm.Parameters.Add("@StatCountDeviceID", SqlDbType.Int).Value = Item.StatCountDeviceID;
            oComm.Parameters.Add("@StatCountAttributeID", SqlDbType.Int).Value = Item.StatCountAttributeID;
            oComm.Parameters.Add("@StatCountAttributeValue", SqlDbType.Decimal).Value = Item.StatCountAttributeValue;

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

        public int StatCountDel(int StatCountID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatCountDel";
            oComm.Parameters.Add("@StatCountID", SqlDbType.Int).Value = StatCountID;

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

        public int StatCountSampling()
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatCountSampling";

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

        public SqlDataReader StatCountRGet(StatCountParam Params)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatCountRGet";

                if (Params.DateStart != null)
                    oComm.Parameters.Add("@DateStart", SqlDbType.DateTime).Value = Params.DateStart;

                if (Params.DateEnd != null)
                    oComm.Parameters.Add("@DateEnd", SqlDbType.DateTime).Value = Params.DateEnd;

                if (Params.DeviceID > 0)
                    oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Params.DeviceID;

                if (Params.AttribID > 0)
                    oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = Params.AttribID;

                oComm.Parameters.Add("@GroupMode", SqlDbType.Int).Value = Params.GroupMode;
                oComm.Parameters.Add("@ChartMode", SqlDbType.Int).Value = Params.ChartMode;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = Params.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = Params.PageSize;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}
