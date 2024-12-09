using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class SkedJob_DAL : DALBase
    {
        public SkedJob_DAL()
        {
        }

        public SqlDataReader SkedDayJobGet(DateTime? SkedStartDate, DateTime? SkedEndDate, int SkedJobSiteID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "SkedDayJobGet";
                oComm.Parameters.Add("@SkedJobSiteID", SqlDbType.Int).Value = SkedJobSiteID;

                if (SkedStartDate != null)
                    oComm.Parameters.Add("@SkedStartDate", SqlDbType.DateTime).Value = SkedStartDate;

                if (SkedEndDate != null)
                    oComm.Parameters.Add("@SkedEndDate", SqlDbType.DateTime).Value = SkedEndDate;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader SkedJobGet(int SkedJobID, int SkedJobSiteID, String SkedJobName, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "SkedJobGet";
                oComm.Parameters.Add("@SkedJobID", SqlDbType.Int).Value = SkedJobID;
                oComm.Parameters.Add("@SkedJobSiteID", SqlDbType.Int).Value = SkedJobSiteID;
                oComm.Parameters.Add("@SkedJobName", SqlDbType.VarChar).Value = SkedJobName;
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

        public int SkedCloneDay(SkedCloneDay Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "SkedCloneDay";

            oComm.Parameters.Add("@SkedDate", SqlDbType.Date).Value = Item.SkedDate;
            oComm.Parameters.Add("@SkedStartDate", SqlDbType.Date).Value = Item.SkedStartDate;
            oComm.Parameters.Add("@SkedEndDate", SqlDbType.Date).Value = Item.SkedEndDate;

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

        public int SkedJobUpd(SkedJob Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "SkedJobUpd";

            if (Item.SkedJobID > 0)
                oComm.Parameters.Add("@SkedJobID", SqlDbType.Int).Value = Item.SkedJobID;

            oComm.Parameters.Add("@SkedJobSiteID", SqlDbType.Int).Value = Item.SkedJobSiteID;
            oComm.Parameters.Add("@SkedJobName", SqlDbType.VarChar).Value = Item.SkedJobName;
            oComm.Parameters.Add("@SkedJobDescr", SqlDbType.VarChar).Value = Item.SkedJobDescr;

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

        public int SkedJobDel(int SkedJobID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "SkedJobDel";
            oComm.Parameters.Add("@SkedJobID", SqlDbType.Int).Value = SkedJobID;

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
