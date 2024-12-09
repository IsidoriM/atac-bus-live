using Landscape.DB.DML;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsArea_DAL : DALBase
    {
        public AcsArea_DAL()
        {
        }

        public SqlDataReader AcsAreaGet(int TenantID, int AcsAreaID, string AcsAreaName, int AcsLocationID, bool? AcsAreaIsOutside, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsAreaGet";
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;

                oComm.Parameters.Add("@AcsAreaID", SqlDbType.Int).Value = AcsAreaID;
                oComm.Parameters.Add("@AcsAreaName", SqlDbType.VarChar).Value = AcsAreaName;
                oComm.Parameters.Add("@AcsLocationID", SqlDbType.Int).Value = AcsLocationID;
                oComm.Parameters.Add("@AcsAreaIsOutside", SqlDbType.Bit).Value = AcsAreaIsOutside;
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

        public int AcsAreaUpd(AcsArea Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsAreaUpd";

            if (Item.AcsAreaID > 0)
                oComm.Parameters.Add("@AcsAreaID", SqlDbType.Int).Value = Item.AcsAreaID;

            //oComm.Parameters.Add("@AcsAreaID", SqlDbType.Int).Value = Item.AcsAreaID;
            oComm.Parameters.Add("@AcsAreaName", SqlDbType.VarChar).Value = Item.AcsAreaName;
            oComm.Parameters.Add("@AcsLocationID", SqlDbType.Int).Value = Item.AcsLocationID;
            oComm.Parameters.Add("@AcsAreaIsOutside", SqlDbType.Bit).Value = Item.AcsAreaIsOutside;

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

        public int AcsAreaDel(int AcsAreaID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsAreaDel";
            oComm.Parameters.Add("@AcsAreaID", SqlDbType.Int).Value = AcsAreaID;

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
