using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class CamSnapshot
    {
        #region attributes
        int _CommandID;
        byte[] _Image;
        #endregion

        #region properties
        public int CommandID
        {
            get { return _CommandID; }
            set { _CommandID = value; }
        }
        public byte[] Image
        {
            get { return _Image; }
            set { _Image = value; }
        }
        #endregion
    }
}
