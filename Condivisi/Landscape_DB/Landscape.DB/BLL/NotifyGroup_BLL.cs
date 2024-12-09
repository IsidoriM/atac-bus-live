using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class NotifyGroup_BLL : BLLBase
    {
        private NotifyGroup_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public NotifyGroup_BLL()
        {
            ItemDAL = new NotifyGroup_DAL();
        }

        public List<NotifyGroup> NotifyGroupGet(int TenantID, int PageNumber, int PageSize)
        {
            NotifyGroup _Item = default(NotifyGroup);
            List<NotifyGroup> Lista = new List<NotifyGroup>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.NotifyGroupGet(TenantID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new NotifyGroup();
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

        public List<NotifyLevelGroup> NotifyLevelGroupGet(int TenantID, int NotifyLevelID)
        {
            NotifyLevelGroup _Item = default(NotifyLevelGroup);
            List<NotifyLevelGroup> Lista = new List<NotifyLevelGroup>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.NotifyLevelGroupGet(TenantID, NotifyLevelID);
                while (oReader.Read())
                {
                    _Item = new NotifyLevelGroup();
                    _Item = PopulateFromReaderLevelGroup(oReader);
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
        public int NotifyGroupUpd(int TenantID, NotifyGroup Item)
        {
            return ItemDAL.NotifyGroupUpd(TenantID, Item);
        }

        public int NotifyGroupDel(int NotifyGroupID)
        {
            return ItemDAL.NotifyGroupDel(NotifyGroupID);
        }
        NotifyGroup PopulateFromReader(SqlDataReader dr)
        {
            NotifyGroup Item = new NotifyGroup();
            Item.NotifyGroupID = Util.NullNumberToZero(dr["NotifyGroupID"]);
            Item.NotifyGroupName = Util.NullStringToEmpty(dr["NotifyGroupName"]);
            Item.NotifyGroupDescr = Util.NullStringToEmpty(dr["NotifyGroupDescr"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            return Item;
        }

        NotifyLevelGroup PopulateFromReaderLevelGroup(SqlDataReader dr)
        {
            NotifyLevelGroup Item = new NotifyLevelGroup();
            Item.NotifyLevelID = Util.NullNumberToZero(dr["NotifyLevelID"]);
            Item.NotifyLevelName = Util.NullStringToEmpty(dr["NotifyLevelName"]);
            Item.NotifyLevelDescr = Util.NullStringToEmpty(dr["NotifyLevelDescr"]);
            Item.NotifyGroupID = Util.NullNumberToZero(dr["NotifyGroupID"]);
            Item.NotifyGroupName = Util.NullStringToEmpty(dr["NotifyGroupName"]);
            Item.TenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.TenantName = Util.NullStringToEmpty(dr["TenantName"]);
            Item.Actions = Util.NullStringToEmpty(dr["Actions"]);
            return Item;
        }
    }
}
