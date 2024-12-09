using Landscape.DB.DML;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsTimeBadgeGroup_DAL : DALBase
    {
        public AcsTimeBadgeGroup_DAL()
        {
        }

        public SqlDataReader AcsTimeBadgeGroupGet(int AcsTimeBadgeGroupID, int AcsAuthBadgeGroupID, int AcsTimeID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsTimeBadgeGroupGet";
                oComm.Parameters.Add("@AcsTimeBadgeGroupID", SqlDbType.Int).Value = AcsTimeBadgeGroupID;
                oComm.Parameters.Add("@AcsAuthBadgeGroupID", SqlDbType.Int).Value = AcsAuthBadgeGroupID;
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

        public int AcsTimeBadgeGroupUpd(int TenantID, AcsTimeBadgeGroup Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsTimeBadgeGroupUpd";

            if (Item.AcsTimeBadgeGroupID > 0)
                oComm.Parameters.Add("@AcsTimeBadgeGroupID", SqlDbType.Int).Value = Item.AcsTimeBadgeGroupID;

            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@AcsAuthBadgeGroupID", SqlDbType.Int).Value = Item.AcsAuthBadgeGroupID;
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

        public int AcsTimeBadgeGroupDel(int TenantID, int AcsTimeBadgeGroupID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsTimeBadgeGroupDel";
            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@AcsTimeBadgeGroupID", SqlDbType.Int).Value = AcsTimeBadgeGroupID;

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
