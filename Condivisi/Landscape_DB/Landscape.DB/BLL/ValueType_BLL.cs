using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class ValueType_BLL : BLLBase
    {
        private ValueType_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public ValueType_BLL()
        {
            ItemDAL = new ValueType_DAL();
        }

        public List<DML.ValueType> ValueTypeGet(int ValueTypeID, int PageNumber, int PageSize, String ValueTypeName)
        {
            DML.ValueType _Item = default(DML.ValueType);
            List<DML.ValueType> Lista = new List<DML.ValueType>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ValueTypeGet(ValueTypeID, PageNumber, PageSize, ValueTypeName);
                while (oReader.Read())
                {
                    _Item = new DML.ValueType();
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

        public int ValueTypeUpd(DML.ValueType Item)
        {
            return ItemDAL.ValueTypeUpd(Item);
        }

        public int ValueTypeDel(int ValueTypeID)
        {
            return ItemDAL.ValueTypeDel(ValueTypeID);
        }

        DML.ValueType PopulateFromReader(SqlDataReader dr)
        {
            DML.ValueType Item = new DML.ValueType();
            Item.ValueTypeID = Util.NullNumberToZero(dr["ValueTypeID"]);
            Item.ValueTypeName = Util.NullStringToEmpty(dr["ValueTypeName"]);
            Item.ValueTypeDescr = Util.NullStringToEmpty(dr["ValueTypeDescr"]);
            Item.ValueTypeFormat = Util.NullStringToEmpty(dr["ValueTypeFormat"]);
            Item.ValueTypeSymbol = Util.NullStringToEmpty(dr["ValueTypeSymbol"]);
            Item.ValueTypeDataTypeID = Util.NullNumberToZero(dr["ValueTypeDataTypeID"]);
            Item.ValueTypeRegEx = Util.NullStringToEmpty(dr["ValueTypeRegEx"]);
            Item.ValueTypeTrue = Util.NullStringToEmpty(dr["ValueTypeTrue"]);
            Item.ValueTypeFalse = Util.NullStringToEmpty(dr["ValueTypeFalse"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
