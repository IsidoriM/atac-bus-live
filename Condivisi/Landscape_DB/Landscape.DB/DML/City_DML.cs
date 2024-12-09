using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class City
    {
        #region attributes
        int     _CityID;
        String  _CityName;
        #endregion

        #region properties
        public int CityID
        {
            get { return _CityID; }
            set { _CityID = value; }
        }
        public String CityName
        {
            get { return _CityName; }
            set { _CityName = value; }
        }
       
        #endregion
    }
}
