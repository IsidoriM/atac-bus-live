using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class PageItem
    {
        #region attributes
        int     _PageItemID;
        String  _PageItemName;
        int     _PageItemPageID;
        int     _PageItemPageItemTypeID;
        int     _PageItemParentID;
        String  _PageItemAttribs;
        int     _NodeLevel;
        String  _PageItemTypeName;
        #endregion

        #region properties
        public int PageItemID
        {
            get { return _PageItemID; }
            set { _PageItemID = value; }
        }
        public String PageItemName
        {
            get { return _PageItemName; }
            set { _PageItemName = value; }
        }
        public int PageItemPageID
        {
            get { return _PageItemPageID; }
            set { _PageItemPageID = value; }
        }
        public int PageItemPageItemTypeID
        {
            get { return _PageItemPageItemTypeID; }
            set { _PageItemPageItemTypeID = value; }
        }
        public int PageItemParentID
        {
            get { return _PageItemParentID; }
            set { _PageItemParentID = value; }
        }
        public String PageItemAttribs
        {
            get { return _PageItemAttribs; }
            set { _PageItemAttribs = value; }
        }
        public int NodeLevel
        {
            get { return _NodeLevel; }
            set { _NodeLevel = value; }
        }
        public String PageItemTypeName
        {
            get { return _PageItemTypeName; }
            set { _PageItemTypeName = value; }
        }
        #endregion
    }
}
