using Landscape.DB.DML;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsAuthBadgeGroup_DAL : DALBase
    {
        public AcsAuthBadgeGroup_DAL()
        {
        }

        public SqlDataReader AcsAuthBadgeGroupGet(int TenantID, int AcsAuthBadgeGroupID, int AcsBadgeID, int AcsGateGroupID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsAuthBadgeGroupGet";
                //oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@AcsAuthBadgeGroupID", SqlDbType.Int).Value = AcsAuthBadgeGroupID;
                oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = AcsBadgeID;
                oComm.Parameters.Add("@AcsGateGroupID", SqlDbType.Int).Value = AcsGateGroupID;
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

        public int AcsAuthBadgeGroupUpd(int TenantID, AcsAuthBadgeGroup Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsAuthBadgeGroupUpd";

            if (Item.AcsAuthBadgeGroupID > 0)
                oComm.Parameters.Add("@AcsAuthBadgeGroupID", SqlDbType.Int).Value = Item.AcsAuthBadgeGroupID;

            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = Item.AcsBadgeID;
            oComm.Parameters.Add("@AcsGateGroupID", SqlDbType.Int).Value = Item.AcsGateGroupID;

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

        public int AcsAuthBadgeGroupDel(int TenantID, int AcsAuthBadgeGroupID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsAuthBadgeGroupDel";
            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@AcsAuthBadgeGroupID", SqlDbType.Int).Value = AcsAuthBadgeGroupID;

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
