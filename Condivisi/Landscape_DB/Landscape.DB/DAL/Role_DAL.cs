using Landscape.DB.DML;
using System;
using System.Data;
using System.Data.SqlClient;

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

        public SqlDataReader RoleGetTags()
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "RoleGetTags";
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader RoleGrantGet(int pageNumber, int pageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AuthRoleGrantsGetFiltered";
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = pageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader AuthUserFunctionsGet(int userId, int authEntityTypeId)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AuthUserFunctionsGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                oComm.Parameters.Add("@AuthEntityTypeID", SqlDbType.Int).Value = authEntityTypeId;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal int RoleUpd(AuthGrantRoleUpdt item)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            try
            {
                var table = new DataTable();
                table.Columns.Add("AuthTagID", typeof(int));
                foreach (var id in item.AuthTagIDs)
                    table.Rows.Add(id);

                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "dbo.RoleUpd";

                if (!string.IsNullOrEmpty(item.RoleName))
                    oComm.Parameters.AddWithValue("@RoleName", item.RoleName);
                else
                    oComm.Parameters.AddWithValue("@RoleName", DBNull.Value);

                if (item.RoleID.HasValue)
                    oComm.Parameters.AddWithValue("@RoleID", item.RoleID);
                else
                    oComm.Parameters.AddWithValue("@RoleID", DBNull.Value);

                oComm.Parameters.AddWithValue("@AuthTagIDs", table).SqlDbType = SqlDbType.Structured;

                SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
                oParamOutput.Direction = ParameterDirection.Output;
                oComm.Parameters.Add(oParamOutput);

                oComm.Transaction = DAL_Tran;

                oComm.ExecuteNonQuery();
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception)
            {

                throw;
            }
        }

        internal SqlDataReader AdRolesGet()
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AdRolesGet";
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal SqlDataReader AdRoleTenantsGet(int adRoleId)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AdRoleTenantsGet";
                oComm.Parameters.Add("@AdRoleId", SqlDbType.Int).Value = adRoleId;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader AuthFunctionsByRoleGet(int roleId)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.Text;
                oComm.CommandText = @"SELECT DISTINCT 
                                        f.AuthFunctionName,
                                        e.AuthEntityName
                                      FROM AuthFunction f
                                      INNER JOIN AuthEntity e ON f.AuthEntityId = e.AuthEntityID
                                      INNER JOIN AuthGrantTag gt ON gt.AuthFunctionID = f.AuthFunctionID
                                      INNER JOIN AuthGrantRole gr ON gr.AuthTagID = gt.AuthTagID
                                      WHERE f.AuthFunctionTypeID = 1 AND gr.RoleID = @RoleID
                                      ORDER BY f.AuthFunctionName";

                oComm.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleId;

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