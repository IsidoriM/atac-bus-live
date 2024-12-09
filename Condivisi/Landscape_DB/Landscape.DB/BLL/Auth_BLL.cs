using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Auth_BLL : BLLBase
    {
        private Auth_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Auth_BLL()
        {
            ItemDAL = new Auth_DAL();
        }

        public List<Auth> AuthGet(int AuthID)
        {
            Auth _Item = default(Auth);
            List<Auth> Lista = new List<Auth>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AuthGet(AuthID);
                while (oReader.Read())
                {
                    _Item = new Auth();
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

        public int AuthUpd(Auth Item)
        {
            return ItemDAL.AuthUpd(Item);
        }

        public int AuthDel(int AuthID)
        {
            return ItemDAL.AuthDel(AuthID);
        }

        Auth PopulateFromReader(SqlDataReader dr)
        {
            Auth Item = new Auth();
            Item.AuthID = Util.NullNumberToZero(dr["AuthID"]);
            Item.AuthRoleID = Util.NullNumberToZero(dr["AuthRoleID"]);
            Item.AuthGrantID = Util.NullNumberToZero(dr["AuthGrantID"]);
            return Item;
        }
    }
}
