using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsHoliday_BLL : BLLBase
    {
        private AcsHoliday_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsHoliday_BLL()
        {
            ItemDAL = new AcsHoliday_DAL();
        }

        public List<AcsHoliday> AcsHolidayGet(int AcsHolidayID, string AcsHolidayName, int? AcsHolidayYear, int AcsHolidayMonth, int AcsHolidayDay, int SiteID, int PageNumber, int PageSize)
        {
            AcsHoliday _Item = default(AcsHoliday);
            List<AcsHoliday> Lista = new List<AcsHoliday>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsHolidayGet(AcsHolidayID, AcsHolidayName, AcsHolidayYear, AcsHolidayMonth, AcsHolidayDay, SiteID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsHoliday();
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

        public int AcsHolidayUpd(AcsHoliday Item)
        {
            return ItemDAL.AcsHolidayUpd(Item);
        }

        public int AcsHolidayDel(int AcsHolidayID)
        {
            return ItemDAL.AcsHolidayDel(AcsHolidayID);
        }

        AcsHoliday PopulateFromReader(SqlDataReader dr)
        {
            AcsHoliday Item = new AcsHoliday();
            Item.AcsHolidayID = Util.NullNumberToZero(dr["AcsHolidayID"]);
            Item.AcsHolidayName = Util.NullStringToEmpty(dr["AcsHolidayName"]);
            Item.AcsHolidayYear = Util.NullNumberToNull(dr["AcsHolidayYear"]);
            Item.AcsHolidayMonth = Util.NullNumberToZero(dr["AcsHolidayMonth"]);
            Item.AcsHolidayDay = Util.NullNumberToZero(dr["AcsHolidayDay"]);
            Item.AcsHolidayCityID = Util.NullNumberToZero(dr["AcsHolidayCityID"]);
            Item.AcsHolidayTenantID = Util.NullNumberToZero(dr["AcsHolidayTenantID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
