using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class AcsArea
    {
        #region attributes
        int _AcsAreaID;
        string _AcsAreaName;
        int _AcsLocationID;
        string _AcsAreaDescr;
        bool _AcsAreaIsOutside;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsAreaID
        {
            get { return _AcsAreaID; }
            set { _AcsAreaID = value; }
        }
        public string AcsAreaName
        {
            get { return _AcsAreaName; }
            set { _AcsAreaName = value; }
        }
        public string AcsAreaDescr
        {
            get { return _AcsAreaDescr; }
            set { _AcsAreaDescr = value; }
        }
        public int AcsLocationID
        {
            get { return _AcsLocationID; }
            set { _AcsLocationID = value; }
        }
        public bool AcsAreaIsOutside
        {
            get { return _AcsAreaIsOutside; }
            set { _AcsAreaIsOutside = value; }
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
