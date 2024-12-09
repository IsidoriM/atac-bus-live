using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class CommandResult
    {
        #region attributes
        int _CommandID;
        int _PmlDeviceID;
        #endregion

        #region properties
        public int CommandID
        {
            get { return _CommandID; }
            set { _CommandID = value; }
        }
        public int PmlDeviceID
        {
            get { return _PmlDeviceID; }
            set { _PmlDeviceID = value; }
        }
        #endregion
    }
}
