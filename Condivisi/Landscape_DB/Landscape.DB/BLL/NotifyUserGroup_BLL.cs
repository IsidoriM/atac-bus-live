using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.BLL
{
    public class NotifyUserGroup_BLL : BLLBase
    {
        private NotifyUserGroup_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public NotifyUserGroup_BLL()
        {
            ItemDAL = new NotifyUserGroup_DAL();
        }

        public List<NotifyUserGroup> NotifyUserGroupGet(int NotifyUserGroupID, int NotifyUserID, int NotifyGroupID, int PageNumber, int PageSize)
        {
            NotifyUserGroup _Item = default(NotifyUserGroup);
            List<NotifyUserGroup> Lista = new List<NotifyUserGroup>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.NotifyUserGroupGet(NotifyUserGroupID, NotifyUserID, NotifyGroupID,
                    PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new NotifyUserGroup();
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

        public int NotifyUserGroupUpd(int TenantID, NotifyUserGroup Item)
        {
            return ItemDAL.NotifyUserGroupUpd(TenantID, Item);
        }

        public int NotifyUserGroupDel(int NotifyUserGroupID)
        {
            return ItemDAL.NotifyUserGroupDel(NotifyUserGroupID);
        }

        NotifyUserGroup PopulateFromReader(SqlDataReader dr)
        {
            NotifyUserGroup Item = new NotifyUserGroup();
            Item.NotifyUserGroupID = Util.NullNumberToZero(dr["NotifyUserGroupID"]);
            Item.NotifyUserID = Util.NullNumberToZero(dr["NotifyUserID"]);
            Item.NotifyGroupID = Util.NullNumberToZero(dr["NotifyGroupID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
