using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AcsAccess
    {
        #region attributes
        DateTime _AcsAccessDate;
        String _AcsEventName;
        int     _AcsEventID;
        String _AcsBadgeTypeName;
        String _AcsBadgeCode;
        String _LocationName;
        String _DeviceName;
        String _AcsUser;
        String _AcsBadgeSN;
        String _ColorMarker;
        String _ColorBg;
        String _ColorText;
        String _AcsAccessNotes;
        int _AcsAreaID;
        String _AcsAreaName;
        bool _AcsAreaIsOutside;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties

        public DateTime AcsAccessDate
        {
            get { return _AcsAccessDate; }
            set { _AcsAccessDate = value; }
        }
        public String AcsEventName
        {
            get { return _AcsEventName; }
            set { _AcsEventName = value; }
        }
        public int AcsEventID
        {
            get { return _AcsEventID; }
            set { _AcsEventID = value; }
        }
        public String AcsBadgeTypeName
        {
            get { return _AcsBadgeTypeName; }
            set { _AcsBadgeTypeName = value; }
        }
        public String AcsBadgeCode
        {
            get { return _AcsBadgeCode; }
            set { _AcsBadgeCode = value; }
        }
        public String LocationName
        {
            get { return _LocationName; }
            set { _LocationName = value; }
        }
        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }
        public String AcsUser
        {
            get { return _AcsUser; }
            set { _AcsUser = value; }
        }
        public String AcsBadgeSN
        {
            get { return _AcsBadgeSN; }
            set { _AcsBadgeSN = value; }
        }
        public String AcsAccessNotes
        {
            get { return _AcsAccessNotes; }
            set { _AcsAccessNotes = value; }
        }
        public String ColorMarker
        {
            get { return _ColorMarker; }
            set { _ColorMarker = value; }
        }
        public String ColorBg
        {
            get { return _ColorBg; }
            set { _ColorBg = value; }
        }
        public String ColorText
        {
            get { return _ColorText; }
            set { _ColorText = value; }
        }
        public int AcsAreaID
        {
            get { return _AcsAreaID; }
            set { _AcsAreaID = value; }
        }
        public String AcsAreaName
        {
            get { return _AcsAreaName; }
            set { _AcsAreaName = value; }
        }
        public bool AcsAreaIsOutside
        {
            get { return _AcsAreaIsOutside; }
            set { _AcsAreaIsOutside = value; }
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
