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
    class AcsUserBadgeDelivery_DAL : DALBase
    {
        public AcsUserBadgeDelivery_DAL()
        {
        }

        public SqlDataReader AcsUserBadgeDeliveryGet(int TenantID, int AcsUserBadgeDeliveryID, int AcsBadgeID, string AcsBadgeCode, string AcsUserName, 
            int AcsUserID, string AcsUserLastName,string AcsUserEmail, string AcsDeliveryToken, DateTime? DateFrom,DateTime? DateTo, DateTime? DateToExpired, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsUserBadgeDeliveryGet";
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@AcsUserBadgeDeliveryID", SqlDbType.Int).Value = AcsUserBadgeDeliveryID;
                oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = AcsBadgeID;
                oComm.Parameters.Add("@AcsBadgeCode", SqlDbType.VarChar).Value = AcsBadgeCode;
                oComm.Parameters.Add("@AcsUserID", SqlDbType.Int).Value = AcsUserID;
                oComm.Parameters.Add("@AcsUserName", SqlDbType.VarChar).Value = AcsUserName;
            
                oComm.Parameters.Add("@AcsUserLastName", SqlDbType.VarChar).Value = AcsUserLastName;
                oComm.Parameters.Add("@AcsUserEmail", SqlDbType.VarChar).Value = AcsUserEmail;

                oComm.Parameters.Add("@AcsDeliveryToken", SqlDbType.VarChar).Value = AcsDeliveryToken;
                if (DateFrom != null)
                    oComm.Parameters.Add("@DateFrom", SqlDbType.DateTime).Value = DateFrom;
                
                if (DateTo != null)
                    oComm.Parameters.Add("@DateTo", SqlDbType.DateTime).Value = DateTo;
                if (DateToExpired != null)
                    oComm.Parameters.Add("@DateExpired", SqlDbType.DateTime).Value = DateToExpired;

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


        public SqlDataReader AcsUserBadgeMobileGet( string AcsUserEmail, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsUserBadgeMobileGet";
              
                oComm.Parameters.Add("@AcsUserEmail", SqlDbType.VarChar).Value = AcsUserEmail;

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



        public int AcsUserBadgeDeliveryUpd(int TenantID, AcsUserBadgeDelivery Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsUserBadgeDeliveryUpd";

            if (Item.AcsUserBadgeDeliveryID > 0)
                oComm.Parameters.Add("@AcsUserBadgeDeliveryID", SqlDbType.Int).Value = Item.AcsUserBadgeDeliveryID;
            oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = Item.AcsBadgeID;
            //oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@AcsBadgeCode", SqlDbType.VarChar).Value = Item.AcsBadgeCode;
            oComm.Parameters.Add("@AcsUserID", SqlDbType.Int).Value = Item.AcsUserID;
            oComm.Parameters.Add("@AcsUserName", SqlDbType.VarChar).Value = Item.AcsUserName;
            oComm.Parameters.Add("@AcsUserLastName", SqlDbType.VarChar).Value = Item.AcsUserLastName;
            oComm.Parameters.Add("@AcsUserEmail", SqlDbType.VarChar).Value = Item.AcsUserEmail;
            oComm.Parameters.Add("@AcsUserDeviceMobileInfo", SqlDbType.VarChar).Value = Item.AcsUserDeviceMobileInfo;
            if (Item.AcsDeliveryTokenUsedDate != null) oComm.Parameters.Add("@AcsDeliveryTokenUsedDate", SqlDbType.DateTime).Value = Item.AcsDeliveryTokenUsedDate;
            if (Item.AcsDeliveryDate!=null) oComm.Parameters.Add("@AcsDeliveryDate", SqlDbType.DateTime).Value = Item.AcsDeliveryDate;
            if (Item.AcsDeliveryTokenExpiredDate != null) oComm.Parameters.Add("@AcsDeliveryTokenExpiredDate", SqlDbType.DateTime).Value = Item.AcsDeliveryTokenExpiredDate;
            oComm.Parameters.Add("@AcsDeliveryToken", SqlDbType.VarChar).Value = Item.AcsDeliveryToken;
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

        public int AcsUserBadgeDeliveryDel(int TenantID, int AcsUserBadgeDeliveryID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsUserBadgeDeliveryDel";
            oComm.Parameters.Add("@AcsUserBadgeDeliveryID", SqlDbType.Int).Value = AcsUserBadgeDeliveryID;
            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;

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
