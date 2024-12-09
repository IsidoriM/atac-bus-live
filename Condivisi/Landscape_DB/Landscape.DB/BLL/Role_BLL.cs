using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Role_BLL : BLLBase
    {
        private Role_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Role_BLL()
        {
            ItemDAL = new Role_DAL();
        }

        public List<Role> RoleGet(int RoleID)
        {
            Role _Item = default(Role);
            List<Role> Lista = new List<Role>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.RoleGet(RoleID);
                while (oReader.Read())
                {
                    _Item = new Role();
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

        public int RoleUpd(Role Item)
        {
            return ItemDAL.RoleUpd(Item);
        }

        public int RoleDel(int RoleID)
        {
            return ItemDAL.RoleDel(RoleID);
        }

        Role PopulateFromReader(SqlDataReader dr)
        {
            Role Item = new Role();
            Item.RoleID = Util.NullNumberToZero(dr["RoleID"]);
            Item.RoleName = Util.NullStringToEmpty(dr["RoleName"]);
            Item.RoleDescr = Util.NullStringToEmpty(dr["RoleDescr"]);
            return Item;
        }
    }
}
