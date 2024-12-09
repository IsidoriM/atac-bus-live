using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AcsAccessAdd
    {
        #region attributes
        int         _GateDeviceID;
        DateTime?   _AcsAccessDate;
        String      _AcsBadgeCode;
        int         _AcsEventID;
        String      _HWDeviceID;
        String      _AcsAccessNotes;
        #endregion

        #region properties
        public int GateDeviceID
        {
            get { return _GateDeviceID; }
            set { _GateDeviceID = value; }
        }
        public DateTime? AcsAccessDate
        {
            get { return _AcsAccessDate; }
            set { _AcsAccessDate = value; }
        }
        public String AcsBadgeCode
        {
            get { return _AcsBadgeCode; }
            set { _AcsBadgeCode = value; }
        }
        public int AcsEventID
        {
            get { return _AcsEventID; }
            set { _AcsEventID = value; }
        }
        public String HWDeviceID
        {
            get { return _HWDeviceID; }
            set { _HWDeviceID = value; }
        }
        public String AcsAccessNotes
        {
            get { return _AcsAccessNotes; }
            set { _AcsAccessNotes = value; }
        }
        #endregion
    }
}
