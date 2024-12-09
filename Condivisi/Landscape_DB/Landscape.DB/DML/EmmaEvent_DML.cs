using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class EmmaEvent
    {
        #region attributes
        int     _EmmaEventStatusID;
        bool    _EmmaEventClosed;
        String  _EmmaTicketCode;
        #endregion

        #region properties
        public int EmmaEventStatusID
        {
            get { return _EmmaEventStatusID; }
            set { _EmmaEventStatusID = value; }
        }
        public bool EmmaEventClosed
        {
            get { return _EmmaEventClosed; }
            set { _EmmaEventClosed = value; }
        }
        public String EmmaTicketCode
        {
            get { return _EmmaTicketCode; }
            set { _EmmaTicketCode = value; }
        }
        #endregion
    }
}
