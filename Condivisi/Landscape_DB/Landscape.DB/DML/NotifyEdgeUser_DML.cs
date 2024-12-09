using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class NotifyEdgeUser
    {
        #region attributes
        string _UserName;
        string _UserNotifySms;
        #endregion

        #region properties
        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }
        public string UserNotifySms
        {
            get { return _UserNotifySms; }
            set { _UserNotifySms = value; }
        }
      
        #endregion
    }
}
