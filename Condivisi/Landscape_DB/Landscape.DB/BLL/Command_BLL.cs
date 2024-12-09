using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Command_BLL : BLLBase
    {
        private Command_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Command_BLL()
        {
            ItemDAL = new Command_DAL();
        }

        public List<Command> CommandGet(int CommandID, int PmlDeviceID)
        {
            Command _Item = default(Command);
            List<Command> Lista = new List<Command>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.CommandGet(CommandID, PmlDeviceID);
                while (oReader.Read())
                {
                    _Item = new Command();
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

        public int CommandAdd(int UserID, Command Item, ref int PmlDeviceID)
        {
            return ItemDAL.CommandAdd(UserID, Item, ref PmlDeviceID);
        }

        public int CommandDel(int UserID, int CommandID)
        {
            return ItemDAL.CommandDel(UserID, CommandID);
        }

        Command PopulateFromReader(SqlDataReader dr)
        {
            Command Item = new Command();
            Item.CommandID = Util.NullNumberToZero(dr["CommandID"]);
            Item.CommandTypeID = Util.NullNumberToZero(dr["CommandTypeID"]);
            Item.CommandDate = Util.NullDateTimeToMin(dr["CommandDate"]);
            Item.CommandDeviceID = Util.NullNumberToZero(dr["CommandDeviceID"]);
            Item.CommandParams = Util.NullStringToEmpty(dr["CommandParams"]);
            Item.CommandUserID = Util.NullNumberToZero(dr["CommandUserID"]);
            return Item;
        }
    }
}
