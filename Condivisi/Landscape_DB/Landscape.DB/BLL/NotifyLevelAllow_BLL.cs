using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class NotifyLevelAllow_BLL : BLLBase
    {
        private NotifyLevelAllow_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public NotifyLevelAllow_BLL()
        {
            ItemDAL = new NotifyLevelAllow_DAL();
        }

        public List<NotifyLevelAllow> NotifyLevelAllowAttribGet(int DeviceID)
        {
            NotifyLevelAllow _Item = default(NotifyLevelAllow);
            List<NotifyLevelAllow> Lista = new List<NotifyLevelAllow>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.NotifyLevelAllowAttribGet(DeviceID);
                while (oReader.Read())
                {
                    _Item = new NotifyLevelAllow();
                    _Item = PopulateFromReaderAttrib(oReader);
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

        NotifyLevelAllow PopulateFromReaderAttrib(SqlDataReader dr)
        {
            NotifyLevelAllow Item = new NotifyLevelAllow();
            Item.AttribID = Util.NullNumberToZero(dr["AttribID"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.MultiAttribID = Util.NullNumberToZero(dr["MultiAttribID"]);
            Item.MultiAttribName = Util.NullStringToEmpty(dr["MultiAttribName"]);
            return Item;
        }
       
    }
}
