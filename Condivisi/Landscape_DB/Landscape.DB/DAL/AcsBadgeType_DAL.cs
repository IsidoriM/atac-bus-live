using Landscape.DB.DML;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsBadgeType_DAL : DALBase
    {
        public AcsBadgeType_DAL()
        {
        }

        public SqlDataReader AcsBadgeTypeGet(int AcsBadgeTypeID, string AcsBadgeTypeName, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsBadgeTypeGet";
                oComm.Parameters.Add("@AcsBadgeTypeID", SqlDbType.Int).Value = AcsBadgeTypeID;
                oComm.Parameters.Add("@AcsBadgeTypeName", SqlDbType.VarChar).Value = AcsBadgeTypeName;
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

        public int AcsBadgeTypeUpd(AcsBadgeType Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsBadgeTypeUpd";

            if (Item.AcsBadgeTypeID > 0)
                oComm.Parameters.Add("@AcsBadgeTypeID", SqlDbType.Int).Value = Item.AcsBadgeTypeID;

            oComm.Parameters.Add("@AcsBadgeTypeName", SqlDbType.VarChar).Value = Item.AcsBadgeTypeName;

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

        public int AcsBadgeTypeDel(int AcsBadgeTypeID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsBadgeTypeDel";
            oComm.Parameters.Add("@AcsBadgeTypeID", SqlDbType.Int).Value = AcsBadgeTypeID;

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
