using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class AcsAreaAccessGetParam
    {
        int _AcsUserID;
        DateTime? _DateFrom;
        DateTime? _DateTo;
        int _AcsBadgeID;
        int _AcsAreaID;
        String _AcsAreaName;

        public int AcsUserID
        {
            get { return _AcsUserID; }
            set { _AcsUserID = value; }
        }
        public DateTime? DateFrom
        {
            get { return _DateFrom; }
            set { _DateFrom = value; }
        }
        public DateTime? DateTo
        {
            get { return _DateTo; }
            set { _DateTo = value; }
        }
        public int AcsBadgeID
        {
            get { return _AcsBadgeID; }
            set { _AcsBadgeID = value; }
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

    }
}
