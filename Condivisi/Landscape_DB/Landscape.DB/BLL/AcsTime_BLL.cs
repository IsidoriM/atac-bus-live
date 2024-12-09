using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsTime_BLL : BLLBase
    {
        private AcsTime_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsTime_BLL()
        {
            ItemDAL = new AcsTime_DAL();
        }

        public List<AcsTime> AcsTimeGet(int AcsTimeID, string AcsTimeName, string AcsTimeHourStart, string AcsTimeHourEnd,
            //bool? AcsTimeWeekDay1, bool? AcsTimeWeekDay2, bool? AcsTimeWeekDay3, bool? AcsTimeWeekDay4,
            //bool? AcsTimeWeekDay5, bool? AcsTimeWeekDay6, bool? AcsTimeWeekDay7,
            int PageNumber, int PageSize)
        {
            AcsTime _Item = default(AcsTime);
            List<AcsTime> Lista = new List<AcsTime>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsTimeGet(AcsTimeID, AcsTimeName, AcsTimeHourStart, AcsTimeHourEnd,
                    //AcsTimeWeekDay1, AcsTimeWeekDay2, AcsTimeWeekDay3, AcsTimeWeekDay4,
                    //AcsTimeWeekDay5, AcsTimeWeekDay6, AcsTimeWeekDay7,
                    PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsTime();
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

        public int AcsTimeUpd(AcsTime Item)
        {
            return ItemDAL.AcsTimeUpd(Item);
        }

        public int AcsTimeDel(int AcsTimeID)
        {
            return ItemDAL.AcsTimeDel(AcsTimeID);
        }

        AcsTime PopulateFromReader(SqlDataReader dr)
        {
            AcsTime Item = new AcsTime();
            Item.AcsTimeID = Util.NullNumberToZero(dr["AcsTimeID"]);
            Item.AcsTimeName = Util.NullStringToEmpty(dr["AcsTimeName"]);
            Item.AcsTimeHourStart = Util.TimeToHour(Util.NullTimeSpanToDBNull(dr["AcsTimeHourStart"]));
            Item.AcsTimeHourEnd = Util.TimeToHour(Util.NullTimeSpanToDBNull(dr["AcsTimeHourEnd"]));
            Item.AcsTimeWeekDay1 = Util.NullBooleanToNull(dr["AcsTimeWeekDay1"]);
            Item.AcsTimeWeekDay2 = Util.NullBooleanToNull(dr["AcsTimeWeekDay2"]);
            Item.AcsTimeWeekDay3 = Util.NullBooleanToNull(dr["AcsTimeWeekDay3"]);
            Item.AcsTimeWeekDay4 = Util.NullBooleanToNull(dr["AcsTimeWeekDay4"]);
            Item.AcsTimeWeekDay5 = Util.NullBooleanToNull(dr["AcsTimeWeekDay5"]);
            Item.AcsTimeWeekDay6 = Util.NullBooleanToNull(dr["AcsTimeWeekDay6"]);
            Item.AcsTimeWeekDay7 = Util.NullBooleanToNull(dr["AcsTimeWeekDay7"]);
            Item.AcsTimeHoliday = Util.NullBooleanToNull(dr["AcsTimeHoliday"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
