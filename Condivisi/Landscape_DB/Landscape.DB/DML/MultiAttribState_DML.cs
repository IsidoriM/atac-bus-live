using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class MultiAttribState
    {
        #region attributes
        int? _MultiAttribStateID;
        String _MultiAttribStateName;
        String _MultiAttribName;
        String _MultiAttribStateDescr;
        int _MultiAttribStateMultiAttribID;
        int _MultiAttribStatePriorityID;
        int _MultiAttribStateIconID;
        bool _MultiAttribStateToChildren;
        String _MultiAttribStateColorText;
        String _MultiAttribStateColorBg;
        String _MultiAttribStateColorMarker;
        bool _MultiAttribStateNoHide;
        int _AttribID;
        String _StatePriorityName;
        int _TotalPages;
        int _TotalCount;
        #endregion

        #region properties
        public int? MultiAttribStateID
        {
            get { return _MultiAttribStateID; }
            set { _MultiAttribStateID = value; }
        }
        public String MultiAttribStateName
        {
            get { return _MultiAttribStateName; }
            set { _MultiAttribStateName = value; }
        }
        public String MultiAttribName
        {
            get { return _MultiAttribName; }
            set { _MultiAttribName = value; }
        }
        public String MultiAttribStateDescr
        {
            get { return _MultiAttribStateDescr; }
            set { _MultiAttribStateDescr = value; }
        }
        public int MultiAttribStateMultiAttribID
        {
            get { return _MultiAttribStateMultiAttribID; }
            set { _MultiAttribStateMultiAttribID = value; }
        }
        public int MultiAttribStatePriorityID
        {
            get { return _MultiAttribStatePriorityID; }
            set { _MultiAttribStatePriorityID = value; }
        }
        public int MultiAttribStateIconID
        {
            get { return _MultiAttribStateIconID; }
            set { _MultiAttribStateIconID = value; }
        }
        public bool MultiAttribStateToChildren
        {
            get { return _MultiAttribStateToChildren; }
            set { _MultiAttribStateToChildren = value; }
        }
        public String MultiAttribStateColorText
        {
            get { return _MultiAttribStateColorText; }
            set { _MultiAttribStateColorText = value; }
        }
        public String MultiAttribStateColorBg
        {
            get { return _MultiAttribStateColorBg; }
            set { _MultiAttribStateColorBg = value; }
        }
        public String MultiAttribStateColorMarker
        {
            get { return _MultiAttribStateColorMarker; }
            set { _MultiAttribStateColorMarker = value; }
        }
        public String StatePriorityName
        {
            get { return _StatePriorityName; }
            set { _StatePriorityName = value; }
        }
        public int AttribID
        {
            get { return _AttribID; }
            set { _AttribID = value; }
        }
        public bool MultiAttribStateNoHide
        {
            get { return _MultiAttribStateNoHide; }
            set { _MultiAttribStateNoHide = value; }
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
