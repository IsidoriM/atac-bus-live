using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class EmmaSite
    {
        #region attributes
        int     _EmmaSiteSiteID;
        int     _EmmaSiteLocationID;
        int     _EmmaSiteCdBuilding;
        #endregion

        #region properties
        public int EmmaSiteSiteID
        {
            get { return _EmmaSiteSiteID; }
            set { _EmmaSiteSiteID = value; }
        }
        public int EmmaSiteLocationID
        {
            get { return _EmmaSiteLocationID; }
            set { _EmmaSiteLocationID = value; }
        }
        public int EmmaSiteCdBuilding
        {
            get { return _EmmaSiteCdBuilding; }
            set { _EmmaSiteCdBuilding = value; }
        }
        #endregion
    }
}
