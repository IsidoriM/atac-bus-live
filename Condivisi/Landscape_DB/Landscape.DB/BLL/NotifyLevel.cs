using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class NotifyLevel_BLL : BLLBase
    {
        private NotifyLevel_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public NotifyLevel_BLL()
        {
            ItemDAL = new NotifyLevel_DAL();
        }

        public List<NotifyLevel> NotifyLevelGet(int TenantID, int PageNumber, int PageSize)
        {
            NotifyLevel _Item = default(NotifyLevel);
            List<NotifyLevel> Lista = new List<NotifyLevel>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.NotifyLevelGet(TenantID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new NotifyLevel();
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

        public List<NotifyLevelInfo> NotifyLevelInfoGet(int TenantID)
        {
            NotifyLevelInfo _Item = default(NotifyLevelInfo);
            List<NotifyLevelInfo> Lista = new List<NotifyLevelInfo>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.NotifyLevelInfoGet(TenantID);
                while (oReader.Read())
                {
                    _Item = new NotifyLevelInfo();
                    _Item = PopulateFromReaderInfo(oReader);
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

        public int NotifyLevelUpd(int TenantID, NotifyLevelUpdParam Item)
        {
            return ItemDAL.NotifyLevelUpd(TenantID, Item);
        }

        public int NotifyLevelDel(int NotifyLevelID)
        {
            return ItemDAL.NotifyLevelDel(NotifyLevelID);
        }

        NotifyLevel PopulateFromReader(SqlDataReader dr)
        {
            NotifyLevel Item = new NotifyLevel();
            Item.NotifyLevelID = Util.NullNumberToZero(dr["NotifyLevelID"]);
            Item.NotifyLevelName = Util.NullStringToEmpty(dr["NotifyLevelName"]);
            Item.NotifyLevelDescr = Util.NullStringToEmpty(dr["NotifyLevelDescr"]);
            Item.TenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.TenantName = Util.NullStringToEmpty(dr["TenantName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            Item.LevelLocations = Util.NullStringToEmpty(dr["LevelLocations"]);
            return Item;
        }

        NotifyLevelInfo PopulateFromReaderInfo(SqlDataReader dr)
        {
            NotifyLevelInfo Item = new NotifyLevelInfo();
            Item.NotifyLevelID = Util.NullNumberToZero(dr["NotifyLevelID"]);
            Item.NotifyLevelName = Util.NullStringToEmpty(dr["NotifyLevelName"]);
            Item.Actions = Util.NullStringToEmpty(dr["Actions"]);
            return Item;
        }
    }
}
