using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class SiteSubtype
    {
        #region attributes
        int     _SiteSubtypeID;
        string  _SiteSubtypeName;
        int     _SiteTypeID;
        string  _SiteTypeName;
        #endregion

        #region properties
        public int SiteSubtypeID
        {
            get { return _SiteSubtypeID; }
            set { _SiteSubtypeID = value; }
        }
        public string SiteSubtypeName
        {
            get { return _SiteSubtypeName; }
            set { _SiteSubtypeName = value; }
        }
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
