using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusClassHistoryParam
    {
        #region attributes
        int _DeviceID;
        int _AttribID;
        int _MultiAttribStateID;
        int _StatusHistoryID;
        int _MultiAttribStateClassID;
        string _MultiAttribStateClassName;
        DateTime? _DateMin;
        DateTime? _DateMax;
        int[] _Tenants;
        #endregion

        #region properties

        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }

        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }

        public int MultiAttribStateID
        {
            get { return _MultiAttribStateID; }
            set { _MultiAttribStateID = value; }
        }

        public int StatusHistoryID
        {
            get { return _StatusHistoryID; }
            set { _StatusHistoryID = value; }
        }

        public int MultiAttribStateClassID
        {
            get { return _MultiAttribStateClassID; }
            set { _MultiAttribStateClassID = value; }
        }

        public string MultiAttribStateClassName
        {
            get { return _MultiAttribStateClassName; }
            set { _MultiAttribStateClassName = value; }
        }

        public DateTime? DateMin
        {
            get { return _DateMin; }
            set { _DateMin = value; }
        }
        public DateTime? DateMax
        {
            get { return _DateMax; }
            set { _DateMax = value; }
        }

        public int[] Tenants
        {
            get { return _Tenants; }
            set { _Tenants = value; }
        }

        #endregion
    }
}
