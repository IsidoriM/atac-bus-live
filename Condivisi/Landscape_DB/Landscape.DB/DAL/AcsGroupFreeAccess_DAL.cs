using Landscape.DB.DML;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsGroupFreeAccess_DAL : DALBase
    {
        public AcsGroupFreeAccess_DAL()
        {
        }

        public SqlDataReader AcsGroupFreeAccessGet(int AcsGroupFreeAccessID, int AcsGateGroupID, int AcsTimeID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsGroupFreeAccessGet";
                oComm.Parameters.Add("@AcsGroupFreeAccessID", SqlDbType.Int).Value = AcsGroupFreeAccessID;
                oComm.Parameters.Add("@AcsGateGroupID", SqlDbType.Int).Value = AcsGateGroupID;
                oComm.Parameters.Add("@AcsTimeID", SqlDbType.Int).Value = AcsTimeID;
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

        public int AcsGroupFreeAccessUpd(int TenantID, AcsGroupFreeAccess Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsGroupFreeAccessUpd";

            if (Item.AcsGroupFreeAccessID > 0)
                oComm.Parameters.Add("@AcsGroupFreeAccessID", SqlDbType.Int).Value = Item.AcsGroupFreeAccessID;

            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@AcsGateGroupID", SqlDbType.Int).Value = Item.AcsGateGroupID;
            oComm.Parameters.Add("@AcsTimeID", SqlDbType.Int).Value = Item.AcsTimeID;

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

        public int AcsGroupFreeAccessDel(int TenantID, int AcsGroupFreeAccessID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsGroupFreeAccessDel";
            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@AcsGroupFreeAccessID", SqlDbType.Int).Value = AcsGroupFreeAccessID;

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
