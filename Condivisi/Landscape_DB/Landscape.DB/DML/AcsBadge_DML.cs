using System;
using System.ComponentModel.DataAnnotations;

namespace Landscape.DB.DML
{
    public class AcsBadge
    {
        #region attributes
        int _AcsBadgeID;
        string _AcsBadgeCode;
        string _AcsBadgeCode2;
        string _AcsBadgeSN;
        int _AcsBadgeTypeID;
        string _AcsBadgeTypeName;
        int _AcsBadgeTenantID;
        int _AcsBadgeClassificationID;
        string _TenantName;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        [Key]
        [JsonAlias("Chiave ID")]
        public int AcsBadgeID
        {
            get { return _AcsBadgeID; }
            set { _AcsBadgeID = value; }
        }

        [JsonAlias("Marking")]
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

        [JsonAlias("Numero seriale")]
        public string AcsBadgeSN
        {
            get { return _AcsBadgeSN; }
            set { _AcsBadgeSN = value; }
        }
        public int AcsBadgeTypeID
        {
            get { return _AcsBadgeTypeID; }
            set { _AcsBadgeTypeID = value; }
        }
        public string AcsBadgeTypeName
        {
            get { return _AcsBadgeTypeName; }
            set { _AcsBadgeTypeName = value; }
        }
        public int AcsBadgeClassificationID
        {
            get { return _AcsBadgeClassificationID; }
            set { _AcsBadgeClassificationID = value; }
        }
        public int AcsBadgeTenantID
        {
            get { return _AcsBadgeTenantID; }
            set { _AcsBadgeTenantID = value; }
        }
        [JsonAlias("Area")]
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
