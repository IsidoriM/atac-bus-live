using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class MultiAttrib_DAL : DALBase
    {
        public MultiAttrib_DAL()
        {
        }

        public SqlDataReader MultiAttribGet(int MultiAttribID, int PageNumber, int PageSize, String MultiAttribName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "MultiAttribGet";
                oComm.Parameters.Add("@MultiAttribID", SqlDbType.Int).Value = MultiAttribID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@MultiAttribName", SqlDbType.VarChar).Value = MultiAttribName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int MultiAttribUpd(MultiAttrib Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "MultiAttribUpd";

            oComm.Parameters.Add("@MultiAttribID", SqlDbType.Int).Value = Item.MultiAttribID;
            oComm.Parameters.Add("@MultiAttribName", SqlDbType.VarChar).Value = Item.MultiAttribName;
            oComm.Parameters.Add("@MultiAttribDescr", SqlDbType.VarChar).Value = Item.MultiAttribDescr;
            oComm.Parameters.Add("@MultiAttribDisableHistory", SqlDbType.VarChar).Value = Item.MultiAttribDisableHistory;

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

        public int MultiAttribDel(int MultiAttribID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "MultiAttribDel";
            oComm.Parameters.Add("@MultiAttribID", SqlDbType.Int).Value = MultiAttribID;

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

        public int MultiAttribChkAdd(int MultiAttribID, int AttribID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "MultiAttribChkAdd";
            oComm.Parameters.Add("@MultiAttribID", SqlDbType.Int).Value = MultiAttribID;
            oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = AttribID;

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
