using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Procedure_DAL : DALBase
    {
        public Procedure_DAL()
        {
        }

        public SqlDataReader ProcedureGet(  int ProcedureID,
                                            String ProcedureName,
                                            String ProcedureDescr,
                                            int ProcedureDeviceID,
                                            int ProcedureDeviceTypeID,
                                            int ProcedureDeviceModelID,
                                            int ProcedureMultiAttribStateID,
                                            int PageNumber,
                                            int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "ProcedureGet";
                oComm.Parameters.Add("@ProcedureID", SqlDbType.Int).Value = ProcedureID;
                oComm.Parameters.Add("@ProcedureName", SqlDbType.VarChar).Value = ProcedureName;
                oComm.Parameters.Add("@ProcedureDescr", SqlDbType.VarChar).Value = ProcedureDescr;
                oComm.Parameters.Add("@ProcedureDeviceID", SqlDbType.Int).Value = ProcedureDeviceID;
                oComm.Parameters.Add("@ProcedureDeviceTypeID", SqlDbType.Int).Value = ProcedureDeviceTypeID;
                oComm.Parameters.Add("@ProcedureDeviceModelID", SqlDbType.Int).Value = ProcedureDeviceModelID;
                oComm.Parameters.Add("@ProcedureMultiAttribStateID", SqlDbType.Int).Value = ProcedureMultiAttribStateID;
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

        public SqlDataReader ProcedureAlarmGet(int DeviceID, int MultiAttribStateID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "ProcedureAlarmGet";
                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;
                oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.VarChar).Value = MultiAttribStateID;
                oComm.Parameters.Add("@List", SqlDbType.Bit).Value = 1;

                SqlParameter oParamOutput1 = new SqlParameter("@ProcedureID", SqlDbType.Int);
                oParamOutput1.Direction = ParameterDirection.Output;
                oComm.Parameters.Add(oParamOutput1);

                SqlParameter oParamOutput2 = new SqlParameter("@ProcedureMandatory", SqlDbType.Int);
                oParamOutput2.Direction = ParameterDirection.Output;
                oComm.Parameters.Add(oParamOutput2);

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int ProcedureUpd(Procedure Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "ProcedureUpd";

            if (Item.ProcedureID>0)
                oComm.Parameters.Add("@ProcedureID", SqlDbType.Int).Value = Item.ProcedureID;

            if (Item.ProcedureSiteID > 0)
                oComm.Parameters.Add("@ProcedureSiteID", SqlDbType.Int).Value = Item.ProcedureSiteID;

            oComm.Parameters.Add("@ProcedureName", SqlDbType.VarChar).Value = Item.ProcedureName;
            oComm.Parameters.Add("@ProcedureDescr", SqlDbType.VarChar).Value = Item.ProcedureDescr;

            if (Item.ProcedureDeviceID>0)
                oComm.Parameters.Add("@ProcedureDeviceID", SqlDbType.Int).Value = Item.ProcedureDeviceID;

            if (Item.ProcedureDeviceTypeID > 0)
                oComm.Parameters.Add("@ProcedureDeviceTypeID", SqlDbType.Int).Value = Item.ProcedureDeviceTypeID;

            if (Item.ProcedureDeviceModelID > 0)
                oComm.Parameters.Add("@ProcedureDeviceModelID", SqlDbType.Int).Value = Item.ProcedureDeviceModelID;

            oComm.Parameters.Add("@ProcedureAttribID", SqlDbType.Int).Value = Item.ProcedureAttribID;
            oComm.Parameters.Add("@ProcedureMultiAttribStateID", SqlDbType.Int).Value = Item.ProcedureMultiAttribStateID;
            oComm.Parameters.Add("@ProcedureActive", SqlDbType.Bit).Value = Item.ProcedureActive;
            oComm.Parameters.Add("@ProcedureMandatory", SqlDbType.Bit).Value = Item.ProcedureMandatory;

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

        public int ProcedureDel(int ProcedureID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "ProcedureDel";
            oComm.Parameters.Add("@ProcedureID", SqlDbType.Int).Value = ProcedureID;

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
