using System;
using System.ComponentModel.DataAnnotations;

namespace Landscape.DB.DML
{
    public class AcsUser
    {
        #region attributes
        int _AcsUserID;
        string _AcsUserName;
        string _AcsUserLastName;
        string _AcsUserFullName;
        string _AcsUserBirthDate;
        string _AcsUserBirthPlace;
        string _AcsUserFiscalCode;
        string _AcsUserDocumentNumber;
        string _AcsUserNote;
        string _AcsUserEmail;
        string _AcsUserPhone;
        string _AcsUserIdentCode;
        string _AcsUserStartWorkDate;
        string _AcsUserEndWorkDate;
        int _AcsUserCompanyID;
        string _AcsUserCompanyName;
        int _AcsUserRoleID;
        string _AcsUserRoleName;
        int _AcsUserTenantID;

        int _GenderID;
        int _AcsUserTypeID;
        string _AcsUserTypeName;
        string _AcsUserOperUnit;

        string _TenantName;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        [Key]
        [JsonAlias("Persona ID")]
        public int AcsUserID
        {
            get { return _AcsUserID; }
            set { _AcsUserID = value; }
        }
        [JsonAlias("Persona nome")]
        public string AcsUserName
        {
            get { return _AcsUserName; }
            set { _AcsUserName = value; }
        }
        [JsonAlias("Persona cognome")]
        public string AcsUserLastName
        {
            get { return _AcsUserLastName; }
            set { _AcsUserLastName = value; }
        }
        public string AcsUserFullName
        {
            get { return _AcsUserFullName; }
            set { _AcsUserFullName = value; }
        }
        public string AcsUserBirthDate
        {
            get { return _AcsUserBirthDate; }
            set { _AcsUserBirthDate = value; }
        }
        public string AcsUserBirthPlace
        {
            get { return _AcsUserBirthPlace; }
            set { _AcsUserBirthPlace = value; }
        }
        [JsonAlias("Persona codice fiscale")]
        public string AcsUserFiscalCode
        {
            get { return _AcsUserFiscalCode; }
            set { _AcsUserFiscalCode = value; }
        }
        [JsonAlias("Persona documento")]
        public string AcsUserDocumentNumber
        {
            get { return _AcsUserDocumentNumber; }
            set { _AcsUserDocumentNumber = value; }
        }
        [JsonAlias("Persona note")]
        public string AcsUserNote
        {
            get { return _AcsUserNote; }
            set { _AcsUserNote = value; }
        }
        [JsonAlias("Persona email")]
        public string AcsUserEmail
        {
            get { return _AcsUserEmail; }
            set { _AcsUserEmail = value; }
        }
        [JsonAlias("Persona telefono")]
        public string AcsUserPhone
        {
            get { return _AcsUserPhone; }
            set { _AcsUserPhone = value; }
        }
        [JsonAlias("Area ID")]
        public int AcsUserTenantID
        {
            get { return _AcsUserTenantID; }
            set { _AcsUserTenantID = value; }
        }
        [JsonAlias("Persona matricola")]
        public string AcsUserIdentCode
        {
            get { return _AcsUserIdentCode; }
            set { _AcsUserIdentCode = value; }
        }
        public string AcsUserStartWorkDate
        {
            get { return _AcsUserStartWorkDate; }
            set { _AcsUserStartWorkDate = value; }
        }
        public string AcsUserEndWorkDate
        {
            get { return _AcsUserEndWorkDate; }
            set { _AcsUserEndWorkDate = value; }
        }
        [JsonAlias("Azienda ID")]
        public int AcsUserCompanyID
        {
            get { return _AcsUserCompanyID; }
            set { _AcsUserCompanyID = value; }
        }
        [JsonAlias("Azienda nome")]
        public string AcsUserCompanyName
        {
            get { return _AcsUserCompanyName; }
            set { _AcsUserCompanyName = value; }
        }
        [JsonAlias("Ruolo ID")]
        public int AcsUserRoleID
        {
            get { return _AcsUserRoleID; }
            set { _AcsUserRoleID = value; }
        }
        [JsonAlias("Ruolo nome")]
        public string AcsUserRoleName
        {
            get { return _AcsUserRoleName; }
            set { _AcsUserRoleName = value; }
        }
        public int GenderID
        {
            get { return _GenderID; }
            set { _GenderID = value; }
        }
        [JsonAlias("Tipo utente ID")]
        public int AcsUserTypeID
        {
            get { return _AcsUserTypeID; }
            set { _AcsUserTypeID = value; }
        }
        [JsonAlias("Tipo utente nome")]
        public string AcsUserTypeName
        {
            get { return _AcsUserTypeName; }
            set { _AcsUserTypeName = value; }
        }
        [JsonAlias("Persona area op.")]
        public string AcsUserOperUnit
        {
            get { return _AcsUserOperUnit; }
            set { _AcsUserOperUnit = value; }
        }
        [JsonAlias("Area nome")]
        public string TenantName
        {
            get { return _TenantName; }
            set { _TenantName = value; }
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
        #endregion
    }
}
