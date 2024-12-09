using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class RuleConditionType
    {
        #region attributes
        int?    _RuleConditionTypeID;
        String  _RuleConditionTypeName;
        String  _RuleConditionTypeDescr;
        int     _RuleConditionTypeDataTypeID;
        #endregion

        #region properties
        public int? RuleConditionTypeID
        {
            get { return _RuleConditionTypeID; }
            set { _RuleConditionTypeID = value; }
        }
        public String RuleConditionTypeName
        {
            get { return _RuleConditionTypeName; }
            set { _RuleConditionTypeName = value; }
        }
        public String RuleConditionTypeDescr
        {
            get { return _RuleConditionTypeDescr; }
            set { _RuleConditionTypeDescr = value; }
        }
        public int RuleConditionTypeDataTypeID
        {
            get { return _RuleConditionTypeDataTypeID; }
            set { _RuleConditionTypeDataTypeID = value; }
        }
        #endregion
    }
}
