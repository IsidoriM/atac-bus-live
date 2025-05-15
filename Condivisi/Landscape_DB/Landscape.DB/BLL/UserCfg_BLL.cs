using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class UserCfg_BLL : BLLBase
    {
        private UserCfg_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public UserCfg_BLL()
        {
            ItemDAL = new UserCfg_DAL();
        }

        public List<UserCfg> UserCfgGet(int UserID, string UserCfgPageName)
        {
            UserCfg _Item = default(UserCfg);
            List<UserCfg> Lista = new List<UserCfg>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.UserCfgGet(UserID, UserCfgPageName);

                while (oReader.Read())
                {
                    _Item = new UserCfg();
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

        public int UserCfgUpd(UserCfgUpdParam Item)
        {
            return ItemDAL.UserCfgUpd(Item);
        }

        public int UserCfgAllUpd(UserCfgAllUpdParam Item)
        {
            return ItemDAL.UserCfgAllUpd(Item);
        }

        UserCfg PopulateFromReader(SqlDataReader dr)
        {
            UserCfg Item = new UserCfg();
            Item.UserCfgKeyName = Util.NullStringToEmpty(dr["UserCfgKeyName"]);
            Item.UserCfgValue = Util.NullStringToEmpty(dr["UserCfgValue"]);
            return Item;
        }
    }
}
