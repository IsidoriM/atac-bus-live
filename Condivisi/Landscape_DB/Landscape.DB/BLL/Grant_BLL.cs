using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Grant_BLL : BLLBase
    {
        private Grant_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Grant_BLL()
        {
            ItemDAL = new Grant_DAL();
        }

        public List<Grant> GrantGet(int GrantID)
        {
            Grant _Item = default(Grant);
            List<Grant> Lista = new List<Grant>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.GrantGet(GrantID);
                while (oReader.Read())
                {
                    _Item = new Grant();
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

        public int GrantUpd(Grant Item)
        {
            return ItemDAL.GrantUpd(Item);
        }

        public int GrantDel(int GrantID)
        {
            return ItemDAL.GrantDel(GrantID);
        }

        Grant PopulateFromReader(SqlDataReader dr)
        {
            Grant Item = new Grant();
            Item.GrantID = Util.NullNumberToZero(dr["GrantID"]);
            Item.GrantName = Util.NullStringToEmpty(dr["GrantName"]);
            Item.GrantDescr = Util.NullStringToEmpty(dr["GrantDescr"]);
            return Item;
        }
    }
}
