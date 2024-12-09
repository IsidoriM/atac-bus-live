using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class AlertAction
    {
        #region attributes
        int     _AlertActionID;
        String  _AlertActionText;
        int     _AlertActionAlertID;
        int     _AlertActionCommandTypeID;
        #endregion

        #region properties
        public int AlertActionID
        {
            get { return _AlertActionID; }
            set { _AlertActionID = value; }
        }
        public String AlertActionText
        {
            get { return _AlertActionText; }
            set { _AlertActionText = value; }
        }
        public int AlertActionAlertID
        {
            get { return _AlertActionAlertID; }
            set { _AlertActionAlertID = value; }
        }
        public int AlertActionCommandTypeID
        {
            get { return _AlertActionCommandTypeID; }
            set { _AlertActionCommandTypeID = value; }
        }
        #endregion
    }
}
