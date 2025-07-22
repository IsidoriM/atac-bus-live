using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsAuthCategoryGroup_DAL : DALBase
    {
        public AcsAuthCategoryGroup_DAL()
        {
        }

        public SqlDataReader AcsAuthCategoryGroupGet(int AcsAuthCategoryGroupID, int AcsGateGroupID, int AcsCategoryID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsAuthCategoryGroupGet";
                oComm.Parameters.Add("@AcsAuthCategoryGroupID", SqlDbType.Int).Value = AcsAuthCategoryGroupID;
                oComm.Parameters.Add("@AcsGateGroupID", SqlDbType.Int).Value = AcsGateGroupID;
                oComm.Parameters.Add("@AcsCategoryID", SqlDbType.Int).Value = AcsCategoryID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Transaction = DAL_Tran;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int AcsAuthCategoryGroupUpd(int UserID, AcsAuthCategoryGroup Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsAuthCategoryGroupUpd";

            if (Item.AcsAuthCategoryGroupID > 0)
                oComm.Parameters.Add("@AcsAuthCategoryGroupID", SqlDbType.Int).Value = Item.AcsAuthCategoryGroupID;

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@AcsGateGroupID", SqlDbType.Int).Value = Item.AcsGateGroupID;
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

        public int AcsAuthCategoryGroupDel(int AcsAuthCategoryGroupID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsAuthCategoryGroupDel";
            oComm.Parameters.Add("@AcsAuthCategoryGroupID", SqlDbType.Int).Value = AcsAuthCategoryGroupID;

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
