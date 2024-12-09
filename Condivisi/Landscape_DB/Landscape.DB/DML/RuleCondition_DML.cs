using System;
using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class RuleCondition
    {
        #region attributes
        int?    _RuleConditionID;
        int     _RuleConditionRuleConditionTypeID;
        int?    _RuleConditionRuleID;
        int     _RuleConditionDeviceID;
        int     _RuleConditionAttribID;
        int?    _RuleConditionMultiAttribStateID;
        int?    _RuleConditionIntValue;
        int?    _RuleConditionIntMin;
        int?    _RuleConditionIntMax;
        decimal _RuleConditionDecimalValue;
        decimal _RuleConditionDecimalMin;
        decimal _RuleConditionDecimalMax;
        String  _RuleConditionVarcharValue;
        int     _AttribValueTypeID;
        int     _DeviceDeviceModelID;
        #endregion

        #region properties
        public int? RuleConditionID
        {
            get { return _RuleConditionID; }
            set { _RuleConditionID = value; }
        }
        public int RuleConditionRuleConditionTypeID
        {
            get { return _RuleConditionRuleConditionTypeID; }
            set { _RuleConditionRuleConditionTypeID = value; }
        }
        public int? RuleConditionRuleID
        {
            get { return _RuleConditionRuleID; }
            set { _RuleConditionRuleID = value; }
        }
        public int RuleConditionDeviceID
        {
            get { return _RuleConditionDeviceID; }
            set { _RuleConditionDeviceID = value; }
        }
        public int RuleConditionAttribID
        {
            get { return _RuleConditionAttribID; }
            set { _RuleConditionAttribID = value; }
        }
        public int? RuleConditionMultiAttribStateID
        {
            get { return _RuleConditionMultiAttribStateID; }
            set { _RuleConditionMultiAttribStateID = value; }
        }
        public int? RuleConditionIntValue
        {
            get { return _RuleConditionIntValue; }
            set { _RuleConditionIntValue = value; }
        }
        public int? RuleConditionIntMin
        {
            get { return _RuleConditionIntMin; }
            set { _RuleConditionIntMin = value; }
        }
        public int? RuleConditionIntMax
        {
            get { return _RuleConditionIntMax; }
            set { _RuleConditionIntMax = value; }
        }
        public decimal RuleConditionDecimalValue
        {
            get { return _RuleConditionDecimalValue; }
            set { _RuleConditionDecimalValue = value; }
        }
        public decimal RuleConditionDecimalMin
        {
            get { return _RuleConditionDecimalMin; }
            set { _RuleConditionDecimalMin = value; }
        }
        public decimal RuleConditionDecimalMax
        {
            get { return _RuleConditionDecimalMax; }
            set { _RuleConditionDecimalMax = value; }
        }
        public String RuleConditionVarcharValue
        {
            get { return _RuleConditionVarcharValue; }
            set { _RuleConditionVarcharValue = value; }
        }
        public int ValueTypeDataTypeID
        {
            get { return _AttribValueTypeID; }
            set { _AttribValueTypeID = value; }
        }
        public int DeviceDeviceModelID
        {
            get { return _DeviceDeviceModelID; }
            set { _DeviceDeviceModelID = value; }
        }
        
        #endregion
    }
}
