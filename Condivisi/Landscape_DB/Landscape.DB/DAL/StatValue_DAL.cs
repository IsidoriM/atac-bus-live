using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class StatValue_DAL : DALBase
    {
        public StatValue_DAL()
        {
        }

        public SqlDataReader StatValueGet(int UserID, int TenantID, StatValueParam Params)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatValueGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;

                if (Params.DateStart != null)
                    oComm.Parameters.Add("@DateStart", SqlDbType.DateTime).Value = Params.DateStart;

                if (Params.DateEnd != null)
                    oComm.Parameters.Add("@DateEnd", SqlDbType.DateTime).Value = Params.DateEnd;

                if (Params.LocationID > 0)
                    oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = Params.LocationID;

                if (Params.DeviceID > 0)
                    oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Params.DeviceID;

                if (Params.DeviceParentID > 0)
                    oComm.Parameters.Add("@DeviceParentID", SqlDbType.Int).Value = Params.DeviceParentID;

                if (Params.AttribID > 0)
                    oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = Params.AttribID;

                if (Params.DeviceModelID > 0)
                    oComm.Parameters.Add("@DeviceModelID", SqlDbType.Int).Value = Params.DeviceModelID;

                if (Params.DeviceTypeID > 0)
                    oComm.Parameters.Add("@DeviceTypeID", SqlDbType.Int).Value = Params.DeviceTypeID;

                if (Params.ValueMin != 99999999)
                    oComm.Parameters.Add("@ValueMin", SqlDbType.Int).Value = Params.ValueMin;

                if (Params.ValueMax != 99999999)
                    oComm.Parameters.Add("@ValueMax", SqlDbType.Int).Value = Params.ValueMax;

                if(Params.SiteID > 0)
                    oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = Params.SiteID;

                oComm.Parameters.Add("@GroupMode", SqlDbType.Int).Value = Params.GroupMode;
                oComm.Parameters.Add("@FunctMode", SqlDbType.Int).Value = Params.FunctMode;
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

        public int StatValueExec(int MaxMonths)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatValueExec";

            oComm.Parameters.Add("@MaxMonths", SqlDbType.Int).Value = MaxMonths;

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

