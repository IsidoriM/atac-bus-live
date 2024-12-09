using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class AcsAccess_BLL : BLLBase
    {
        private AcsAccess_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsAccess_BLL()
        {
            ItemDAL = new AcsAccess_DAL();
        }

        public List<AcsAccess> AcsAccessGet(int UserID, AcsAccessGetParam Param)
        {
            AcsAccess _Item = default(AcsAccess);
            List<AcsAccess> Lista = new List<AcsAccess>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsAccessGet(UserID, Param);
                while (oReader.Read())
                {
                    _Item = new AcsAccess();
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

        public List<AcsActiveGate> AcsAuthActiveGateGet(int PmlDeviceID)
        {
            AcsActiveGate _Item = default(AcsActiveGate);
            List<AcsActiveGate> Lista = new List<AcsActiveGate>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsAuthActiveGateGet(PmlDeviceID);
                while (oReader.Read())
                {
                    _Item = new AcsActiveGate();
                    _Item = PopulateFromReaderGate(oReader);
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

        public List<AcsEvent> AcsEventGet()
        {
            AcsEvent _Item = default(AcsEvent);
            List<AcsEvent> Lista = new List<AcsEvent>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsEventGet();

                while (oReader.Read())
                {
                    _Item = new AcsEvent();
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

        public int AcsAccessAuthGet(int DeviceID, String GroupID, String AcsBadgeCode, String AcsAccessNotes, int SkipInsert, ref DateTime? FreeAccessEnd)
        {
            return ItemDAL.AcsAccessAuthGet(DeviceID, GroupID, AcsBadgeCode, AcsAccessNotes, SkipInsert, ref FreeAccessEnd);
        }

        public int AcsAccessAdd(AcsAccessAdd Item)
        {
            return ItemDAL.AcsAccessAdd(Item);
        }

        AcsAccess PopulateFromReader(SqlDataReader dr)
        {
            AcsAccess Item = new AcsAccess();

            if(Item.AcsAccessDate != null)
                Item.AcsAccessDate = Util.NullDateTimeToMin(dr["AcsAccessDate"]);

            Item.AcsEventName = Util.NullStringToEmpty(dr["AcsEventName"]);
            Item.AcsEventID = Util.NullNumberToZero(dr["AcsEventID"]);
            Item.AcsBadgeTypeName = Util.NullStringToEmpty(dr["AcsBadgeTypeName"]);
            Item.AcsBadgeCode = Util.NullStringToEmpty(dr["AcsBadgeCode"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.AcsUser = Util.NullStringToEmpty(dr["AcsUser"]);
            Item.AcsBadgeSN = Util.NullStringToEmpty(dr["AcsBadgeSN"]);
            Item.AcsAccessNotes = Util.NullStringToEmpty(dr["AcsAccessNotes"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            Item.ColorBg = Util.NullStringToEmpty(dr["ColorBg"]);
            Item.ColorMarker = Util.NullStringToEmpty(dr["ColorMarker"]);
            Item.ColorText = Util.NullStringToEmpty(dr["ColorText"]);
            return Item;
        }

        AcsEvent PopulateFromReaderEvent(SqlDataReader dr)
        {
            AcsEvent Item = new AcsEvent();
            Item.AcsEventName = Util.NullStringToEmpty(dr["AcsEventName"]);
            Item.AcsEventID = Util.NullNumberToZero(dr["AcsEventID"]);
            return Item;
        }

        AcsActiveGate PopulateFromReaderGate(SqlDataReader dr)
        {
            AcsActiveGate Item = new AcsActiveGate();
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.HWDeviceID = Util.NullStringToEmpty(dr["HWDeviceID"]);
            Item.HWGroupID = Util.NullStringToEmpty(dr["HWGroupID"]);
            Item.AcsBadgeSN = Util.NullStringToEmpty(dr["AcsBadgeSN"]);
            Item.AcsBadgeCode = Util.NullStringToEmpty(dr["AcsBadgeCode"]);
            Item.AcsUserID = Util.NullNumberToZero(dr["AcsUserID"]);
            Item.AcsUserFullName = Util.NullStringToEmpty(dr["AcsUserFullName"]);
            Item.DeviceParentID = Util.NullNumberToZero(dr["DeviceParentID"]);
            return Item;
        }

        public List<AcsAreaAccess> AcsAreaAccessGet(int userID, AcsAreaAccessGetParam param)
        {
            AcsAreaAccess _Item = default(AcsAreaAccess);
            List<AcsAreaAccess> Lista = new List<AcsAreaAccess>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsAreaAccessGet(userID, param);
                while (oReader.Read())
                {
                    _Item = new AcsAreaAccess();
                    _Item = PopulateFromReaderArea(oReader);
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

        AcsAreaAccess PopulateFromReaderArea(SqlDataReader dr)
        {
            AcsAreaAccess Item = new AcsAreaAccess();

            if (Item.AcsAccessDate != null)
                Item.AcsAccessDate = Util.NullDateTimeToMin(dr["AcsAccessDate"]);
            Item.AcsUserName = Util.NullStringToEmpty(dr["AcsUserName"]);
            Item.AcsUserLastName = Util.NullStringToEmpty(dr["AcsUserLastName"]);
            Item.AcsUserID = Util.NullNumberToZero(dr["AcsUserID"]);
            Item.AcsBadgeCode = Util.NullStringToEmpty(dr["AcsBadgeCode"]);
           
            Item.AcsAreaID = Util.NullNumberToZero(dr["AcsAreaID"]);
            Item.AcsAreaName = Util.NullStringToEmpty(dr["AcsAreaName"]);
            Item.AcsAreaIsOutside = Util.NullBooleanToFalse(dr["AcsAreaIsOutside"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
