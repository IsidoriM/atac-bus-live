using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class LogOperator
    {
        #region attributes
        int? _LogOperatorID;
        DateTime _LogOperatorDate;
        String _LogOperatorOperation;
        String _LogOperatorEntity;
        String _LogOperatorEntityID;
        String _LogOperatorEntityName;
        String _LogOperatorEntityOld;
        String _LogOperatorEntityNew;
        int _LogOperatorUserID;
        String _LogOperatorUserName;
        String _LogOperatorUserGivenName;
        String _LogOperatorUserSurname;
        int _LogOperatorRoleID;
        String _LogOperatorRoleName;
        int _LogOperatorTenantID;
        String _LogOperatorTenantName;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int? LogOperatorID
        {
            get { return _LogOperatorID; }
            set { _LogOperatorID = value; }
        }
        public DateTime LogOperatorDate
        {
            get { return _LogOperatorDate; }
            set { _LogOperatorDate = value; }
        }
        public String LogOperatorOperation
        {
            get { return _LogOperatorOperation; }
            set { _LogOperatorOperation = value; }
        }
        public String LogOperatorEntity
        {
            get { return _LogOperatorEntity; }
            set { _LogOperatorEntity = value; }
        }
        public String LogOperatorEntityID
        {
            get { return _LogOperatorEntityID; }
            set { _LogOperatorEntityID = value; }
        }
        public String LogOperatorEntityName
        {
            get { return _LogOperatorEntityName; }
            set { _LogOperatorEntityName = value; }
        }
        public String LogOperatorEntityOld
        {
            get { return _LogOperatorEntityOld; }
            set { _LogOperatorEntityOld = value; }
        }
        public String LogOperatorEntityNew
        {
            get { return _LogOperatorEntityNew; }
            set { _LogOperatorEntityNew = value; }
        }
        public int LogOperatorUserID
        {
            get { return _LogOperatorUserID; }
            set { _LogOperatorUserID = value; }
        }
        public String LogOperatorUserName
        {
            get { return _LogOperatorUserName; }
            set { _LogOperatorUserName = value; }
        }
        public String LogOperatorUserGivenName
        {
            get { return _LogOperatorUserGivenName; }
            set { _LogOperatorUserGivenName = value; }
        }
        public String LogOperatorUserSurname
        {
            get { return _LogOperatorUserSurname; }
            set { _LogOperatorUserSurname = value; }
        }
        public int LogOperatorRoleID
        {
            get { return _LogOperatorRoleID; }
            set { _LogOperatorRoleID = value; }
        }
        public String LogOperatorRoleName
        {
            get { return _LogOperatorRoleName; }
            set { _LogOperatorRoleName = value; }
        }
        public int LogOperatorTenantID
        {
            get { return _LogOperatorTenantID; }
            set { _LogOperatorTenantID = value; }
        }
        public String LogOperatorTenantName
        {
            get { return _LogOperatorTenantName; }
            set { _LogOperatorTenantName = value; }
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
