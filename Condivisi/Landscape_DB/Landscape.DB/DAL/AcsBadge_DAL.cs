using Landscape.DB.DML;
using Landscape.DB.DML.AcsBadgeFilter;
using Landscape.DB.Utility;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsBadge_DAL : DALBase
    {
        public AcsBadge_DAL()
        {
        }

        public int AcsBadgeExists(int AcsBadgeID, string AcsBadgeCode, string AcsBadgeSN)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsBadgeExists";

            oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = AcsBadgeID;
            oComm.Parameters.Add("@AcsBadgeCode", SqlDbType.VarChar).Value = AcsBadgeCode;
            oComm.Parameters.Add("@AcsBadgeSN", SqlDbType.VarChar).Value = AcsBadgeSN;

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

        public SqlDataReader AcsBadgeGet(int UserID, int TenantID, int AcsBadgeID, string AcsBadgeCode, string AcsBadgeCode2, string AcsBadgeSN, int AcsBadgeTypeID, string AcsBadgeTypeName,int AcsBadgeClassificationID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsBadgeGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = AcsBadgeID;
                oComm.Parameters.Add("@AcsBadgeCode", SqlDbType.VarChar).Value = AcsBadgeCode;
                oComm.Parameters.Add("@AcsBadgeCode2", SqlDbType.VarChar).Value = AcsBadgeCode2;
                oComm.Parameters.Add("@AcsBadgeSN", SqlDbType.VarChar).Value = AcsBadgeSN;
                oComm.Parameters.Add("@AcsBadgeTypeID", SqlDbType.Int).Value = AcsBadgeTypeID;
                oComm.Parameters.Add("@AcsBadgeTypeName", SqlDbType.VarChar).Value = AcsBadgeTypeName;
                oComm.Parameters.Add("@AcsBadgeClassificationID", SqlDbType.Int).Value = AcsBadgeClassificationID;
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

        public int AcsBadgePendingUpdatesGet(int AcsBadgeID)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsBadgePendingUpdatesGet";

            oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = AcsBadgeID;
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

        public int AcsBadgePendingUpdatesUpd(int AcsBadgeID, bool PendingUpdates)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsBadgePendingUpdatesUpd";

            oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = AcsBadgeID;
            oComm.Parameters.Add("@PendingUpdates", SqlDbType.Bit).Value = PendingUpdates;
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

        public int AcsBadgeUpd(int UserID, AcsBadge Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsBadgeUpd";

            if (Item.AcsBadgeID > 0)
                oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = Item.AcsBadgeID;

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@AcsBadgeTenantID", SqlDbType.Int).Value = Item.AcsBadgeTenantID;
            oComm.Parameters.Add("@AcsBadgeCode", SqlDbType.VarChar).Value = Item.AcsBadgeCode;
            oComm.Parameters.Add("@AcsBadgeCode2", SqlDbType.VarChar).Value = Item.AcsBadgeCode2;
            oComm.Parameters.Add("@AcsBadgeSN", SqlDbType.VarChar).Value = Item.AcsBadgeSN;
            oComm.Parameters.Add("@AcsBadgeTypeID", SqlDbType.Int).Value = Item.AcsBadgeTypeID;
            if(Item.AcsBadgeClassificationID>0)
            oComm.Parameters.Add("@AcsBadgeClassificationID", SqlDbType.Int).Value = Item.AcsBadgeClassificationID;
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

        public int AcsBadgeDel(int UserID, int AcsBadgeID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsBadgeDel";
            oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = AcsBadgeID;
            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;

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

        public SqlDataReader AcsBadgeFilterGet(int userId, AcsBadgeFilter filter)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsBadgeFilterGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = filter.AcsBadgeID;
                oComm.Parameters.Add("@AcsBadgeCode", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AcsBadgeCode) ? (object)filter.AcsBadgeCode : DBNull.Value;
                oComm.Parameters.Add("@AcsBadgeSN", SqlDbType.VarChar, 255).Value = !string.IsNullOrEmpty(filter.AcsBadgeSN) ? (object)filter.AcsBadgeSN : DBNull.Value;
                oComm.Parameters.Add("@AcsBadgeAssigned", SqlDbType.Bit).Value = filter.AcsBadgeAssigned != null ? (object)filter.AcsBadgeAssigned : DBNull.Value;
                oComm.Parameters.Add("@AcsUserBadgeActive", SqlDbType.Bit).Value = filter.AcsUserBadgeActive != null ? (object)filter.AcsUserBadgeActive : DBNull.Value;

                oComm.Parameters.Add("@AcsUserBadgeDateStart", SqlDbType.DateTime).Value = !string.IsNullOrWhiteSpace(filter.AcsUserBadgeDateStart)
                       ? (object)(Util.StringToDate(filter.AcsUserBadgeDateStart) ?? (object)DBNull.Value) : DBNull.Value;

                oComm.Parameters.Add("@AcsUserBadgeDateEnd", SqlDbType.DateTime).Value = !string.IsNullOrWhiteSpace(filter.AcsUserBadgeDateEnd)
                        ? (object)(Util.StringToDate(filter.AcsUserBadgeDateEnd) ?? (object)DBNull.Value) : DBNull.Value;

                oComm.Parameters.Add("@AcsUserBadgeRevalHours", SqlDbType.Int).Value = filter.AcsUserBadgeRevalHours.HasValue ? (object)filter.AcsUserBadgeRevalHours.Value : DBNull.Value;
                oComm.Parameters.Add("@AcsUserBadgeRevalStartHours", SqlDbType.Int).Value = filter.AcsUserBadgeRevalStartHours.HasValue ? (object)filter.AcsUserBadgeRevalStartHours.Value : DBNull.Value;
                oComm.Parameters.Add("@AcsUserBadgeRevalEndHours", SqlDbType.Int).Value = filter.AcsUserBadgeRevalEndHours.HasValue ? (object)filter.AcsUserBadgeRevalEndHours.Value : DBNull.Value;


                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = filter.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = filter.PageSize;

                oComm.Parameters.Add("@OrderByField", SqlDbType.VarChar, 50).Value = !string.IsNullOrEmpty(filter.OrderByField) ? (object)filter.OrderByField : "AcsBadgeCode";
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
                SqlParameter tvpParam = oComm.Parameters.Add("@BadgeTenantIDs", SqlDbType.Structured);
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
