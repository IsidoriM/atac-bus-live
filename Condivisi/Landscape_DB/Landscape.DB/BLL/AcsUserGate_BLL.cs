using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsUserGate_BLL : BLLBase
    {
        private AcsUserGate_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsUserGate_BLL()
        {
            ItemDAL = new AcsUserGate_DAL();
        }

        public List<AcsUserGate> AcsUserGateGet(int AcsUserID, int AcsBadgeID, string AcsBadgeCode, string AcsBadgeSN/*, int PageNumber, int PageSize*/)
        {
            AcsUserGate _Item = default(AcsUserGate);
            List<AcsUserGate> Lista = new List<AcsUserGate>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsUserGateGet(AcsUserID, AcsBadgeID, AcsBadgeCode, AcsBadgeSN/*, PageNumber, PageSize*/);
                while (oReader.Read())
                {
                    _Item = new AcsUserGate();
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

        public List<AcsUserGatePml> AcsUserGatePmlGet(int DeviceParentID)
        {
            AcsUserGatePml _Item = default(AcsUserGatePml);
            List<AcsUserGatePml> Lista = new List<AcsUserGatePml>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsUserGatePmlGet(DeviceParentID);
                while (oReader.Read())
                {
                    _Item = new AcsUserGatePml();
                    _Item = PopulateFromReaderPml(oReader);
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

        AcsUserGatePml PopulateFromReaderPml(SqlDataReader dr)
        {
            AcsUserGatePml Item = new AcsUserGatePml();
            Item.AcsBadgeID = Util.NullNumberToZero(dr["AcsBadgeID"]);
            Item.AcsBadgeTypeID = Util.NullNumberToZero(dr["AcsBadgeTypeID"]);
            Item.AcsBadgeCode = Util.NullStringToEmpty(dr["AcsBadgeCode"]);
            Item.AcsBadgeCode2 = Util.NullStringToEmpty(dr["AcsBadgeCode2"]);
            Item.AcsBadgeSN = Util.NullStringToEmpty(dr["AcsBadgeSN"]);

            Item.AcsUserID = Util.NullNumberToZero(dr["AcsUserID"]);
            Item.AcsUserName = Util.NullStringToEmpty(dr["AcsUserName"]);

            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);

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

            if (Util.ColumnExists(dr, "AcsUserBadgeRevalHours"))
                Item.AcsUserBadgeRevalHours = Util.NullNumberToZero(dr["AcsUserBadgeRevalHours"]);

            return Item;
        }

        AcsUserGate PopulateFromReader(SqlDataReader dr)
        {
            AcsUserGate Item = new AcsUserGate();
            Item.AcsBadgeID = Util.NullNumberToZero(dr["AcsBadgeID"]);
            Item.AcsBadgeCode = Util.NullStringToEmpty(dr["AcsBadgeCode"]);
            Item.AcsBadgeSN = Util.NullStringToEmpty(dr["AcsBadgeSN"]);

            Item.AcsUserID = Util.NullNumberToZero(dr["AcsUserID"]);
            Item.AcsUserName = Util.NullStringToEmpty(dr["AcsUserName"]);
            Item.AcsUserLastName = Util.NullStringToEmpty(dr["AcsUserLastName"]);
            Item.AcsUserEmail = Util.NullStringToEmpty(dr["AcsUserEmail"]);

            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);

            Item.LocationID = Util.NullNumberToZero(dr["LocationID"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);

            Item.AcsCategoryID = Util.NullNumberToZero(dr["AcsCategoryID"]);
            Item.AcsCategoryName = Util.NullStringToEmpty(dr["AcsCategoryName"]);

            Item.AcsGateGroupID = Util.NullNumberToZero(dr["AcsGateGroupID"]);
            Item.AcsGateGroupName = Util.NullStringToEmpty(dr["AcsGateGroupName"]);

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

            //Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            //Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
