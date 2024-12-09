using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class AcsAreaAccess
    {
        DateTime _AcsAccessDate;
        String _AcsUserName;
        String _AcsUserLastName;
        int _AcsUserID;
        string _AcsBadgeCode;
        int _AcsAreaID;
        String _AcsAreaName;
        bool _AcsAreaIsOutside;

        int _TotalPages;
        int _TotalCount;

        public DateTime AcsAccessDate
        {
            get { return _AcsAccessDate; }
            set { _AcsAccessDate = value; }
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
        public int AcsUserID
        {
            get { return _AcsUserID; }
            set { _AcsUserID = value; }
        }
        public string AcsBadgeCode
        {
            get { return _AcsBadgeCode; }
            set { _AcsBadgeCode = value; }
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
    }
}
