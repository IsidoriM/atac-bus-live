using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class AcsCompany
    {
        #region attributes
        int _AcsCompanyID;
        string _AcsCompanyName;
        string _AcsCompanyDescription;
        
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsCompanyID
        {
            get { return _AcsCompanyID; }
            set { _AcsCompanyID = value; }
        }
        public string AcsCompanyDescription
        {
            get { return _AcsCompanyDescription; }
            set { _AcsCompanyDescription = value; }
        }
        public string AcsCompanyName
        {
            get { return _AcsCompanyName; }
            set { _AcsCompanyName = value; }
        }
        public int TotalPages
        {
            get { return _TotalPages; }
            set { _TotalPages = value; }
        }
        public int TotalCount
        {
            get { return _TotalCount; }
            set { _TotalCount = value; }
        }
        #endregion
    }
}
