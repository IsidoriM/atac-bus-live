using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Config
    {
        #region attributes
        int    _ConfigID;
        String  _ConfigName;
        String  _ConfigValue1;
        String  _ConfigValue2;
        String  _ConfigValue3;
        String  _ConfigValue4;
        #endregion

        #region properties
        public int ConfigID
        {
            get { return _ConfigID; }
            set { _ConfigID = value; }
        }
        public String ConfigName
        {
            get { return _ConfigName; }
            set { _ConfigName = value; }
        }
        public String ConfigValue1
        {
            get { return _ConfigValue1; }
            set { _ConfigValue1 = value; }
        }
        public String ConfigValue2
        {
            get { return _ConfigValue2; }
            set { _ConfigValue2 = value; }
        }
        public String ConfigValue3
        {
            get { return _ConfigValue3; }
            set { _ConfigValue3 = value; }
        }
        public String ConfigValue4
        {
            get { return _ConfigValue4; }
            set { _ConfigValue4 = value; }
        }
        #endregion
    }
}
