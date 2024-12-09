using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class StatusClassHistory
    {
        #region attributes
        int         _StatusHistoryID;
        DateTime?   _StatusHistoryDate;
        DateTime?   _StatusHistoryEndDate;
        int         _DeviceID;
        String      _DeviceName;
        int         _AttribID;
        String      _AttribName;
        int         _MultiAttribStateID;
        String      _MultiAttribStateName;
        String      _DisplayValue;
        int         _MultiAttribStateClassID;
        String      _MultiAttribStateClassName;
        String      _MultiAttribStateClassDescr;
        int         _CamRecRequestID;
        DateTime?  _StatusHistoryFeedbackDate;
        #endregion

        #region properties
        public int StatusHistoryID
        {
            get { return _StatusHistoryID; }
            set { _StatusHistoryID = value; }
        }
        public DateTime? StatusHistoryDate
        {
            get { return _StatusHistoryDate; }
            set { _StatusHistoryDate = value; }
        }
        public DateTime? StatusHistoryEndDate
        {
            get { return _StatusHistoryEndDate; }
            set { _StatusHistoryEndDate = value; }
        }

        public int DeviceID
        {
            get { return _DeviceID; }
            set { _DeviceID = value; }
        }

        public String DeviceName
        {
            get { return _DeviceName; }
            set { _DeviceName = value; }
        }

        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }

        public String AttribName
        {
            get { return _AttribName; }
            set { _AttribName = value; }
        }

        public int MultiAttribStateID
        {
            get { return _MultiAttribStateID; }
            set { _MultiAttribStateID = value; }
        }

        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
        }

        public String DisplayValue
        {
            get { return _DisplayValue; }
            set { _DisplayValue = value; }
        }

        public int MultiAttribStateClassID
        {
            get { return _MultiAttribStateClassID; }
            set { _MultiAttribStateClassID = value; }
        }

        public String MultiAttribStateClassName
        {
            get { return _MultiAttribStateClassName; }
            set { _MultiAttribStateClassName = value; }
        }

        public String MultiAttribStateClassDescr
        {
            get { return _MultiAttribStateClassDescr; }
            set { _MultiAttribStateClassDescr = value; }
        }
        public int CamRecRequestID
        {
            get { return _CamRecRequestID; }
            set { _CamRecRequestID = value; }
        }

        public DateTime? StatusHistoryFeedbackDate
        {
            get { return _StatusHistoryFeedbackDate; }
            set { _StatusHistoryFeedbackDate = value; }
        }
        #endregion
    }


}
