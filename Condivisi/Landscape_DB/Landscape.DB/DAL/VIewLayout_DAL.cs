using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class ViewLayout_DAL : DALBase
    {
        public ViewLayout_DAL()
        {
        }

        public SqlDataReader ViewLayoutGet(int ViewLayoutID, String ViewLayoutName, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "ViewLayoutGet";
                oComm.Parameters.Add("@ViewLayoutID", SqlDbType.Int).Value = ViewLayoutID;
                oComm.Parameters.Add("@ViewLayoutName", SqlDbType.VarChar).Value = ViewLayoutName;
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


        //public int ViewLayoutUpd(ViewLayout Item)
        //{
        //    SqlCommand oComm = null;

        //    oComm = new SqlCommand();
        //    oComm.Connection = DAL_Conn;
        //    oComm.CommandType = System.Data.CommandType.StoredProcedure;
        //    oComm.CommandText = "ViewLayoutUpd";

        //    oComm.Parameters.Add("@ViewLayoutID", SqlDbType.Int).Value = Item.ViewLayoutID;
        //    oComm.Parameters.Add("@ViewLayoutRoleID", SqlDbType.Int).Value = Item.ViewLayoutRoleID;
        //    oComm.Parameters.Add("@ViewLayoutGrantID", SqlDbType.Int).Value = Item.ViewLayoutGrantID;

        //    SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
        //    oParamOutput.Direction = ParameterDirection.Output;
        //    oComm.Parameters.Add(oParamOutput);

        //    oComm.Transaction = DAL_Tran;

        //    try
        //    {
        //        oComm.ExecuteNonQuery();
        //        return int.Parse(oParamOutput.Value.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public int ViewLayoutDel(int ViewLayoutID)
        //{
        //    SqlCommand oComm = null;
        //    oComm = new SqlCommand();
        //    oComm.Connection = DAL_Conn;
        //    oComm.CommandType = System.Data.CommandType.StoredProcedure;
        //    oComm.CommandText = "ViewLayoutDel";
        //    oComm.Parameters.Add("@ViewLayoutID", SqlDbType.Int).Value = ViewLayoutID;

        //    SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
        //    oParamOutput.Direction = ParameterDirection.Output;
        //    oComm.Parameters.Add(oParamOutput);

        //    oComm.Transaction = DAL_Tran;

        //    try
        //    {
        //        oComm.ExecuteNonQuery();
        //        return int.Parse(oParamOutput.Value.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
    }

}
