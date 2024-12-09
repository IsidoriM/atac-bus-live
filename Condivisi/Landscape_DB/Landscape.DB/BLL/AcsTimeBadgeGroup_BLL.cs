using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsTimeBadgeGroup_BLL : BLLBase
    {
        private AcsTimeBadgeGroup_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsTimeBadgeGroup_BLL()
        {
            ItemDAL = new AcsTimeBadgeGroup_DAL();
        }

        public List<AcsTimeBadgeGroup> AcsTimeBadgeGroupGet(int AcsTimeBadgeGroupID, int AcsAuthBadgeGroupID, int AcsTimeID, int PageNumber, int PageSize)
        {
            AcsTimeBadgeGroup _Item = default(AcsTimeBadgeGroup);
            List<AcsTimeBadgeGroup> Lista = new List<AcsTimeBadgeGroup>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsTimeBadgeGroupGet(AcsTimeBadgeGroupID, AcsAuthBadgeGroupID, AcsTimeID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsTimeBadgeGroup();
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

        public int AcsTimeBadgeGroupUpd(int TenantID, AcsTimeBadgeGroup Item)
        {
            return ItemDAL.AcsTimeBadgeGroupUpd(TenantID, Item);
        }

        public int AcsTimeBadgeGroupDel(int TenantID, int AcsTimeBadgeGroupID)
        {
            return ItemDAL.AcsTimeBadgeGroupDel(TenantID, AcsTimeBadgeGroupID);
        }

        AcsTimeBadgeGroup PopulateFromReader(SqlDataReader dr)
        {
            AcsTimeBadgeGroup Item = new AcsTimeBadgeGroup();
            Item.AcsTimeBadgeGroupID = Util.NullNumberToZero(dr["AcsTimeBadgeGroupID"]);
            Item.AcsAuthBadgeGroupID = Util.NullNumberToZero(dr["AcsAuthBadgeGroupID"]);
            Item.AcsTimeID = Util.NullNumberToZero(dr["AcsTimeID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
