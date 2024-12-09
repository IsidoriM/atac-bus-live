using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Attrib_DAL : DALBase
    {
        public Attrib_DAL()
        {
        }

        public SqlDataReader AttribGet(int AttribID, bool FromPmlOnly, int PageNumber, int PageSize, String AttribName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AttribGet";
                oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = AttribID;
                oComm.Parameters.Add("@FromPmlOnly", SqlDbType.Bit).Value = FromPmlOnly;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@AttribName", SqlDbType.VarChar).Value = AttribName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int AttribUpd(Attrib Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AttribUpd";

            oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = Item.AttribID;
            oComm.Parameters.Add("@AttribName", SqlDbType.VarChar).Value = Item.AttribName;
            oComm.Parameters.Add("@AttribDescr", SqlDbType.VarChar).Value = Item.AttribDescr;
            oComm.Parameters.Add("@AttribValueTypeID", SqlDbType.Int).Value = Item.AttribValueTypeID;

            if (Item.AttribMultiAttribID>0)
                oComm.Parameters.Add("@AttribMultiAttribID", SqlDbType.Int).Value = Item.AttribMultiAttribID;

            oComm.Parameters.Add("@AttribValueTextMaxLength", SqlDbType.Int).Value = Item.AttribValueTextMaxLength;
            oComm.Parameters.Add("@AttribFromPML", SqlDbType.Bit).Value = Item.AttribFromPML;
            oComm.Parameters.Add("@AttribValueStat", SqlDbType.Bit).Value = Item.AttribValueStat;
           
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

        public int AttribDel(int AttribID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AttribDel";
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
