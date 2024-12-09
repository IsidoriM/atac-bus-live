using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class CamPlaybackCommandParams
    {
        #region attributes
        String      _ClientID;
        DateTime?   _StartDate;
        #endregion

        #region properties
        public CamPlaybackCommandParams()
        {
        
        }
        public DateTime? StartDate
        {
            get { return _StartDate; }
            set { _StartDate = value; }
        }
        public String ClientID
        {
            get { return _ClientID; }
            set { _ClientID = value; }
        }
        #endregion
    }
}
