using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class PatrolView
    {
        #region attributes
        int     _PatrolViewID;
        int     _PatrolID;
        int     _CamDeviceID;
        int     _ViewID;
        int     _ViewOrder;
        String  _ObjName;
        #endregion

        #region properties
        public int PatrolViewID
        {
            get { return _PatrolViewID; }
            set { _PatrolViewID = value; }
        }
        public int PatrolID
        {
            get { return _PatrolID; }
            set { _PatrolID = value; }
        }
        public int CamDeviceID
        {
            get { return _CamDeviceID; }
            set { _CamDeviceID = value; }
        }
        public int ViewID
        {
            get { return _ViewID; }
            set { _ViewID = value; }
        }
        public int ViewOrder
        {
            get { return _ViewOrder; }
            set { _ViewOrder = value; }
        }
        public String ObjName
        {
            get { return _ObjName; }
            set { _ObjName = value; }
        }
        #endregion
    }
}
