using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class NotifyAction_BLL : BLLBase
    {
        private NotifyAction_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public NotifyAction_BLL()
        {
            ItemDAL = new NotifyAction_DAL();
        }

        public List<NotifyAction> NotifyActionGet()
        {
            NotifyAction _Item = default(NotifyAction);
            List<NotifyAction> Lista = new List<NotifyAction>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.NotifyActionGet();
                while (oReader.Read())
                {
                    _Item = new NotifyAction();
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

        public List<NotifyAction> NotifyActionLevelGet(int NotifyLevelID)
        {
            NotifyAction _Item = default(NotifyAction);
            List<NotifyAction> Lista = new List<NotifyAction>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.NotifyActionLevelGet(NotifyLevelID);
                while (oReader.Read())
                {
                    _Item = new NotifyAction();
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

        public int NotifyActionLevelUpd(NotifyActionLevelParam Params)
        {
            return ItemDAL.NotifyActionLevelUpd(Params);
        }

        NotifyAction PopulateFromReader(SqlDataReader dr)
        {
            NotifyAction Item = new NotifyAction();
            Item.NotifyActionID = Util.NullNumberToZero(dr["NotifyActionID"]);
            Item.NotifyActionName = Util.NullStringToEmpty(dr["NotifyActionName"]);
            Item.NotifyActionDescr = Util.NullStringToEmpty(dr["NotifyActionDescr"]);
            Item.NotifyActionNotifyGroupID = Util.NullNumberToZero(dr["NotifyActionNotifyGroupID"]);
            return Item;
        }
    }
}
