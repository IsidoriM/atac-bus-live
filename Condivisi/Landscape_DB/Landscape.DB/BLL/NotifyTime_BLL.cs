using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class NotifyTime_BLL : BLLBase
    {
        private NotifyTime_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public NotifyTime_BLL()
        {
            ItemDAL = new NotifyTime_DAL();
        }

        public List<NotifyTime> NotifyTimeGet(int NotifyTimeID, string NotifyTimeName, string NotifyTimeHourStart, string NotifyTimeHourEnd,
            int PageNumber, int PageSize)
        {
            NotifyTime _Item = default(NotifyTime);
            List<NotifyTime> Lista = new List<NotifyTime>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.NotifyTimeGet(NotifyTimeID, NotifyTimeName, NotifyTimeHourStart, NotifyTimeHourEnd, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new NotifyTime();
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

        public int NotifyTimeUpd(NotifyTime Item)
        {
            return ItemDAL.NotifyTimeUpd(Item);
        }

        public int NotifyTimeDel(int NotifyTimeID)
        {
            return ItemDAL.NotifyTimeDel(NotifyTimeID);
        }

        NotifyTime PopulateFromReader(SqlDataReader dr)
        {
            NotifyTime Item = new NotifyTime();
            Item.NotifyTimeID = Util.NullNumberToZero(dr["NotifyTimeID"]);
            Item.NotifyTimeName = Util.NullStringToEmpty(dr["NotifyTimeName"]);
            Item.NotifyTimeHourStart = Util.TimeToHour(Util.NullTimeSpanToDBNull(dr["NotifyTimeHourStart"]));
            Item.NotifyTimeHourEnd = Util.TimeToHour(Util.NullTimeSpanToDBNull(dr["NotifyTimeHourEnd"]));
            Item.NotifyTimeWeekDay1 = Util.NullBooleanToNull(dr["NotifyTimeWeekDay1"]);
            Item.NotifyTimeWeekDay2 = Util.NullBooleanToNull(dr["NotifyTimeWeekDay2"]);
            Item.NotifyTimeWeekDay3 = Util.NullBooleanToNull(dr["NotifyTimeWeekDay3"]);
            Item.NotifyTimeWeekDay4 = Util.NullBooleanToNull(dr["NotifyTimeWeekDay4"]);
            Item.NotifyTimeWeekDay5 = Util.NullBooleanToNull(dr["NotifyTimeWeekDay5"]);
            Item.NotifyTimeWeekDay6 = Util.NullBooleanToNull(dr["NotifyTimeWeekDay6"]);
            Item.NotifyTimeWeekDay7 = Util.NullBooleanToNull(dr["NotifyTimeWeekDay7"]);
            Item.NotifyTimeHoliday = Util.NullBooleanToNull(dr["NotifyTimeHoliday"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
