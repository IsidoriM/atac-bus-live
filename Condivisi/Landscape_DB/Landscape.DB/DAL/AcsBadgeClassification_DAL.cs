using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DAL
{
    class AcsBadgeClassification_DAL : DALBase
    {
        public AcsBadgeClassification_DAL()
        {
        }

        public SqlDataReader AcsBadgeClassificationGet(int UserID, int AcsBadgeClassificationID, string AcsBadgeClassificationName, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsBadgeClassificationGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@AcsBadgeClassificationID", SqlDbType.Int).Value = AcsBadgeClassificationID;
                oComm.Parameters.Add("@AcsBadgeClassificationName", SqlDbType.VarChar).Value = AcsBadgeClassificationName;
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

        public SqlDataReader AcsUserBadgeClassificationGet(int UserID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsUserBadgeClassificationGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;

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
