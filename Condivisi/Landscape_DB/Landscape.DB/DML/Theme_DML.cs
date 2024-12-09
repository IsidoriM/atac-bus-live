using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Theme
    {
        #region attributes
        int     _ThemeID;
        String  _ThemeName;
        #endregion

        #region properties
        public int ThemeID
        {
            get { return _ThemeID; }
            set { _ThemeID = value; }
        }
        public string ThemeName
        {
            get { return _ThemeName; }
            set { _ThemeName = value; }
        }
        #endregion
    }
}
