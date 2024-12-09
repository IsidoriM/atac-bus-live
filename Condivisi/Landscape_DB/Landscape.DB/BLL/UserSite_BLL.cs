using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class UserSite_BLL : BLLBase
    {
        private UserSite_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public UserSite_BLL()
        {
            ItemDAL = new UserSite_DAL();
        }

        public List<UserSite> UserSiteGet(int UserSiteUserID)
        {
            UserSite _Item = default(UserSite);
            List<UserSite> Lista = new List<UserSite>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.UserSiteGet(UserSiteUserID);
                while (oReader.Read())
                {
                    _Item = new UserSite();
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

        public int UserSiteUpd(UserSite Item)
        {
            return ItemDAL.UserSiteUpd(Item);
        }

        public int UserSiteDel(int UserID)
        {
            return ItemDAL.UserSiteDel(UserID);
        }

        UserSite PopulateFromReader(SqlDataReader dr)
        {
            UserSite Item = new UserSite();
            Item.UserSiteID = Util.NullNumberToZero(dr["UserSiteID"]);
            Item.UserSiteSiteID = Util.NullNumberToZero(dr["UserSiteSiteID"]);
            Item.UserSiteUserID = Util.NullNumberToZero(dr["UserSiteUserID"]);
            return Item;
        }
    }
}
