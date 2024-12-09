using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Email
    {
        #region attributes
        List<String>    _To;
        String          _Body;
        String          _Subject;
        #endregion

        #region properties
        public List<String> To
        {
            get { return _To; }
            set { _To = value; }
        }
        public String Body
        {
            get { return _Body; }
            set { _Body = value; }
        }
        public String Subject
        {
            get { return _Subject; }
            set { _Subject = value; }
        }
        #endregion
    }
}
