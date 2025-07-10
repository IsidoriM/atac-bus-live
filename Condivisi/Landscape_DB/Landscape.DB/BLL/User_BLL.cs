using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;
using System.Linq;

namespace Landscape.DB.BLL
{
    public class User_BLL : BLLBase
    {
        private User_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public User_BLL()
        {
            ItemDAL = new User_DAL();
        }

        public List<User> UserGet(int CurrentUserID, int UserID, int UserRoleID, String AspNetUserID, int PageNumber, int PageSize, String Username, String UserGivenName, String UserSurname, string TelegramID = null)
        {
            User _Item = default(User);
            List<User> Lista = new List<User>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.UserGet(CurrentUserID, UserID, UserRoleID, AspNetUserID, PageNumber, PageSize, Username, UserGivenName, UserSurname, TelegramID);
                while (oReader.Read())
                {
                    _Item = new User();
                    _Item = PopulateFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public int UserUpd(int CurrentUserID, User Item, ref bool PwdChangeRequiredEnabled)
        {
            int result;
            Tenant_BLL tenant_bll = new Tenant_BLL();

            //RDD assegna tutti i tenant al ruolo SuperAdmin (alias Admin)
            if (Item.UserRoleID == 1)
            {
                var ts = tenant_bll.TenantGet(0, 0, null, 0, 0);
                var tid = ts.Select(x => x.TenantID.Value).ToArray();
                Item.TenantsUpd = tid;
            }

            result = ItemDAL.UserUpd(Item, ref PwdChangeRequiredEnabled);

            tenant_bll.UserTenantUpd(CurrentUserID, result, Item.TenantsUpd);
            tenant_bll.CloseConnection();

            return result;
        }

        public int UserDel(int UserID)
        {
            return ItemDAL.UserDel(UserID);
        }

        public int UserPasswordChanged(String UserAspNetID)
        {
            return ItemDAL.UserPasswordChanged(UserAspNetID);
        }

        User PopulateFromReader(SqlDataReader dr)
        {
            User Item = new User();
            Item.UserID = Util.NullNumberToZero(dr["UserID"]);
            Item.UserName = Util.NullStringToEmpty(dr["UserName"]);
            Item.UserGivenName = Util.NullStringToEmpty(dr["UserGivenName"]);
            Item.UserSurname = Util.NullStringToEmpty(dr["UserSurname"]);
            Item.UserRoleID = Util.NullNumberToZero(dr["UserRoleID"]);
            Item.UserRoleName = Util.NullStringToEmpty(dr["RoleName"]);
            Item.UserAspNetID = Util.NullStringToEmpty(dr["UserAspNetID"]);
            Item.UserEmail = Util.NullStringToEmpty(dr["UserEmail"]);
            Item.UserEmail2 = Util.NullStringToEmpty(dr["UserEmail2"]);
            Item.UserPhone = Util.NullStringToEmpty(dr["UserPhone"]);
            Item.UserPhone2 = Util.NullStringToEmpty(dr["UserPhone2"]);
            Item.UserCompany = Util.NullStringToEmpty(dr["UserCompany"]);
            Item.UserFiscalCode = Util.NullStringToEmpty(dr["UserFiscalCode"]);
            Item.UserNotes = Util.NullStringToEmpty(dr["UserNotes"]);

            Item.UserNotifyEmail = Util.NullStringToEmpty(dr["UserNotifyEmail"]);
            Item.UserNotifySms = Util.NullStringToEmpty(dr["UserNotifySms"]);

            Item.UserNotifyEmailOn = Util.NullBooleanToFalse(dr["UserNotifyEmailOn"]);
            Item.UserNotifySmsOn = Util.NullBooleanToFalse(dr["UserNotifySmsOn"]);
            Item.UserNotifyTelegram = Util.NullStringToEmpty(dr["UserNotifyTelegram"]);
            Item.UserNotifyTelegramOn = Util.NullBooleanToFalse(dr["UserNotifyTelegramOn"]);
            Item.UserMaskPrivacy = Util.NullBooleanToFalse(dr["UserMaskPrivacy"]);
            Item.UserPwdChangeRequired = Util.NullBooleanToFalse(dr["UserPwdChangeRequired"]);
            Item.UserVirtualReception = Util.NullBooleanToFalse(dr["UserVirtualReception"]);
            Item.UserTenantID = Util.NullNumberToZero(dr["UserTenantID"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.Tenants = Util.NullStringToEmpty(dr["Tenants"]);
            Item.AuthType = Util.NullStringToEmpty(dr["UserAuthType"]);
            Item.UserExpireDate = Util.NullDateTimeToDBNull(dr["UserExpireDate"]);

            return Item;
        }
    }
}
