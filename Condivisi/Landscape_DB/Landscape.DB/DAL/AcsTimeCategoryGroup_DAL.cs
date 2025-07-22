using Landscape.DB.DML;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsTimeCategoryGroup_DAL : DALBase
    {
        public AcsTimeCategoryGroup_DAL()
        {
        }

        public SqlDataReader AcsTimeCategoryGroupGet(int AcsTimeCategoryGroupID, int AcsAuthCategoryGroupID, int AcsTimeID, int AcsGateGroupID, int AcsCategoryID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsTimeCategoryGroupGet";
                oComm.Parameters.Add("@AcsTimeCategoryGroupID", SqlDbType.Int).Value = AcsTimeCategoryGroupID;
                oComm.Parameters.Add("@AcsAuthCategoryGroupID", SqlDbType.Int).Value = AcsAuthCategoryGroupID;
                oComm.Parameters.Add("@AcsTimeID", SqlDbType.Int).Value = AcsTimeID;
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

        public int AcsTimeCategoryGroupUpd(AcsTimeCategoryGroup Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsTimeCategoryGroupUpd";

            if (Item.AcsTimeCategoryGroupID > 0)
                oComm.Parameters.Add("@AcsTimeCategoryGroupID", SqlDbType.Int).Value = Item.AcsTimeCategoryGroupID;

            oComm.Parameters.Add("@AcsAuthCategoryGroupID", SqlDbType.Int).Value = Item.AcsAuthCategoryGroupID;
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

        public int AcsTimeCategoryGroupDel(int AcsTimeCategoryGroupID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsTimeCategoryGroupDel";
            oComm.Parameters.Add("@AcsTimeCategoryGroupID", SqlDbType.Int).Value = AcsTimeCategoryGroupID;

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
