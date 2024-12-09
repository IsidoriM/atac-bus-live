using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class AlarmState_BLL : BLLBase
    {
        private AlarmState_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AlarmState_BLL()
        {
            ItemDAL = new AlarmState_DAL();
        }

        public List<AlarmState> AlarmStateGet(int AlarmStateID)
        {            
            AlarmState _Item = default(AlarmState);
            List<AlarmState> Lista = new List<AlarmState>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AlarmStateGet(AlarmStateID);
                while (oReader.Read())
                {
                    _Item = new AlarmState();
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

        AlarmState PopulateFromReader(SqlDataReader dr)
        {
            AlarmState Item = new AlarmState();
            Item.AlarmStateID = Util.NullNumberToZero(dr["AlarmStateID"]);
            Item.AlarmStateName = Util.NullStringToEmpty(dr["AlarmStateName"]);
            Item.AlarmStateDescr = Util.NullStringToEmpty(dr["AlarmStateDescr"]);
            return Item;
        }

    }
}
