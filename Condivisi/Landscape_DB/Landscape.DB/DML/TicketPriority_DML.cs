using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class TicketPriority
    {
        #region attributes
        int     _TicketPriorityID;
	    String  _TicketPriorityName;
	    String  _TicketPriorityDescr;
	    String  _TicketPriorityColor;
	    String  _TicketPriorityBgColor;
        #endregion

        #region properties
        public int TicketPriorityID
        {
            get { return _TicketPriorityID; }
            set { _TicketPriorityID = value; }
        }
        public String TicketPriorityName
        {
            get { return _TicketPriorityName; }
            set { _TicketPriorityName = value; }
        }
        public String TicketPriorityDescr
        {
            get { return _TicketPriorityDescr; }
            set { _TicketPriorityDescr = value; }
        }
        public String TicketPriorityColor
        {
            get { return _TicketPriorityColor; }
            set { _TicketPriorityColor = value; }
        }
        public String TicketPriorityBgColor
        {
            get { return _TicketPriorityBgColor; }
            set { _TicketPriorityBgColor = value; }
        }
        
        #endregion
    }
}
