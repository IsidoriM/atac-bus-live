using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class StatValue_BLL : BLLBase
    {
        private StatValue_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public StatValue_BLL()
        {
            ItemDAL = new StatValue_DAL();
        }

        public List<StatValue> StatValueGet(int UserID, int TenantID, StatValueParam Params)
        {
            StatValue _Item = default(StatValue);
            List<StatValue> Lista = new List<StatValue>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatValueGet(UserID, TenantID, Params);
                while (oReader.Read())
                {
                    _Item = new StatValue();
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

        public int StatValueExec(int MaxMonths)
        {
            return ItemDAL.StatValueExec(MaxMonths);
        }

        StatValue PopulateFromReader(SqlDataReader dr)
        {
            StatValue Item = new StatValue();
            Item.ValueTime = Util.NullDateTimeToDBNull(dr["ValueTime"]);
            Item.NumbYear = Util.NullNumberToZero(dr["NumbYear"]);
            Item.NumbTime = Util.NullNumberToZero(dr["NumbTime"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.DisplayTime = Util.NullStringToEmpty(dr["DisplayTime"]);
            Item.Value = dr["Value"] != DBNull.Value ? (Decimal?)Convert.ToDecimal(dr["Value"]) : null;
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.DeviceModelName = Util.NullStringToEmpty(dr["DeviceModelName"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            return Item;
        }
    }
}
