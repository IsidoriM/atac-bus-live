using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class NotifyLevelAllow
    {
        #region attributes
        int     _AttribID;
        String  _AttribName;
        int     _MultiAttribID;
        String  _MultiAttribName;
       
        #endregion

        #region properties
        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public string AttribName
        {
            get { return _AttribName; }
            set { _AttribName = value; }
        }
        public int MultiAttribID
        {
            get { return _MultiAttribID; }
            set { _MultiAttribID = value; }
        }
        public String MultiAttribName
        {
            get { return _MultiAttribName; }
            set { _MultiAttribName = value; }
        }
      
        #endregion
    }
}