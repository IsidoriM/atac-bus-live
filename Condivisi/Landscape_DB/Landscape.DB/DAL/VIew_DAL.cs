using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class View_DAL : DALBase
    {
        public View_DAL()
        {
        }

        public SqlDataReader ViewGet(int ViewID, String ViewName, int PageNumber, int PageSize, bool Patrol)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "ViewGet";
                oComm.Parameters.Add("@ViewID", SqlDbType.Int).Value = ViewID;
                oComm.Parameters.Add("@ViewName", SqlDbType.VarChar).Value = ViewName;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@Patrol", SqlDbType.Int).Value = Patrol;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public int ViewUpd(View Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "ViewUpd";

            if (Item.ViewID > 0)
                oComm.Parameters.Add("@ViewID", SqlDbType.Int).Value = Item.ViewID;

            oComm.Parameters.Add("@ViewName", SqlDbType.VarChar).Value = Item.ViewName;
            oComm.Parameters.Add("@ViewDescr", SqlDbType.VarChar).Value = Item.ViewDescr;
            oComm.Parameters.Add("@ViewViewLayoutID", SqlDbType.Int).Value = Item.ViewViewLayoutID;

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

        public int ViewDel(int ViewID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "ViewDel";
            oComm.Parameters.Add("@ViewID", SqlDbType.Int).Value = ViewID;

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
