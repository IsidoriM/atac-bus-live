using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class UserCfg
    {
        string _UserCfgKeyName;
        string _UserCfgValue;

        #region properties
        public string UserCfgKeyName
        {
            get { return _UserCfgKeyName; }
            set { _UserCfgKeyName = value; }
        }
        public string UserCfgValue
        {
            get { return _UserCfgValue; }
            set { _UserCfgValue = value; }
        }
        #endregion
    }
}
