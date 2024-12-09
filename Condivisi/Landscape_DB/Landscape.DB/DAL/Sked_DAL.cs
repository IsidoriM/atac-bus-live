using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Sked_DAL : DALBase
    {
        public Sked_DAL()
        {
        }

        public int SkedUpd(Sked Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "SkedUpd";

            if (Item.SkedID > 0)
                oComm.Parameters.Add("@SkedID", SqlDbType.Int).Value = Item.SkedID;

            oComm.Parameters.Add("@SkedSkedJobID", SqlDbType.Int).Value = Item.SkedSkedJobID;
            oComm.Parameters.Add("@SkedDate", SqlDbType.DateTime).Value = Item.SkedDate;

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

        public SqlDataReader SkedExec()
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "SkedExec";
            oComm.Transaction = DAL_Tran;

            try
            {
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int SkedDel(int SkedID, DateTime? SkedDate)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "SkedDel";

            if (SkedID > 0)
                oComm.Parameters.Add("@SkedID", SqlDbType.Int).Value = SkedID;

            if (SkedDate != null)
                oComm.Parameters.Add("@SkedDate", SqlDbType.Date).Value = SkedDate;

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


        public int SkedDone(int SkedID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "SkedDone";

            oComm.Parameters.Add("@SkedID", SqlDbType.Int).Value = SkedID;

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
