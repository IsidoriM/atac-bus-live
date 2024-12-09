using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class AttribAssign_BLL : BLLBase
    {
        private AttribAssign_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AttribAssign_BLL()
        {
            ItemDAL = new AttribAssign_DAL();
        }

        public List<AttribAssign> AttribAssignGet(int AttribAssignID, int PageNumber, int PageSize, String AttribName, String DeviceTypeName, String DeviceModelName)
        {
            AttribAssign _Item = default(AttribAssign);
            List<AttribAssign> Lista = new List<AttribAssign>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AttribAssignGet(AttribAssignID, PageNumber, PageSize, AttribName, DeviceTypeName, DeviceModelName);
                while (oReader.Read())
                {
                    _Item = new AttribAssign();
                    _Item = PopulateFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public List<AttribAssignDeviceModel> AttribAssignDeviceModelGet(int DeviceModelID, int HidePML)
        {
            AttribAssignDeviceModel _Item = default(AttribAssignDeviceModel);
            List<AttribAssignDeviceModel> Lista = new List<AttribAssignDeviceModel>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AttribAssignDeviceModelGet(DeviceModelID, HidePML);
                while (oReader.Read())
                {
                    _Item = new AttribAssignDeviceModel();
                    _Item = PopulateModelFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public List<AttribAssignDeviceModel> AttribAssignDeviceTypeGet(int DeviceTypeID, int HidePML)
        {
            AttribAssignDeviceModel _Item = default(AttribAssignDeviceModel);
            List<AttribAssignDeviceModel> Lista = new List<AttribAssignDeviceModel>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AttribAssignDeviceTypeGet(DeviceTypeID, HidePML);
                while (oReader.Read())
                {
                    _Item = new AttribAssignDeviceModel();
                    _Item = PopulateModelFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public int AttribAssignUpd(AttribAssign Item)
        {
            return ItemDAL.AttribAssignUpd(Item);
        }

        public int AttribAssignDel(int AttribAssignID)
        {
            return ItemDAL.AttribAssignDel(AttribAssignID);
        }

        AttribAssign PopulateFromReader(SqlDataReader dr)
        {
            AttribAssign Item = new AttribAssign();
            Item.AttribAssignID = Util.NullNumberToZero(dr["AttribAssignID"]);
            Item.AttribAssignAttribID = Util.NullNumberToZero(dr["AttribAssignAttribID"]);
            Item.AttribAssignDeviceModelID = Util.NullNumberToZero(dr["AttribAssignDeviceModelID"]);
            Item.AttribAssignDeviceTypeID = Util.NullNumberToZero(dr["AttribAssignDeviceTypeID"]);
            Item.AttribAssignValueMandatory = Util.NullBooleanToFalse(dr["AttribAssignValueMandatory"]);
            Item.AttribAssignValueNullable = Util.NullBooleanToFalse(dr["AttribAssignValueNullable"]);
            Item.AttribAssignToolTip = Util.NullBooleanToFalse(dr["AttribAssignToolTip"]);
            Item.AttribAssignToolTipOrder = Util.NullByteToZero(dr["AttribAssignToolTipOrder"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.DeviceModelName = Util.NullStringToEmpty(dr["DeviceModelName"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }

        AttribAssignDeviceModel PopulateModelFromReader(SqlDataReader dr)
        {
            AttribAssignDeviceModel Item = new AttribAssignDeviceModel();
            Item.AttribAssignID = Util.NullNumberToZero(dr["AttribAssignID"]);
            Item.AttribAssignAttribID = Util.NullNumberToZero(dr["AttribAssignAttribID"]);
            Item.AttribAssignDeviceModelID = Util.NullNumberToZero(dr["AttribAssignDeviceModelID"]);
            Item.AttribAssignDeviceTypeID = Util.NullNumberToZero(dr["AttribAssignDeviceTypeID"]);
            Item.AttribAssignValueMandatory = Util.NullBooleanToFalse(dr["AttribAssignValueMandatory"]);
            Item.AttribAssignValueNullable = Util.NullBooleanToFalse(dr["AttribAssignValueNullable"]);
            Item.AttribAssignToolTip = Util.NullBooleanToFalse(dr["AttribAssignToolTip"]);
            Item.AttribAssignToolTipOrder = Util.NullByteToZero(dr["AttribAssignToolTipOrder"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.AttribID = Util.NullNumberToZero(dr["AttribID"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.AttribDescr = Util.NullStringToEmpty(dr["AttribDescr"]);

            if (Util.ColumnExists(dr, "DeviceModelID"))
                Item.DeviceModelID = Util.NullNumberToZero(dr["DeviceModelID"]);

            if (Util.ColumnExists(dr, "DeviceTypeID"))
                Item.DeviceTypeID = Util.NullNumberToZero(dr["DeviceTypeID"]);

            if (Util.ColumnExists(dr, "AttribValueStat"))
                Item.AttribValueStat = Util.NullBooleanToFalse(dr["AttribValueStat"]);

            Item.AttribValueTypeID = Util.NullNumberToZero(dr["AttribValueTypeID"]);
            Item.AttribMultiAttribID = Util.NullNumberToZero(dr["AttribMultiAttribID"]);
            Item.AttribValueTextMaxLength = Util.NullNumberToZero(dr["AttribValueTextMaxLength"]);
            Item.AttribFromPML = Util.NullBooleanToFalse(dr["AttribFromPML"]);
            Item.ValueTypeName = Util.NullStringToEmpty(dr["ValueTypeName"]);
            Item.ValueTypeFormat = Util.NullStringToEmpty(dr["ValueTypeFormat"]);
            Item.ValueTypeSymbol = Util.NullStringToEmpty(dr["ValueTypeSymbol"]);
            Item.ValueTypeDataTypeID = Util.NullNumberToZero(dr["ValueTypeDataTypeID"]);
            Item.ValueTypeRegEx = Util.NullStringToEmpty(dr["ValueTypeRegEx"]);
            Item.ValueTypeTrue = Util.NullStringToEmpty(dr["ValueTypeTrue"]);
            Item.ValueTypeFalse = Util.NullStringToEmpty(dr["ValueTypeFalse"]);
            return Item;
        }
    }
}
