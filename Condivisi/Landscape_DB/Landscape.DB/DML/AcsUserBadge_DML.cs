using System;
using System.ComponentModel.DataAnnotations;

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
        string _AcsBadgeCode;
        string _AcsUserLastName;
        string _AcsUserName;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        [Key]
        [JsonAlias("Relazione ID")]
        public int AcsUserBadgeID
        {
            get { return _AcsUserBadgeID; }
            set { _AcsUserBadgeID = value; }
        }
        [JsonAlias("Persona ID")]
        public int AcsUserID
        {
            get { return _AcsUserID; }
            set { _AcsUserID = value; }
        }
        [JsonAlias("Chiave ID")]
        public int AcsBadgeID
        {
            get { return _AcsBadgeID; }
            set { _AcsBadgeID = value; }
        }
        [JsonAlias("Data inizio validità")]
        public string AcsUserBadgeDateStart
        {
            get { return _AcsUserBadgeDateStart; }
            set { _AcsUserBadgeDateStart = value; }
        }
        [JsonAlias("Data fine validità")]
        public string AcsUserBadgeDateEnd
        {
            get { return _AcsUserBadgeDateEnd; }
            set { _AcsUserBadgeDateEnd = value; }
        }
        [JsonAlias("Attiva")]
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
        [JsonAlias("Ore rivalidazione")]
        public int AcsUserBadgeRevalHours
        {
            get { return _AcsUserBadgeRevalHours; }
            set { _AcsUserBadgeRevalHours = value; }
        }
        [JsonAlias("Marking chiave")]
        public string AcsBadgeCode
        {
            get { return _AcsBadgeCode; }
            set { _AcsBadgeCode = value; }
        }
        [JsonAlias("Cognome persona")]
        public string AcsUserLastName
        {
            get { return _AcsUserLastName; }
            set { _AcsUserLastName = value; }
        }
        [JsonAlias("Nome persona")]
        public string AcsUserName
        {
            get { return _AcsUserName; }
            set { _AcsUserName = value; }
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
