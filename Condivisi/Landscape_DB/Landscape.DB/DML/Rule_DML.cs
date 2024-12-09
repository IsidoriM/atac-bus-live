using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class Rule
    {
        #region attributes
        int?    _RuleID;
        int     _RuleSiteID;
        String  _RuleName;
        String  _RuleDescr;
        bool    _RuleEnabled;
        bool?   _RuleIsOR;
        int     _TotalPages;
        int     _TotalCount;
        #endregion

        #region properties
        public int? RuleID
        {
            get { return _RuleID; }
            set { _RuleID = value; }
        }
        public int RuleSiteID
        {
            get { return _RuleSiteID; }
            set { _RuleSiteID = value; }
        }
        public String RuleName
        {
            get { return _RuleName; }
            set { _RuleName = value; }
        }
        public String RuleDescr
        {
            get { return _RuleDescr; }
            set { _RuleDescr = value; }
        }
        public bool RuleEnabled
        {
            get { return _RuleEnabled; }
            set { _RuleEnabled = value; }
        }
        public bool? RuleIsOR
        {
            get { return _RuleIsOR; }
            set { _RuleIsOR = value; }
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
