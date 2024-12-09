using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class RuleAction
    {
        #region attributes
        int?    _RuleActionID;
        int?    _RuleActionRuleID;
	    int     _RuleActionDeviceID;
        int     _RuleActionTypeID;
	    int?    _RuleActionAttribID;
	    int?    _RuleActionMultiAttribStateID;
	    int?    _RuleActionCommandTypeID;
	    String  _RuleActionCommandParams;
	    int?    _RuleActionValueInteger;
	    decimal? _RuleActionValueDecimal;
        String  _RuleActionValueVarchar;
        #endregion

        #region properties
        public int? RuleActionID
        {
            get { return _RuleActionID; }
            set { _RuleActionID = value; }
        }
        public int? RuleActionRuleID
        {
            get { return _RuleActionRuleID; }
            set { _RuleActionRuleID = value; }
        }
        public int RuleActionDeviceID
        {
            get { return _RuleActionDeviceID; }
            set { _RuleActionDeviceID = value; }
        }
        public int RuleActionRuleActionTypeID
        {
            get { return _RuleActionTypeID; }
            set { _RuleActionTypeID = value; }
        }
        public int? RuleActionAttribID
        {
            get { return _RuleActionAttribID; }
            set { _RuleActionAttribID = value; }
        }
        public int? RuleActionMultiAttribStateID
        {
            get { return _RuleActionMultiAttribStateID; }
            set { _RuleActionMultiAttribStateID = value; }
        }
        public int? RuleActionCommandTypeID
        {
            get { return _RuleActionCommandTypeID; }
            set { _RuleActionCommandTypeID = value; }
        }
        public String RuleActionCommandParams
        {
            get { return _RuleActionCommandParams; }
            set { _RuleActionCommandParams = value; }
        }
        public int? RuleActionValueInteger
        {
            get { return _RuleActionValueInteger; }
            set { _RuleActionValueInteger = value; }
        }
        public decimal? RuleActionValueDecimal
        {
            get { return _RuleActionValueDecimal; }
            set { _RuleActionValueDecimal = value; }
        }
        public String RuleActionValueVarchar
        {
            get { return _RuleActionValueVarchar; }
            set { _RuleActionValueVarchar = value; }
        }
        #endregion
    }
}
