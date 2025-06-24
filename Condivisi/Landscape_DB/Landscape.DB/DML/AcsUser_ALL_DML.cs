using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AcsUser_ALL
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
        int _AcsUserRoleID;
        int _AcsUserBadgeRevalHours;
        int _AcsUserTenantID;

        int _GenderID;
        int _AcsUserTypeID;
        string _AcsUserOperUnit;

        List<AcsUserBadge> _AcsUserBadges;
        Dictionary<int, List<int>> _AcsUserBadge_AcsCategory;
        Dictionary<int, Dictionary<int, List<int>>> _AcsUserBadge_AcsGateGroup_AcsTime;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsUserID
        {
            get { return _AcsUserID; }
            set { _AcsUserID = value; }
        }
        public string AcsUserName
        {
            get { return _AcsUserName; }
            set { _AcsUserName = value; }
        }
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
        public string AcsUserFiscalCode
        {
            get { return _AcsUserFiscalCode; }
            set { _AcsUserFiscalCode = value; }
        }
        public string AcsUserDocumentNumber
        {
            get { return _AcsUserDocumentNumber; }
            set { _AcsUserDocumentNumber = value; }
        }
        public string AcsUserNote
        {
            get { return _AcsUserNote; }
            set { _AcsUserNote = value; }
        }
        public string AcsUserEmail
        {
            get { return _AcsUserEmail; }
            set { _AcsUserEmail = value; }
        }
        public string AcsUserPhone
        {
            get { return _AcsUserPhone; }
            set { _AcsUserPhone = value; }
        }
        public string AcsUserIdentCode {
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
        public int AcsUserBadgeRevalHours
        {
            get { return _AcsUserBadgeRevalHours; }
            set { _AcsUserBadgeRevalHours = value; }
        }
        public int AcsUserCompanyID
        {
            get { return _AcsUserCompanyID; }
            set { _AcsUserCompanyID = value; }
        }
        public int AcsUserRoleID
        {
            get { return _AcsUserRoleID; }
            set { _AcsUserRoleID = value; }
        }

        public int GenderID
        {
            get { return _GenderID; }
            set { _GenderID = value; }
        }

        public int AcsUserTypeID
        {
            get { return _AcsUserTypeID; }
            set { _AcsUserTypeID = value; }
        }

        public int AcsUserTenantID
        {
            get { return _AcsUserTenantID; }
            set { _AcsUserTenantID = value; }
        }

        public string AcsUserOperUnit
        {
            get { return _AcsUserOperUnit; }
            set { _AcsUserOperUnit = value; }
        }

        public List<AcsUserBadge> AcsUserBadges
        {
            get { return _AcsUserBadges; }
            set { _AcsUserBadges = value; }
        }
        public Dictionary<int, List<int>> AcsUserBadge_AcsCategory
        {
            get { return _AcsUserBadge_AcsCategory; }
            set { _AcsUserBadge_AcsCategory = value; }
        }
        public Dictionary<int, Dictionary<int, List<int>>> AcsUserBadge_AcsGateGroup_AcsTime
        {
            get { return _AcsUserBadge_AcsGateGroup_AcsTime; }
            set { _AcsUserBadge_AcsGateGroup_AcsTime = value; }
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
