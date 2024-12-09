using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class CamRecState
    {
        #region attributes
        int     _CamRecStateMultiAttribStateID;
        int     _CamRecStatePreTimeSec;
        int     _CamRecStatePostTimeSec;
        #endregion

        #region properties
        public int CamRecStateMultiAttribStateID
        {
            get { return _CamRecStateMultiAttribStateID; }
            set { _CamRecStateMultiAttribStateID = value; }
        }
        public int CamRecStatePreTimeSec
        {
            get { return _CamRecStatePreTimeSec; }
            set { _CamRecStatePreTimeSec = value; }
        }
        public int CamRecStatePostTimeSec
        {
            get { return _CamRecStatePostTimeSec; }
            set { _CamRecStatePostTimeSec = value; }
        }
        #endregion
    }
}
