using Landscape.DB.DML;
using Landscape.DB.DML.AcsBadgeFilter;
using Landscape.DB.Utility;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsUserBadge_DAL : DALBase
    {
        public AcsUserBadge_DAL()
        {
        }

        public SqlDataReader AcsUserBadgeGet(int AcsUserBadgeID, int AcsUserID, int AcsBadgeID, string AcsUserBadgeDateStart,
            string AcsUserBadgeDateEnd, bool? AcsUserBadgeActive, bool? AcsUserBadgeOffline, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsUserBadgeGet";
                oComm.Parameters.Add("@AcsUserBadgeID", SqlDbType.Int).Value = AcsUserBadgeID;
                oComm.Parameters.Add("@AcsUserID", SqlDbType.Int).Value = AcsUserID;
                oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = AcsBadgeID;
                oComm.Parameters.Add("@AcsUserBadgeDateStart", SqlDbType.DateTime).Value = Util.StringToDate(AcsUserBadgeDateStart);
                oComm.Parameters.Add("@AcsUserBadgeDateEnd", SqlDbType.DateTime).Value = Util.StringToDate(AcsUserBadgeDateEnd);
                oComm.Parameters.Add("@AcsUserBadgeActive", SqlDbType.Bit).Value = AcsUserBadgeActive;
                oComm.Parameters.Add("@AcsUserBadgeOffline", SqlDbType.Bit).Value = AcsUserBadgeOffline;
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

        public SqlDataReader AcsUserBadgeAssignmentGet(int AcsUserBadgeID, int AcsUserID, int AcsBadgeID, string AcsUserName, string AcsUserLastName,
                                         string AcsUserFiscalCode,int AcsUserTenantID, string AcsBadgeCode, string AcsBadgeSN, string AcsBadgeCode2,int AcsBadgeTenantID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsUserBadgeAssignmentGet";
                oComm.Parameters.Add("@AcsUserBadgeID", SqlDbType.Int).Value = AcsUserBadgeID;
                oComm.Parameters.Add("@AcsUserID", SqlDbType.Int).Value = AcsUserID;
                oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = AcsBadgeID;
                oComm.Parameters.Add("@AcsUserName", SqlDbType.VarChar).Value = AcsUserName;
                oComm.Parameters.Add("@AcsUserLastName", SqlDbType.VarChar).Value = AcsUserLastName;
                oComm.Parameters.Add("@AcsUserFiscalCode", SqlDbType.VarChar).Value = AcsUserFiscalCode;
                oComm.Parameters.Add("@AcsUserTenantID", SqlDbType.Int).Value = AcsUserTenantID;
                oComm.Parameters.Add("@AcsBadgeCode", SqlDbType.VarChar).Value = AcsBadgeCode;
                oComm.Parameters.Add("@AcsBadgeCode2", SqlDbType.VarChar).Value = AcsBadgeCode2;
                oComm.Parameters.Add("@AcsBadgeSN", SqlDbType.VarChar).Value = AcsBadgeSN;
                oComm.Parameters.Add("@AcsBadgeTenantID", SqlDbType.Int).Value = AcsBadgeTenantID;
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


        public int AcsUserBadgeUpd(int UserID, AcsUserBadge Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsUserBadgeUpd";

            if (Item.AcsUserBadgeID > 0)
                oComm.Parameters.Add("@AcsUserBadgeID", SqlDbType.Int).Value = Item.AcsUserBadgeID;

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@AcsUserID", SqlDbType.Int).Value = Item.AcsUserID;
            oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = Item.AcsBadgeID;
            oComm.Parameters.Add("@AcsUserBadgeDateStart", SqlDbType.DateTime).Value = Util.StringToDateTime(Item.AcsUserBadgeDateStart);
            oComm.Parameters.Add("@AcsUserBadgeDateEnd", SqlDbType.DateTime).Value = Util.StringToDateTime(Item.AcsUserBadgeDateEnd);
            oComm.Parameters.Add("@AcsUserBadgeActive", SqlDbType.Bit).Value = Item.AcsUserBadgeActive;
            oComm.Parameters.Add("@AcsUserBadgeOffline", SqlDbType.Bit).Value = Item.AcsUserBadgeOffline;
            oComm.Parameters.Add("@AcsUserBadgeRevalHours", SqlDbType.Int).Value = Item.AcsUserBadgeRevalHours;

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

        public int AcsUserBadgeDel(int AcsUserBadgeID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsUserBadgeDel";
            oComm.Parameters.Add("@AcsUserBadgeID", SqlDbType.Int).Value = AcsUserBadgeID;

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

        public SqlDataReader AcsUserBadgeFilterGet(int userId, AcsUserBadgeFilter filter)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsUserBadgeFilterGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                oComm.Parameters.Add("@AcsUserID", SqlDbType.Int).Value = filter.AcsUserID != null ? (object)filter.AcsUserID : DBNull.Value;
                oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = filter.AcsBadgeID != null ? (object)filter.AcsBadgeID : DBNull.Value;

                oComm.Parameters.Add("@AcsUserName", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AcsUserName) ? (object)filter.AcsUserName : DBNull.Value;
                oComm.Parameters.Add("@AcsUserLastName", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AcsUserLastName) ? (object)filter.AcsUserLastName : DBNull.Value;
                oComm.Parameters.Add("@AcsUserFiscalCode", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AcsUserFiscalCode) ? (object)filter.AcsUserFiscalCode : DBNull.Value;

                oComm.Parameters.Add("@AcsBadgeCode", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AcsBadgeCode) ? (object)filter.AcsBadgeCode : DBNull.Value;
                oComm.Parameters.Add("@AcsBadgeSN", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AcsBadgeSN) ? (object)filter.AcsBadgeSN : DBNull.Value;

                oComm.Parameters.Add("@AcsCompanyName", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AcsCompanyName) ? (object)filter.AcsCompanyName : DBNull.Value;

                oComm.Parameters.Add("@AcsUserBadgeActive", SqlDbType.Bit).Value = filter.AcsUserBadgeActive != null ? (object)filter.AcsUserBadgeActive : DBNull.Value;

                oComm.Parameters.Add("@AcsUserBadgeDateStart", SqlDbType.DateTime).Value = !string.IsNullOrWhiteSpace(filter.AcsUserBadgeDateStart)
                        ? (object)(Util.StringToDate(filter.AcsUserBadgeDateStart) ?? (object)DBNull.Value) : DBNull.Value;

                oComm.Parameters.Add("@AcsUserBadgeDateEnd", SqlDbType.DateTime).Value = !string.IsNullOrWhiteSpace(filter.AcsUserBadgeDateEnd)
                        ? (object)(Util.StringToDate(filter.AcsUserBadgeDateEnd) ?? (object)DBNull.Value) : DBNull.Value;

                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = filter.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = filter.PageSize;

                oComm.Parameters.Add("@OrderByField", SqlDbType.VarChar, 50).Value = !string.IsNullOrEmpty(filter.OrderByField) ? (object)filter.OrderByField : "AcsUserBadgeID";
                oComm.Parameters.Add("@OrderByDir", SqlDbType.VarChar, 4).Value = !string.IsNullOrEmpty(filter.OrderByDir) ? (object)filter.OrderByDir.ToUpper() : "ASC";

                DataTable tvp = new DataTable();
                tvp.Columns.Add("Value", typeof(int));
                if (filter.TenantIDs != null)
                {
                    foreach (int id in filter.TenantIDs)
                    {
                        tvp.Rows.Add(id);
                    }
                }

                SqlParameter tvpParam = oComm.Parameters.Add("@TenantIDs", SqlDbType.Structured);
                tvpParam.TypeName = "dbo.Table_INT";
                tvpParam.Value = tvp;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

}
