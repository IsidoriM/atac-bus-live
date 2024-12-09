using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsBadgeCategory_DAL : DALBase
    {
        public AcsBadgeCategory_DAL()
        {
        }

        public SqlDataReader AcsBadgeCategoryGet(int TenantID, int AcsBadgeCategoryID, int AcsBadgeID, int AcsCategoryID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.Transaction = DAL_Tran;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsBadgeCategoryGet";
                //oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@AcsBadgeCategoryID", SqlDbType.Int).Value = AcsBadgeCategoryID;
                oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = AcsBadgeID;
                oComm.Parameters.Add("@AcsCategoryID", SqlDbType.Int).Value = AcsCategoryID;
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

        public int AcsBadgeCategoryUpd(int TenantID, AcsBadgeCategory Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsBadgeCategoryUpd";

            if (Item.AcsBadgeCategoryID > 0)
                oComm.Parameters.Add("@AcsBadgeCategoryID", SqlDbType.Int).Value = Item.AcsBadgeCategoryID;

            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = Item.AcsBadgeID;
            oComm.Parameters.Add("@AcsCategoryID", SqlDbType.Int).Value = Item.AcsCategoryID;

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

        public int AcsBadgeCategoryDel(int TenantID, int AcsBadgeCategoryID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsBadgeCategoryDel";
            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@AcsBadgeCategoryID", SqlDbType.Int).Value = AcsBadgeCategoryID;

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
