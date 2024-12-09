using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class ProcedureStep_DAL : DALBase
    {
        public ProcedureStep_DAL()
        {
        }

        public SqlDataReader ProcedureStepGet(int ProcedureStepID, int ProcedureStepProcedureID, int PageNumber, int PageSize, String ProcedureStepDescr)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "ProcedureStepGet";
                oComm.Parameters.Add("@ProcedureStepID", SqlDbType.Int).Value = ProcedureStepID;
                oComm.Parameters.Add("@ProcedureStepProcedureID", SqlDbType.Int).Value = ProcedureStepProcedureID;
                oComm.Parameters.Add("@ProcedureStepDescr", SqlDbType.VarChar).Value = ProcedureStepDescr;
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

        public int ProcedureStepUpd(ProcedureStep Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "ProcedureStepUpd";

            if (Item.ProcedureStepID>0)
                oComm.Parameters.Add("@ProcedureStepID", SqlDbType.Int).Value = Item.ProcedureStepID;

            oComm.Parameters.Add("@ProcedureStepDescr", SqlDbType.VarChar).Value = Item.ProcedureStepDescr;
            oComm.Parameters.Add("@ProcedureStepProcedureID", SqlDbType.Int).Value = Item.ProcedureStepProcedureID;

            if (Item.ProcedureStepRoleID > 0)
                oComm.Parameters.Add("@ProcedureStepRoleID", SqlDbType.Int).Value = Item.ProcedureStepRoleID;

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

        public int ProcedureStepSwp(int ProcedureStepID1, int ProcedureStepID2,
                                    int ProcedureStepOrder1, int ProcedureStepOrder2)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "ProcedureStepSwp";
            oComm.Parameters.Add("@ProcedureStepID1", SqlDbType.Int).Value = ProcedureStepID1;
            oComm.Parameters.Add("@ProcedureStepID2", SqlDbType.Int).Value = ProcedureStepID2;
            oComm.Parameters.Add("@ProcedureStepOrder1", SqlDbType.Int).Value = ProcedureStepOrder1;
            oComm.Parameters.Add("@ProcedureStepOrder2", SqlDbType.Int).Value = ProcedureStepOrder2;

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

        public int ProcedureStepDel(int ProcedureStepID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "ProcedureStepDel";
            oComm.Parameters.Add("@ProcedureStepID", SqlDbType.Int).Value = ProcedureStepID;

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
