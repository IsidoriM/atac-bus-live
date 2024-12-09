using System;

namespace Landscape.DB.DML
{
    public class AcsUserBadge
    {
        #region attributes
        int _AcsUserBadgeID;
        int _AcsUserID;
        int _AcsBadgeID;
        string _AcsUserBadgeDateStart;
        string _AcsUserBadgeDateEnd;
        bool _AcsUserBadgeActive;
        bool _AcsUserBadgeOffline;
        int _AcsUserBadgeRevalHours;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsUserBadgeID
        {
            get { return _AcsUserBadgeID; }
            set { _AcsUserBadgeID = value; }
        }
        public int AcsUserID
        {
            get { return _AcsUserID; }
            set { _AcsUserID = value; }
        }
        public int AcsBadgeID
        {
            get { return _AcsBadgeID; }
            set { _AcsBadgeID = value; }
        }
        public string AcsUserBadgeDateStart
        {
            get { return _AcsUserBadgeDateStart; }
            set { _AcsUserBadgeDateStart = value; }
        }
        public string AcsUserBadgeDateEnd
        {
            get { return _AcsUserBadgeDateEnd; }
            set { _AcsUserBadgeDateEnd = value; }
        }
        public bool AcsUserBadgeActive
        {
            get { return _AcsUserBadgeActive; }
            set { _AcsUserBadgeActive = value; }
        }
        public bool AcsUserBadgeOffline
        {
            get { return _AcsUserBadgeOffline; }
            set { _AcsUserBadgeOffline = value; }
        }
        public int AcsUserBadgeRevalHours
        {
            get { return _AcsUserBadgeRevalHours; }
            set { _AcsUserBadgeRevalHours = value; }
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
