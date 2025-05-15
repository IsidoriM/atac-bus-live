using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class UserCfgUpdParam
    {
        #region attributes
        int _UserID;
        string _UserCfgPageName;
        string _UserCfgKeyName;
        string _PropName;
        string _Value;
        #endregion

        #region properties
        public int UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }
        public string UserCfgPageName
        {
            get { return _UserCfgPageName; }
            set { _UserCfgPageName = value; }
        }
        public string UserCfgKeyName
        {
            get { return _UserCfgKeyName; }
            set { _UserCfgKeyName = value; }
        }
        public string PropName
        {
            get { return _PropName; }
            set { _PropName = value; }
        }
        public string Value
        {
            get { return _Value; }
            set { _Value = value; }
        }
        #endregion

    }
}
