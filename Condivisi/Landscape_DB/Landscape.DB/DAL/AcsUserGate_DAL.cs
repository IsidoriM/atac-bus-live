using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsUserGate_DAL : DALBase
    {
        public AcsUserGate_DAL()
        {
        }

        public SqlDataReader AcsUserGateGet(int AcsUserID, int AcsBadgeID, string AcsBadgeCode, string AcsBadgeSN/*, int PageNumber, int PageSize*/)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsUserGateGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = AcsUserID;
                oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = AcsBadgeID;
                oComm.Parameters.Add("@AcsBadgeCode", SqlDbType.VarChar).Value = AcsBadgeCode;
                oComm.Parameters.Add("@AcsBadgeSN", SqlDbType.VarChar).Value = AcsBadgeSN;
                //oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                //oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader AcsUserGatePmlGet(int DeviceParentID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsUserGatePmlGet";
                oComm.Parameters.Add("@DeviceParentID", SqlDbType.Int).Value = DeviceParentID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }

}
