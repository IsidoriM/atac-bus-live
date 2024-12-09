using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class StatCount_BLL : BLLBase
    {
        private StatCount_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public StatCount_BLL()
        {
            ItemDAL = new StatCount_DAL();
        }

        public List<StatCount> StatCountGet(int StatCountID, string StatCountEvent, int StatCountDeviceID, int StatCountAttributeID, int PageNumber, int PageSize)
        {
            StatCount _Item = default(StatCount);
            List<StatCount> Lista = new List<StatCount>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatCountGet(StatCountID, StatCountEvent, StatCountDeviceID, StatCountAttributeID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new StatCount();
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

        public int StatCountUpd(StatCount Item)
        {
            return ItemDAL.StatCountUpd(Item);
        }

        public int StatCountEvent(StatCount Item)
        {
            return ItemDAL.StatCountEvent(Item);
        }

        public int StatCountDel(int StatCountID)
        {
            return ItemDAL.StatCountDel(StatCountID);
        }

        public int StatCountSampling()
        {
            return ItemDAL.StatCountSampling();
        }

        StatCount PopulateFromReader(SqlDataReader dr)
        {
            StatCount Item = new StatCount();
            Item.StatCountID = Util.NullNumberToZero(dr["StatCountID"]);
            Item.StatCountTime = Util.DateTimeToSecondToString(Util.NullDateTimeToDBNull(dr["StatCountTime"]));
            Item.StatCountEvent = Util.NullStringToEmpty(dr["StatCountEvent"]);
            Item.StatCountDeviceID = Util.NullNumberToZero(dr["StatCountDeviceID"]);
            Item.StatCountAttributeID = Util.NullNumberToZero(dr["StatCountAttributeID"]);
            Item.StatCountAttributeValue = Util.NullDecimalToZero(dr["StatCountAttributeValue"]);
            Item.StatCountExtraValue = Util.NullDecimalToNull(dr["StatCountExtraValue"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }

        public List<StatCountR> StatCountRGet(StatCountParam Params)
        {
            StatCountR _Item = default(StatCountR);
            List<StatCountR> Lista = new List<StatCountR>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatCountRGet(Params);
                while (oReader.Read())
                {
                    _Item = new StatCountR();
                    _Item = PopulateFromReaderR(oReader);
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

        StatCountR PopulateFromReaderR(SqlDataReader dr)
        {
            StatCountR Item = new StatCountR();
            //Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            //Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.DisplayTime = Util.NullStringToEmpty(dr["DisplayTime"]);
            Item.Count = dr["Count"] != DBNull.Value ? (Decimal?)Convert.ToDecimal(dr["Count"]) : null;
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            return Item;
        }
    }
}
