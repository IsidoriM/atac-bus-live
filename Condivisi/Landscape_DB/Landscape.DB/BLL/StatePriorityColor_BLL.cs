using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class StatePriorityColor_BLL : BLLBase
    {
        private StatePriorityColor_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public StatePriorityColor_BLL()
        {
            ItemDAL = new StatePriorityColor_DAL();
        }

        public List<StatePriorityColor> StatePriorityColorGet(int UserID, int StatePriorityColorID, int PageNumber, int PageSize, String StatePriorityName)
        {
            StatePriorityColor _Item = default(StatePriorityColor);
            List<StatePriorityColor> Lista = new List<StatePriorityColor>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatePriorityColorGet(StatePriorityColorID, PageNumber, PageSize, StatePriorityName);
                while (oReader.Read())
                {
                    _Item = new StatePriorityColor();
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

        public int StatePriorityColorUpd(StatePriorityColor Item)
        {
            return ItemDAL.StatePriorityColorUpd(Item);
        }

        public int StatePriorityColorDel(int StatePriorityColorID)
        {
            return ItemDAL.StatePriorityColorDel(StatePriorityColorID);
        }

        StatePriorityColor PopulateFromReader(SqlDataReader dr)
        {
            StatePriorityColor Item = new StatePriorityColor();
            Item.StatePriorityColorID = Util.NullNumberToZero(dr["StatePriorityColorID"]);
            Item.StatePriorityColorIsArea = Util.NullBooleanToFalse(dr["StatePriorityColorIsArea"]);
            Item.StatePriorityColorAreaAlarm = Util.NullBooleanToFalse(dr["StatePriorityColorAreaAlarm"]);
            Item.StatePriorityColorStatePriorityID = Util.NullNumberToZero(dr["StatePriorityColorStatePriorityID"]);
            Item.StatePriorityColorAlarmStateID = Util.NullNumberToZero(dr["StatePriorityColorAlarmStateID"]);
            Item.StatePriorityColorText = Util.NullStringToEmpty(dr["StatePriorityColorText"]);
            Item.StatePriorityColorBg = Util.NullStringToEmpty(dr["StatePriorityColorBg"]);
            Item.StatePriorityColorMarker = Util.NullStringToEmpty(dr["StatePriorityColorMarker"]);
            Item.StatePriorityName = Util.NullStringToEmpty(dr["StatePriorityName"]);
            Item.AlarmStateName = Util.NullStringToEmpty(dr["AlarmStateName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
