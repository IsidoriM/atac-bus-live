using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class AcsUserBadgeAssignment
    {
        #region attributes
        int _AcsUserID;
        string _AcsUserName;
        string _AcsUserLastName;
        string _AcsUserFiscalCode;
        int _AcsUserTenantID;
        int _AcsBadgeID;
        string _AcsBadgeCode;
        string _AcsBadgeCode2;
        string _AcsBadgeSN;
        int _AcsBadgeTenantID;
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
      
        public string AcsUserFiscalCode
        {
            get { return _AcsUserFiscalCode; }
            set { _AcsUserFiscalCode = value; }
        }
        public int AcsUserTenantID
        {
            get { return _AcsUserTenantID; }
            set { _AcsUserTenantID = value; }
        }
        public int AcsBadgeID
        {
            get { return _AcsBadgeID; }
            set { _AcsBadgeID = value; }
        }
        public string AcsBadgeCode
        {
            get { return _AcsBadgeCode; }
            set { _AcsBadgeCode = value; }
        }

        public string AcsBadgeCode2
        {
            get { return _AcsBadgeCode2; }
            set { _AcsBadgeCode2 = value; }
        }

        public string AcsBadgeSN
        {
            get { return _AcsBadgeSN; }
            set { _AcsBadgeSN = value; }
        }
        public int AcsBadgeTenantID
        {
            get { return _AcsBadgeTenantID; }
            set { _AcsBadgeTenantID = value; }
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
