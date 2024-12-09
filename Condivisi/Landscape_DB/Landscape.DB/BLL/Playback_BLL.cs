using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Playback_BLL : BLLBase
    {
        private Playback_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Playback_BLL()
        {
            ItemDAL = new Playback_DAL();
        }

        public PlaybackAlarmInfo StatusHistoryPlaybackInfoGet(int StatusHistoryID)
        {
            PlaybackAlarmInfo _Item = default(PlaybackAlarmInfo);
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatusHistoryPlaybackInfoGet(StatusHistoryID);
                while (oReader.Read())
                {
                    _Item = new PlaybackAlarmInfo();
                    _Item = PopulateFromReader(oReader);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _Item;
        }

        PlaybackAlarmInfo PopulateFromReader(SqlDataReader dr)
        {
            PlaybackAlarmInfo Item = new PlaybackAlarmInfo();
            Item.StatusHistoryID = Util.NullNumberToZero(dr["StatusHistoryID"]);
            Item.StatusHistoryDate = Util.NullDateTimeToMin(dr["StatusHistoryDate"]);
            Item.AttribID = Util.NullNumberToZero(dr["AttribID"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.MultiAttribStateID = Util.NullNumberToZero(dr["MultiAttribStateID"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.CameraCount = Util.NullNumberToZero(dr["CameraCount"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.DeviceTypeID = Util.NullNumberToZero(dr["DeviceTypeID"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.StatePriorityColorBg = Util.NullStringToEmpty(dr["StatePriorityColorBg"]);
            Item.StatePriorityColorText = Util.NullStringToEmpty(dr["StatePriorityColorText"]);
            return Item;
        }
    }
}
