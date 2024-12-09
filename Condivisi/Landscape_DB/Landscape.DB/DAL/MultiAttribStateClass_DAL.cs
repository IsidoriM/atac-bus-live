using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class MultiAttribStateClass_DAL : DALBase
    {
        public MultiAttribStateClass_DAL()
        {
        }

        public SqlDataReader MultiAttribStateClassGet(int MultiAttribStateClassID, String MultiAttribStateClassName, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "MultiAttribStateClassGet";
                oComm.Parameters.Add("@MultiAttribStateClassID", SqlDbType.Int).Value = MultiAttribStateClassID;
                oComm.Parameters.Add("@MultiAttribStateClassName", SqlDbType.VarChar).Value = MultiAttribStateClassName;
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


        public int MultiAttribStateClassUpd(MultiAttribStateClass Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "MultiAttribStateClassUpd";

            oComm.Parameters.Add("@MultiAttribStateClassID", SqlDbType.Int).Value = Item.MultiAttribStateClassID;
            oComm.Parameters.Add("@MultiAttribStateClassName", SqlDbType.VarChar).Value = Item.MultiAttribStateClassName;
            oComm.Parameters.Add("@MultiAttribStateClassDescr", SqlDbType.VarChar).Value = Item.MultiAttribStateClassDescr;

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

        public int MultiAttribStateClassDel(int MultiAttribStateClassID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "MultiAttribStateClassDel";
            oComm.Parameters.Add("@MultiAttribStateClassID", SqlDbType.Int).Value = MultiAttribStateClassID;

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
