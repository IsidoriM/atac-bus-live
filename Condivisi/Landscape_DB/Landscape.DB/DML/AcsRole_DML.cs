using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class AcsRole
    {
        #region attributes
        int _AcsRoleID;
        string _AcsRoleName;
        string _AcsRoleDescription;

        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int AcsRoleID
        {
            get { return _AcsRoleID; }
            set { _AcsRoleID = value; }
        }
        public string AcsRoleDescription
        {
            get { return _AcsRoleDescription; }
            set { _AcsRoleDescription = value; }
        }
        public string AcsRoleName
        {
            get { return _AcsRoleName; }
            set { _AcsRoleName = value; }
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
