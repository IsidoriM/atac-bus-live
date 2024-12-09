using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Emma_BLL : BLLBase
    {
        private Emma_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Emma_BLL()
        {
            ItemDAL = new Emma_DAL();
        }

        public int EmmaEventUpd(int StatusID, String TicketCode, bool Close)
        {
            return ItemDAL.EmmaEventUpd(StatusID, TicketCode, Close);
        }

        public EmmaStatusInfo EmmaStatusInfoGet(int StatusID)
        {
            EmmaStatusInfo _Item = default(EmmaStatusInfo);
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.EmmaStatusInfoGet(StatusID);
                if (oReader.Read())
                {
                    _Item = new EmmaStatusInfo();
                    _Item = PopulateFromReaderStatus(oReader);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _Item;
        }

        public EmmaAlarm EmmaAlarmGet(int MultiAttribStateID)
        {
            EmmaAlarm _Item = default(EmmaAlarm);
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.EmmaAlarmGet(MultiAttribStateID);
                if (oReader.Read())
                {
                    _Item = new EmmaAlarm();
                    _Item = PopulateFromReaderAlarm(oReader);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _Item;
        }

        public List<EmmaEvent> EmmaEventGet(int EmmaEventStatusID, bool EmmaEventClosed)
        {
            EmmaEvent _Item = default(EmmaEvent);
            List<EmmaEvent> Lista = new List<EmmaEvent>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.EmmaEventGet(EmmaEventStatusID, EmmaEventClosed);
                while (oReader.Read())
                {
                    _Item = new EmmaEvent();
                    _Item = PopulateFromReaderEvent(oReader);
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

        public EmmaSite EmmaSiteGet(int EmmaSiteSiteID, int EmmaSiteLocationID)
        {
            EmmaSite _Item = default(EmmaSite);
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.EmmaSiteGet(EmmaSiteSiteID, EmmaSiteLocationID);
                if (oReader.Read())
                {
                    _Item = new EmmaSite();
                    _Item = PopulateFromReaderSite(oReader);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _Item;
        }

        EmmaAlarm PopulateFromReaderAlarm(SqlDataReader dr)
        {
            EmmaAlarm Item = new EmmaAlarm();
            Item.EmmaAlarmCdScenario = Util.NullStringToEmpty(dr["EmmaAlarmCdScenario"]);
            Item.EmmaAlarmCdService = Util.NullStringToEmpty(dr["EmmaAlarmCdService"]);
            Item.EmmaAlarmMode = Util.NullNumberToZero(dr["EmmaAlarmMode"]);
            Item.EmmaAlarmMultiAttribStateID = Util.NullNumberToZero(dr["EmmaAlarmMultiAttribStateID"]);
            Item.EmmaOnlyEvent = Util.NullBooleanToFalse(dr["EmmaOnlyEvent"]);
            return Item;
        }

        EmmaEvent PopulateFromReaderEvent(SqlDataReader dr)
        {
            EmmaEvent Item = new EmmaEvent();
            Item.EmmaEventStatusID = Util.NullNumberToZero(dr["EmmaEventStatusID"]);
            Item.EmmaEventClosed = Util.NullBooleanToFalse(dr["EmmaEventClosed"]);
            Item.EmmaTicketCode = Util.NullStringToEmpty(dr["EmmaTicketCode"]);
            return Item;
        }

        EmmaSite PopulateFromReaderSite(SqlDataReader dr)
        {
            EmmaSite Item = new EmmaSite();
            Item.EmmaSiteSiteID = Util.NullNumberToZero(dr["EmmaSiteSiteID"]);
            Item.EmmaSiteLocationID = Util.NullNumberToZero(dr["EmmaSiteLocationID"]);
            Item.EmmaSiteCdBuilding = Util.NullNumberToZero(dr["EmmaSiteCdBuilding"]);
            return Item;
        }

        EmmaStatusInfo PopulateFromReaderStatus(SqlDataReader dr)
        {
            EmmaStatusInfo Item = new EmmaStatusInfo();
            Item.StatusUpdate = Util.NullDateTimeToMin(dr["StatusUpdate"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.DeviceModelName = Util.NullStringToEmpty(dr["DeviceModelName"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.MultiAttribName = Util.NullStringToEmpty(dr["MultiAttribName"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.LocationID = Util.NullNumberToZero(dr["LocationID"]);
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            return Item;
        }

    }
}
