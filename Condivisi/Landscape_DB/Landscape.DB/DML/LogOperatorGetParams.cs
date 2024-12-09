using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class LogOperatorGetParam
    {
        #region attributes
        string _OperationID;
        int _UserID;
        int _RoleID;
        string _EntityID;
        DateTime _DateFrom;
        DateTime _DateTo;
        int _PageNumber;
        int _PageSize;
        int[] _Tenants;
        #endregion

        #region properties
        public string OperationID
        {
            get { return _OperationID; }
            set { _OperationID = value; }
        }
        public int UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }
        public int RoleID
        {
            get { return _RoleID; }
            set { _RoleID = value; }
        }
        public string EntityID
        {
            get { return _EntityID; }
            set { _EntityID = value; }
        }
        public DateTime DateFrom
        {
            get { return _DateFrom; }
            set { _DateFrom = value; }
        }
        public DateTime DateTo
        {
            get { return _DateTo; }
            set { _DateTo = value; }
        }
        public int PageNumber
        {
            get { return _PageNumber; }
            set { _PageNumber = value; }
        }
        public int PageSize
        {
            get { return _PageSize; }
            set { _PageSize = value; }
        }
        public int[] Tenants
        {
            get { return _Tenants; }
            set { _Tenants = value; }
        }
        #endregion
    }
}
