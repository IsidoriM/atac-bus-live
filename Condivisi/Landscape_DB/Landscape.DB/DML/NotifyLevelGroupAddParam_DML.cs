using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class NotifyLevelGroupAddParam
    {
        #region attributes
        int     _NotifyGroupID;
        int[]   _ActionIds;
        #endregion

        #region properties
        public int NotifyGroupID
        {
            get { return _NotifyGroupID; }
            set { _NotifyGroupID = value; }
        }
        public int[] ActionIds
        {
            get { return _ActionIds; }
            set { _ActionIds = value; }
        }
        #endregion
    }
}
