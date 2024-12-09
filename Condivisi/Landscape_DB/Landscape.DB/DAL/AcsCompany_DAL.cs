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
    class AcsCompany_DAL : DALBase
    {
        public AcsCompany_DAL()
        {
        }

        public SqlDataReader AcsCompanyGet(int AcsCompanyID, string AcsCompanyName,string AcsCompanyDescription, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsCompanyGet";
                oComm.Parameters.Add("@AcsCompanyID", SqlDbType.Int).Value = AcsCompanyID;
                oComm.Parameters.Add("@AcsCompanyName", SqlDbType.VarChar).Value = AcsCompanyName;
                oComm.Parameters.Add("@AcsCompanyDescription", SqlDbType.VarChar).Value = AcsCompanyDescription;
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

        public int AcsCompanyUpd(AcsCompany Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsCompanyUpd";

            if (Item.AcsCompanyID > 0)
                oComm.Parameters.Add("@AcsCompanyID", SqlDbType.Int).Value = Item.AcsCompanyID;

            oComm.Parameters.Add("@AcsCompanyName", SqlDbType.VarChar).Value = Item.AcsCompanyName;
            oComm.Parameters.Add("@AcsCompanyDescription", SqlDbType.VarChar).Value = Item.AcsCompanyDescription;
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

        public int AcsCompanyDel(int AcsCompanyID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsCompanyDel";
            oComm.Parameters.Add("@AcsCompanyID", SqlDbType.Int).Value = AcsCompanyID;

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
