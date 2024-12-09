using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AcsEvent
    {
        #region attributes
        int     _AcsEventID;
        String  _AcsEventName;
        #endregion

        #region properties
        public int AcsEventID
        {
            get { return _AcsEventID; }
            set { _AcsEventID = value; }
        }
        public String AcsEventName
        {
            get { return _AcsEventName; }
            set { _AcsEventName = value; }
        }
        #endregion
    }
}
