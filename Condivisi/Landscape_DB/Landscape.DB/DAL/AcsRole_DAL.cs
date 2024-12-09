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
    class AcsRole_DAL : DALBase
    {
        public AcsRole_DAL()
        {
        }

        public SqlDataReader AcsRoleGet(int AcsRoleID, string AcsRoleName, string AcsRoleDescription, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsRoleGet";
                oComm.Parameters.Add("@AcsRoleID", SqlDbType.Int).Value = AcsRoleID;
                oComm.Parameters.Add("@AcsRoleName", SqlDbType.VarChar).Value = AcsRoleName;
                oComm.Parameters.Add("@AcsRoleDescription", SqlDbType.VarChar).Value = AcsRoleDescription;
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

        public int AcsRoleUpd(AcsRole Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsRoleUpd";

            if (Item.AcsRoleID > 0)
                oComm.Parameters.Add("@AcsRoleID", SqlDbType.Int).Value = Item.AcsRoleID;

            oComm.Parameters.Add("@AcsRoleName", SqlDbType.VarChar).Value = Item.AcsRoleName;
            oComm.Parameters.Add("@AcsRoleDescription", SqlDbType.VarChar).Value = Item.AcsRoleDescription;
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

        public int AcsRoleDel(int AcsRoleID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsRoleDel";
            oComm.Parameters.Add("@AcsRoleID", SqlDbType.Int).Value = AcsRoleID;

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
