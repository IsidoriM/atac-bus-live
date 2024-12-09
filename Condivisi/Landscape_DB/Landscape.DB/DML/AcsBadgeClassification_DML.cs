using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class AcsBadgeClassification
    {
        #region attributes
        int _AcsBadgeClassificationID;
        string _AcsBadgeClassificationName;
        string _AcsBadgeClassificationDescription;
        string _AcsBadgeClassificationColor;
        bool _Managed;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsBadgeClassificationID
        {
            get { return _AcsBadgeClassificationID; }
            set { _AcsBadgeClassificationID = value; }
        }
        public string AcsBadgeClassificationDescription
        {
            get { return _AcsBadgeClassificationDescription; }
            set { _AcsBadgeClassificationDescription = value; }
        }
        public string AcsBadgeClassificationName
        {
            get { return _AcsBadgeClassificationName; }
            set { _AcsBadgeClassificationName = value; }
        }
        public string AcsBadgeClassificationColor 
        {
            get { return _AcsBadgeClassificationColor; }
            set { _AcsBadgeClassificationColor = value; }
        }
        public bool Managed
        {
            get { return _Managed; }
            set { _Managed = value; }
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
