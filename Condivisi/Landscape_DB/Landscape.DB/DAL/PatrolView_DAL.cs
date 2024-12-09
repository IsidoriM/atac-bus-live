using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class PatrolView_DAL : DALBase
    {
        public PatrolView_DAL()
        {
        }

        public SqlDataReader PatrolViewGet(int PatrolID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "PatrolViewGet";
                oComm.Parameters.Add("@PatrolID", SqlDbType.Int).Value = PatrolID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public int PatrolViewUpd(PatrolView Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "PatrolViewUpd";

            if (Item.PatrolViewID > 0)
                oComm.Parameters.Add("@PatrolViewID", SqlDbType.Int).Value = Item.PatrolViewID;

            if (Item.PatrolID > 0)
                oComm.Parameters.Add("@PatrolID", SqlDbType.Int).Value = Item.PatrolID;

            if (Item.CamDeviceID > 0)
                oComm.Parameters.Add("@CamDeviceID", SqlDbType.Int).Value = Item.CamDeviceID;

            if (Item.ViewID > 0)
                oComm.Parameters.Add("@ViewID", SqlDbType.Int).Value = Item.ViewID;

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

        public int PatrolViewDel(int PatrolViewID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "PatrolViewDel";
            oComm.Parameters.Add("@PatrolViewID", SqlDbType.Int).Value = PatrolViewID;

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

        public int PatrolViewSwp(   int PatrolViewID1, int PatrolViewID2,
                                    int PatrolViewOrder1, int PatrolViewOrder2)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "PatrolViewSwp";
            oComm.Parameters.Add("@PatrolViewID1", SqlDbType.Int).Value = PatrolViewID1;
            oComm.Parameters.Add("@PatrolViewID2", SqlDbType.Int).Value = PatrolViewID2;
            oComm.Parameters.Add("@PatrolViewOrder1", SqlDbType.Int).Value = PatrolViewOrder1;
            oComm.Parameters.Add("@PatrolViewOrder2", SqlDbType.Int).Value = PatrolViewOrder2;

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
