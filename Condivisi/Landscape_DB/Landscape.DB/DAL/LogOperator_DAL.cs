using Landscape.DB.DML;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class LogOperator_DAL : DALBase
    {
        public LogOperator_DAL()
        {
        }

        //public SqlDataReader AcsBadgeGet(int TenantID, int AcsBadgeID, string AcsBadgeCode, string AcsBadgeSN, int AcsBadgeTypeID, string AcsBadgeTypeName, int PageNumber, int PageSize)
        //{
        //    SqlCommand oComm = null;
        //    SqlDataReader oReader = null;
        //    try
        //    {
        //        oComm = new SqlCommand();
        //        oComm.Connection = DAL_Conn;
        //        oComm.CommandType = System.Data.CommandType.StoredProcedure;
        //        oComm.CommandText = "AcsBadgeGet";
        //        oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
        //        oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = AcsBadgeID;
        //        oComm.Parameters.Add("@AcsBadgeCode", SqlDbType.VarChar).Value = AcsBadgeCode;
        //        oComm.Parameters.Add("@AcsBadgeSN", SqlDbType.VarChar).Value = AcsBadgeSN;
        //        oComm.Parameters.Add("@AcsBadgeTypeID", SqlDbType.Int).Value = AcsBadgeTypeID;
        //        oComm.Parameters.Add("@AcsBadgeTypeName", SqlDbType.VarChar).Value = AcsBadgeTypeName;
        //        oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
        //        oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;

        //        oReader = oComm.ExecuteReader();
        //        return oReader;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public SqlDataReader LogOperatorGet(int UserID,
                                        int TenantID,
                                        LogOperatorGetParam Params)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "LogOperatorGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@Operation", SqlDbType.VarChar).Value = Params.OperationID;
                oComm.Parameters.Add("@LogUserID", SqlDbType.Int).Value = Params.UserID;
                oComm.Parameters.Add("@LogRoleID", SqlDbType.Int).Value = Params.RoleID;
                oComm.Parameters.Add("@Entity", SqlDbType.VarChar).Value = Params.EntityID;
                oComm.Parameters.Add("@DateFrom", SqlDbType.DateTime).Value = Params.DateFrom;
                oComm.Parameters.Add("@DateTo", SqlDbType.DateTime).Value = Params.DateTo;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = Params.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = Params.PageSize;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public SqlDataReader LogOperatorTenantGet(int UserID,
                                        int TenantID,
                                        LogOperatorGetParam Params)
        {
            DataRow row;
            var table = new DataTable();
            table.Columns.Add("Value", typeof(int));

            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "LogOperatorTenantGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@Operation", SqlDbType.VarChar).Value = Params.OperationID;
                oComm.Parameters.Add("@LogUserID", SqlDbType.Int).Value = Params.UserID;
                oComm.Parameters.Add("@LogRoleID", SqlDbType.Int).Value = Params.RoleID;
                oComm.Parameters.Add("@Entity", SqlDbType.VarChar).Value = Params.EntityID;
                oComm.Parameters.Add("@DateFrom", SqlDbType.DateTime).Value = Params.DateFrom;
                oComm.Parameters.Add("@DateTo", SqlDbType.DateTime).Value = Params.DateTo;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = Params.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = Params.PageSize;

                if (Params.Tenants != null) {
                    foreach (int t in Params.Tenants)
                    {
                        row = table.NewRow();
                        row["Value"] = t;
                        table.Rows.Add(row);
                    }
                }
                var parameter = oComm.CreateParameter();
                parameter.TypeName = "Table_INT";
                parameter.Value = table;
                parameter.ParameterName = "@Tenants";
                oComm.Parameters.Add(parameter);


                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int LogOperatorUpd(LogOperator Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "LogOperatorUpd";

            if (Item.LogOperatorID > 0)
                oComm.Parameters.Add("@LogOperatorID", SqlDbType.Int).Value = Item.LogOperatorID;

            oComm.Parameters.Add("@LogOperatorOperation", SqlDbType.VarChar).Value = Item.LogOperatorOperation;
            oComm.Parameters.Add("@LogOperatorEntity", SqlDbType.VarChar).Value = Item.LogOperatorEntity;
            oComm.Parameters.Add("@LogOperatorEntityID", SqlDbType.VarChar).Value = Item.LogOperatorEntityID;
            oComm.Parameters.Add("@LogOperatorEntityName", SqlDbType.VarChar).Value = Item.LogOperatorEntityName;
            oComm.Parameters.Add("@LogOperatorEntityOld", SqlDbType.VarChar).Value = Item.LogOperatorEntityOld;
            oComm.Parameters.Add("@LogOperatorEntityNew", SqlDbType.VarChar).Value = Item.LogOperatorEntityNew;
            oComm.Parameters.Add("@LogOperatorUserID", SqlDbType.Int).Value = Item.LogOperatorUserID;
            oComm.Parameters.Add("@LogOperatorRoleID", SqlDbType.Int).Value = Item.LogOperatorRoleID;
            oComm.Parameters.Add("@LogOperatorTenantID", SqlDbType.Int).Value = Item.LogOperatorTenantID;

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
