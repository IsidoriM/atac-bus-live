using Landscape.DB.DML;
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


        public int AcsUserBadgeUpd(int TenantID, AcsUserBadge Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsUserBadgeUpd";

            if (Item.AcsUserBadgeID > 0)
                oComm.Parameters.Add("@AcsUserBadgeID", SqlDbType.Int).Value = Item.AcsUserBadgeID;

            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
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
    }

}
