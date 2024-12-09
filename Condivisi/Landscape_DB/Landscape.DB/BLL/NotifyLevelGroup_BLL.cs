using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class NotifyLevelGroup_BLL : BLLBase
    {
        private NotifyLevelGroup_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public NotifyLevelGroup_BLL()
        {
            ItemDAL = new NotifyLevelGroup_DAL();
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

        public int NotifyLevelGroupDelAll(int TenantID, int NotifyLevelID)
        {
            return ItemDAL.NotifyLevelGroupDelAll(TenantID, NotifyLevelID);
        }

        public int NotifyLevelGroupAdd(int TenantID, int LevelID, NotifyLevelGroupAddParam param)
        {
            return ItemDAL.NotifyLevelGroupAdd(TenantID, LevelID, param);
        }

        NotifyLevelGroup PopulateFromReader(SqlDataReader dr)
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
