using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Role_DAL : DALBase
    {
        public Role_DAL()
        {
        }

        public SqlDataReader RoleGet(int RoleID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "RoleGet";
                oComm.Parameters.Add("@RoleID", SqlDbType.Int).Value = RoleID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader RoleGetByUserId(int UserId)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "RoleGetByUserId";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserId;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int RoleUpd(Role Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "RoleUpd";

            oComm.Parameters.Add("@RoleID", SqlDbType.Int).Value = Item.RoleID;
            oComm.Parameters.Add("@RoleName", SqlDbType.VarChar).Value = Item.RoleName;
            oComm.Parameters.Add("@RoleDescr", SqlDbType.VarChar).Value = Item.RoleDescr;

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

        public int RoleDel(int RoleID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "RoleDel";
            oComm.Parameters.Add("@RoleID", SqlDbType.Int).Value = RoleID;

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