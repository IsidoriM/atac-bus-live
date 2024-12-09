using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class ViewLayoutRect_DAL : DALBase
    {
        public ViewLayoutRect_DAL()
        {
        }

        public SqlDataReader ViewLayoutRectGet(int ViewLayoutViewLayoutID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "ViewLayoutRectGet";
                oComm.Parameters.Add("@ViewLayoutViewLayoutID", SqlDbType.Int).Value = ViewLayoutViewLayoutID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public int ViewLayoutRectUpd(ViewLayoutRect Item)
        //{
        //    SqlCommand oComm = null;

        //    oComm = new SqlCommand();
        //    oComm.Connection = DAL_Conn;
        //    oComm.CommandType = System.Data.CommandType.StoredProcedure;
        //    oComm.CommandText = "ViewLayoutRectUpd";

        //    oComm.Parameters.Add("@ViewLayoutRectID", SqlDbType.Int).Value = Item.ViewLayoutRectID;
        //    oComm.Parameters.Add("@ViewLayoutRectRoleID", SqlDbType.Int).Value = Item.ViewLayoutRectRoleID;
        //    oComm.Parameters.Add("@ViewLayoutRectGrantID", SqlDbType.Int).Value = Item.ViewLayoutRectGrantID;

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

        //public int ViewLayoutRectDel(int ViewLayoutRectID)
        //{
        //    SqlCommand oComm = null;
        //    oComm = new SqlCommand();
        //    oComm.Connection = DAL_Conn;
        //    oComm.CommandType = System.Data.CommandType.StoredProcedure;
        //    oComm.CommandText = "ViewLayoutRectDel";
        //    oComm.Parameters.Add("@ViewLayoutRectID", SqlDbType.Int).Value = ViewLayoutRectID;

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
