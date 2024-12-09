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
    public class NotifyUserGroupTime_BLL : BLLBase
    {
        private NotifyUserGroupTime_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public NotifyUserGroupTime_BLL()
        {
            ItemDAL = new NotifyUserGroupTime_DAL();
        }

        public List<NotifyUserGroupTime> NotifyUserGroupTimeGet( int NotifyUserGroupID, int NotifyTimeID, int PageNumber, int PageSize)
        {
            NotifyUserGroupTime _Item = default(NotifyUserGroupTime);
            List<NotifyUserGroupTime> Lista = new List<NotifyUserGroupTime>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.NotifyUserGroupTimeGet( NotifyUserGroupID, NotifyTimeID,
                    PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new NotifyUserGroupTime();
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

        public int NotifyGroupUserUpd(int TenantID, NotifyUserGroupTime Item)
        {
            return ItemDAL.NotifyUserGroupTimeUpd(TenantID, Item);
        }

        public int NotifyGroupUserDel(int AcsUserBadgeID)
        {
            return ItemDAL.NotifyUserGroupTimeDel(AcsUserBadgeID);
        }

        NotifyUserGroupTime PopulateFromReader(SqlDataReader dr)
        {
            NotifyUserGroupTime Item = new NotifyUserGroupTime();
            Item.NotifyUserGroupTimeID = Util.NullNumberToZero(dr["NotifyUserGroupTimeID"]);
            Item.NotifyUserGroupID = Util.NullNumberToZero(dr["NotifyUserGroupID"]);
            Item.NotifyTimeID = Util.NullNumberToZero(dr["NotifyTimeID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
