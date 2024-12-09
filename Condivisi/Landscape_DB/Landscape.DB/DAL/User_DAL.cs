using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class User_DAL : DALBase
    {
        public User_DAL()
        {
        }

        public SqlDataReader UserGet(int CurrentUserID, int UserID, int UserRoleID, int TenantID, String AspNetUserID, int PageNumber, int PageSize, String Username, String UserGivenName, String UserSurname, string TelegramID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "UserGet";

                oComm.Parameters.Add("@CurrentUserID", SqlDbType.Int).Value = CurrentUserID;
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@UserRoleID", SqlDbType.Int).Value = UserRoleID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@Username", SqlDbType.VarChar).Value = Username;
                oComm.Parameters.Add("@AspNetUserID", SqlDbType.VarChar).Value = AspNetUserID;
                oComm.Parameters.Add("@UserGivenName", SqlDbType.VarChar).Value = UserGivenName;
                oComm.Parameters.Add("@UserSurname", SqlDbType.VarChar).Value = UserSurname;
                oComm.Parameters.Add("@TelegramID", SqlDbType.VarChar).Value = TelegramID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int UserUpd(User Item, ref bool PwdChangeRequiredEnabled)
        {
            DataRow row;
            SqlCommand oComm = null;
            var table = new DataTable();
            table.Columns.Add("Value", typeof(int));

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "UserUpd";

            if (Item.UserID > 0)
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = Item.UserID;

            oComm.Parameters.Add("@UserName", SqlDbType.VarChar).Value = Item.UserName;
            oComm.Parameters.Add("@UserGivenName", SqlDbType.VarChar).Value = Item.UserGivenName;
            oComm.Parameters.Add("@UserSurname", SqlDbType.VarChar).Value = Item.UserSurname;
            oComm.Parameters.Add("@UserRoleName", SqlDbType.VarChar).Value = Item.UserRoleName;
            oComm.Parameters.Add("@UserAspNetID", SqlDbType.NVarChar).Value = Item.UserAspNetID;
            oComm.Parameters.Add("@UserRoleID", SqlDbType.Int).Value = Item.UserRoleID;

            oComm.Parameters.Add("@UserEmail", SqlDbType.VarChar).Value = Item.UserEmail;
            oComm.Parameters.Add("@UserEmail2", SqlDbType.VarChar).Value = Item.UserEmail2;
            oComm.Parameters.Add("@UserPhone", SqlDbType.VarChar).Value = Item.UserPhone;
            oComm.Parameters.Add("@UserPhone2", SqlDbType.VarChar).Value = Item.UserPhone2;
            oComm.Parameters.Add("@UserCompany", SqlDbType.VarChar).Value = Item.UserCompany;
            oComm.Parameters.Add("@UserFiscalCode", SqlDbType.VarChar).Value = Item.UserFiscalCode;
            oComm.Parameters.Add("@UserNotes", SqlDbType.VarChar).Value = Item.UserNotes;
            oComm.Parameters.Add("@UserNotifyEmail", SqlDbType.VarChar).Value = Item.UserNotifyEmail;
            oComm.Parameters.Add("@UserNotifySms", SqlDbType.VarChar).Value = Item.UserNotifySms;
            oComm.Parameters.Add("@UserNotifyEmailOn", SqlDbType.Bit).Value = Item.UserNotifyEmailOn;
            oComm.Parameters.Add("@UserNotifySmsOn", SqlDbType.Bit).Value = Item.UserNotifySmsOn;
            oComm.Parameters.Add("@UserMaskPrivacy", SqlDbType.Bit).Value = Item.UserMaskPrivacy;
            oComm.Parameters.Add("@UserPwdChangeRequired", SqlDbType.Bit).Value = Item.UserPwdChangeRequired;
            oComm.Parameters.Add("@UserAuthType", SqlDbType.VarChar).Value = Item.AuthType;
            oComm.Parameters.Add("@UserExpireDate", SqlDbType.VarChar).Value = Item.UserExpireDate;
            oComm.Parameters.Add("@UserNotifyTelegram", SqlDbType.VarChar).Value = Item.UserNotifyTelegram;
            oComm.Parameters.Add("@UserNotifyTelegramOn", SqlDbType.Bit).Value = Item.UserNotifyTelegramOn;
            oComm.Parameters.Add("@UserVirtualReception", SqlDbType.Bit).Value = Item.UserVirtualReception;

            if (Item.UserTenantID > 0)
                oComm.Parameters.Add("@UserTenantID", SqlDbType.Int).Value = Item.UserTenantID;

            foreach (int t in Item.AcsBadgeClassificationUpd)
            {
                row = table.NewRow();
                row["Value"] = t;
                table.Rows.Add(row);
            }

            var parameter = oComm.CreateParameter();
            parameter.TypeName = "Table_INT";
            parameter.Value = table;
            parameter.ParameterName = "@AcsBadgeClassificationUpd";
            oComm.Parameters.Add(parameter);

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            SqlParameter oParamOutput1 = new SqlParameter("@PwdChangeRequiredEnabled", SqlDbType.Bit);
            oParamOutput1.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput1);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                PwdChangeRequiredEnabled = bool.Parse(oParamOutput1.Value.ToString());
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int UserDel(int UserID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "UserDel";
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

        public int UserPasswordChanged(String UserAspNetID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "UserPasswordChanged";
            oComm.Parameters.Add("@UserAspNetID", SqlDbType.VarChar).Value = UserAspNetID;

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
