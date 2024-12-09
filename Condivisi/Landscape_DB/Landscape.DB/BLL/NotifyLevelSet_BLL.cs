using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class NotifyLevelSet_BLL : BLLBase
    {
        private NotifyLevelSet_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public NotifyLevelSet_BLL()
        {
            ItemDAL = new NotifyLevelSet_DAL();
        }

        public List<NotifyLevelSet> NotifyLevelSetGet(int TenantID, int NotifyLevelSetID, int DeviceID, int SiteID, int LocationID, int PageNumber, int PageSize, String DeviceName, String MultiAttribName)
        {
            NotifyLevelSet _Item = default(NotifyLevelSet);
            List<NotifyLevelSet> Lista = new List<NotifyLevelSet>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.NotifyLevelSetGet(TenantID, NotifyLevelSetID, DeviceID, SiteID, LocationID, PageNumber, PageSize, DeviceName, MultiAttribName);
                while (oReader.Read())
                {
                    _Item = new NotifyLevelSet();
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

        public List<NotifyEdgeDevice> NotifyEdgeDeviceGet()
        {
            NotifyEdgeDevice _Item = default(NotifyEdgeDevice);
            List<NotifyEdgeDevice> Lista = new List<NotifyEdgeDevice>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.NotifyEdgeDeviceGet();
                while (oReader.Read())
                {
                    _Item = new NotifyEdgeDevice();
                    _Item = PopulateFromReaderEdgeDevice(oReader);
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

        public List<NotifyEdgeUser> NotifyEdgeUsersGet(int NotifyGroupID)
        {
            NotifyEdgeUser _Item = default(NotifyEdgeUser);
            List<NotifyEdgeUser> Lista = new List<NotifyEdgeUser>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.NotifyEdgeUsersGet(NotifyGroupID);
                while (oReader.Read())
                {
                    _Item = new NotifyEdgeUser();
                    _Item = PopulateFromReaderNotifyEdgeUser(oReader);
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

        public int NotifyLevelSetUpd(NotifyLevelSet Item)
        {
            return ItemDAL.NotifyLevelSetUpd(Item);
        }

        public int NotifyLevelSetChk(NotifyLevelSet Item)
        {
            return ItemDAL.NotifyLevelSetChk(Item);
        }   

        public int NotifyLevelSetDel(int NotifyLevelSetID)
        {
            return ItemDAL.NotifyLevelSetDel(NotifyLevelSetID);
        }

        public int NotifyLevelSetFill(int DefaultLevelID)
        {
            return ItemDAL.NotifyLevelSetFill(DefaultLevelID);
        }

        NotifyEdgeUser PopulateFromReaderNotifyEdgeUser(SqlDataReader dr)
        {
            NotifyEdgeUser Item = new NotifyEdgeUser();
            Item.UserName = Util.NullStringToEmpty(dr["UserName"]);
            Item.UserNotifySms = Util.NullStringToEmpty(dr["UserNotifySms"]);
            return Item;
        }

        NotifyEdgeDevice PopulateFromReaderEdgeDevice(SqlDataReader dr)
        {
            NotifyEdgeDevice Item = new NotifyEdgeDevice();
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.AttribID = Util.NullNumberToZero(dr["AttribID"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.LocationID = Util.NullNumberToZero(dr["LocationID"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.MultiAttribStateID = Util.NullNumberToZero(dr["MultiAttribStateID"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            return Item;
        }

        NotifyLevelSet PopulateFromReader(SqlDataReader dr)
        {
            NotifyLevelSet Item = new NotifyLevelSet();
            Item.NotifyLevelSetID = Util.NullNumberToZero(dr["NotifyLevelSetID"]);
            Item.NotifyLevelSetDeviceID = Util.NullNumberToZero(dr["NotifyLevelSetDeviceID"]);
            Item.NotifyLevelSetMultiAttribID = Util.NullNumberToZero(dr["NotifyLevelSetMultiAttribID"]);
            Item.NotifyLevelSetMultiAttribStateID = Util.NullNumberToZero(dr["NotifyLevelSetMultiAttribStateID"]);
            Item.NotifyLevelSetLevelID = Util.NullNumberToZero(dr["NotifyLevelSetLevelID"]);
            Item.NotifyLevelName = Util.NullStringToEmpty(dr["NotifyLevelName"]);
            Item.MultiAttribName = Util.NullStringToEmpty(dr["MultiAttribName"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.LocationID = Util.NullNumberToZero(dr["LocationID"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.NotifyLevelSetDelay = Util.NullNumberToZero(dr["NotifyLevelSetDelay"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
