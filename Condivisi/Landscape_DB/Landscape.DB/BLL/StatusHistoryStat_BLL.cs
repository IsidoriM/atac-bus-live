using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class StatusHistoryStat_BLL : BLLBase
    {
        private StatusHistoryStat_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public StatusHistoryStat_BLL()
        {
            ItemDAL = new StatusHistoryStat_DAL();
        }

        public List<StatusHistoryStat> StatusHistoryStatGet(int UserID, int TenantID, StatusHistoryStatParam Params)
        {
            StatusHistoryStat _Item = default(StatusHistoryStat);
            List<StatusHistoryStat> Lista = new List<StatusHistoryStat>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatusHistoryStatGet(UserID, TenantID, Params);
                while (oReader.Read())
                {
                    _Item = new StatusHistoryStat();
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

        public List<StatusHistoryStatList> StatusHistoryStatListGet(int UserID, int TenantID, StatusHistoryStatListParam Params)
        {
            StatusHistoryStatList _Item = default(StatusHistoryStatList);
            List<StatusHistoryStatList> Lista = new List<StatusHistoryStatList>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatusHistoryStatListGet(UserID, TenantID, Params);
                while (oReader.Read())
                {
                    _Item = new StatusHistoryStatList();
                    _Item = PopulateFromReaderList(oReader);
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
        
        StatusHistoryStat PopulateFromReader(SqlDataReader dr)
        {
            StatusHistoryStat Item = new StatusHistoryStat();
            Item.Count = Util.NullNumberToZero(dr["Count"]);
            if (Util.ColumnExists(dr,"AlarmDescr")) Item.AlarmDescr = Util.NullStringToEmpty(dr["AlarmDescr"]);
            if (Util.ColumnExists(dr, "Day")) Item.Day = Util.NullDateTimeToDBNull(dr["Day"]);
            if (Util.ColumnExists(dr, "Month")) Item.Month = Util.NullNumberToZero(dr["Month"]);
            if (Util.ColumnExists(dr, "Year")) Item.Year = Util.NullNumberToZero(dr["Year"]);
            if (Util.ColumnExists(dr, "DeviceName")) Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            if (Util.ColumnExists(dr, "DeviceTypeName")) Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            if (Util.ColumnExists(dr, "DeviceModelName")) Item.DeviceModelName = Util.NullStringToEmpty(dr["DeviceModelName"]);
            if (Util.ColumnExists(dr, "SiteName")) Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            if (Util.ColumnExists(dr, "LocationName")) Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            return Item;
        }

        StatusHistoryStatList PopulateFromReaderList(SqlDataReader dr)
        {
            StatusHistoryStatList Item = new StatusHistoryStatList();
            Item.StatusHistoryDeviceID = Util.NullNumberToZero(dr["StatusHistoryDeviceID"]);
            Item.StatusHistoryAttribID = Util.NullNumberToZero(dr["StatusHistoryAttribID"]);
            Item.StatusHistoryDate = Util.NullDateTimeToMin(dr["StatusHistoryDate"]);
            Item.StatusHistoryEndDate = Util.NullDateTimeToMin(dr["StatusHistoryEndDate"]);
            Item.StatusHistoryID = Util.NullNumberToZero(dr["StatusHistoryID"]);
            Item.StatusHistoryMultiAttribID = Util.NullNumberToZero(dr["StatusHistoryMultiAttribID"]);
            Item.StatusHistoryMultiAttribStateID = Util.NullNumberToZero(dr["StatusHistoryMultiAttribStateID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.AlarmDescr = Util.NullStringToEmpty(dr["AlarmDescr"]);
            Item.DeviceModelName = Util.NullStringToEmpty(dr["DeviceModelName"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            return Item;
        }

    }
}
