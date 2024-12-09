using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Config_BLL : BLLBase
    {
        private Config_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Config_BLL()
        {
            ItemDAL = new Config_DAL();
        }

        public List<Config> ConfigGet(int ConfigID, int ConfigIDMin, int ConfigIDMax, String ConfigName)
        {
            Config _Item = default(Config);
            List<Config> Lista = new List<Config>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ConfigGet(ConfigID, ConfigIDMin, ConfigIDMax, ConfigName);
                while (oReader.Read())
                {
                    _Item = new Config();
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

        public int ConfigUpd(Config Item)
        {
            return ItemDAL.ConfigUpd(Item);
        }

        Config PopulateFromReader(SqlDataReader dr)
        {
            Config Item = new Config();
            Item.ConfigID = Util.NullNumberToZero(dr["ConfigID"]);
            Item.ConfigName = Util.NullStringToEmpty(dr["ConfigName"]);
            Item.ConfigValue1 = Util.NullStringToEmpty(dr["ConfigValue1"]);
            Item.ConfigValue2 = Util.NullStringToEmpty(dr["ConfigValue2"]);
            Item.ConfigValue3 = Util.NullStringToEmpty(dr["ConfigValue3"]);
            Item.ConfigValue4 = Util.NullStringToEmpty(dr["ConfigValue4"]);
            return Item;
        }
    }
}
