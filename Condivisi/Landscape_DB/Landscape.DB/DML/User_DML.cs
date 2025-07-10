using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Landscape.DB.DML
{
    public class User
    {
        #region attributes
        int     _UserID;
        int     _UserRoleID;
        String  _UserName;
        String  _UserRoleName;
        String  _UserGivenName;
        String  _UserSurname;
        String  _UserAspNetID;
        int     _UserTenantID;

        String  _UserEmail;
        String  _UserEmail2;
        String  _UserPhone;
        String  _UserPhone2;
        String  _UserCompany;
        String  _UserNotes;
        String  _UserFiscalCode;
        String  _UserNotifyEmail;
        String  _UserNotifySms;
        String _UserNotifyTelegram;
        bool    _UserMaskPrivacy;
        bool    _UserPwdChangeRequired;
        bool    _UserNotifyEmailOn;
        bool    _UserNotifySmsOn;
        bool    _UserNotifyTelegramOn;
        bool    _UserVirtualReception;
        int     _TotalPages;
        int     _TotalCount;
        String  _Tenants;
        String _AuthType;
        DateTime? _UserExpireDate;

        int[]   _TenantsUpd;
        int[]   _AcsBadgeClassificationUpd;

        int     _CurrUserID;
        int     _CurrRoleID;
        int     _CurrTenantID;
        #endregion

        #region properties
        [Key]
        [JsonAlias("Utente ID")]
        public int UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }
        [JsonAlias("Ruolo ID")]
        public int UserRoleID
        {
            get { return _UserRoleID; }
            set { _UserRoleID = value; }
        }
        [JsonAlias("Username")]
        public String UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }
        [JsonAlias("Utente cognome")]
        public String UserSurname
        {
            get { return _UserSurname; }
            set { _UserSurname = value; }
        }
        [JsonAlias("Utente nome")]
        public String UserGivenName
        {
            get { return _UserGivenName; }
            set { _UserGivenName = value; }
        }
        [JsonAlias("Ruolo nome")]
        public String UserRoleName
        {
            get { return _UserRoleName; }
            set { _UserRoleName = value; }
        }
        public String UserAspNetID
        {
            get { return _UserAspNetID; }
            set { _UserAspNetID = value; }
        }

        public int UserTenantID
        {
            get { return _UserTenantID; }
            set { _UserTenantID = value; }
        }

        public String UserEmail
        {
            get { return _UserEmail; }
            set { _UserEmail = value; }
        }
        public String UserEmail2
        {
            get { return _UserEmail2; }
            set { _UserEmail2 = value; }
        }
        public String UserPhone
        {
            get { return _UserPhone; }
            set { _UserPhone = value; }
        }
        public String UserPhone2
        {
            get { return _UserPhone2; }
            set { _UserPhone2 = value; }
        }
        public String UserCompany
        {
            get { return _UserCompany; }
            set { _UserCompany = value; }
        }
        public String UserFiscalCode
        {
            get { return _UserFiscalCode; }
            set { _UserFiscalCode = value; }
        }
        public String UserNotes
        {
            get { return _UserNotes; }
            set { _UserNotes = value; }
        }
        public String UserNotifyEmail
        {
            get { return _UserNotifyEmail; }
            set { _UserNotifyEmail = value; }
        }
        public String UserNotifySms
        {
            get { return _UserNotifySms; }
            set { _UserNotifySms = value; }
        }
        public String UserNotifyTelegram
        {
            get { return _UserNotifyTelegram; }
            set { _UserNotifyTelegram = value; }
        }
        public bool UserMaskPrivacy
        {
            get { return _UserMaskPrivacy; }
            set { _UserMaskPrivacy = value; }
        }
        public bool UserPwdChangeRequired
        {
            get { return _UserPwdChangeRequired; }
            set { _UserPwdChangeRequired = value; }
        }
        public bool UserNotifyEmailOn
        {
            get { return _UserNotifyEmailOn; }
            set { _UserNotifyEmailOn = value; }
        }
        public bool UserNotifySmsOn
        {
            get { return _UserNotifySmsOn; }
            set { _UserNotifySmsOn = value; }
        }
        public bool UserNotifyTelegramOn
        {
            get { return _UserNotifyTelegramOn; }
            set { _UserNotifyTelegramOn = value; }
        }
        public bool UserVirtualReception
        {
            get { return _UserVirtualReception; }
            set { _UserVirtualReception = value; }
        }
        public int[] TenantsUpd
        {
            get { return _TenantsUpd; }
            set { _TenantsUpd = value; }
        }
        public int[] AcsBadgeClassificationUpd
        {
            get { return _AcsBadgeClassificationUpd; }
            set { _AcsBadgeClassificationUpd = value; }
        }
        public int TotalPages
        {
            get { return _TotalPages; }
            set { _TotalPages = value; }
        }
        public int TotalCount
        {
            get { return _TotalCount; }
            set { _TotalCount = value; }
        }
        public String Tenants
        {
            get { return _Tenants; }
            set { _Tenants = value; }
        }
        public String AuthType
        {
            get { return _AuthType; }
            set { _AuthType = value; }
        }
        public DateTime ? UserExpireDate
        {
            get { return _UserExpireDate; }
            set { _UserExpireDate = value; }
        }
        // Dati dell'utente attualmente loggato ////////
        public int CurrUserID
        {
            get { return _CurrUserID; }
            set { _CurrUserID = value; }
        }
        public int CurrRoleID
        {
            get { return _CurrRoleID; }
            set { _CurrRoleID = value; }
        }
        public int CurrTenantID
        {
            get { return _CurrTenantID; }
            set { _CurrTenantID = value; }
        }/////////////////////////////////////////////
        #endregion
    }
}
