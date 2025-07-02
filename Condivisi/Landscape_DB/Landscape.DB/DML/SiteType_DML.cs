using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class SiteType
    {
        #region attributes
        int _SiteTypeID;
        string _SiteTypeName;
        #endregion

        #region properties
        public int SiteTypeID
        {
            get { return _SiteTypeID; }
            set { _SiteTypeID = value; }
        }
        public string SiteTypeName
        {
            get { return _SiteTypeName; }
            set { _SiteTypeName = value; }
        }
        #endregion
    }
}
