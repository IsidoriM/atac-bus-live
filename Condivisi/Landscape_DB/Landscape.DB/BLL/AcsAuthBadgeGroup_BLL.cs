using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsAuthBadgeGroup_BLL : BLLBase
    {
        private AcsAuthBadgeGroup_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsAuthBadgeGroup_BLL()
        {
            ItemDAL = new AcsAuthBadgeGroup_DAL();
        }

        public List<AcsAuthBadgeGroup> AcsAuthBadgeGroupGet(int TenantID, int AcsAuthBadgeGroupID, int AcsBadgeID, int AcsGateGroupID, int PageNumber, int PageSize)
        {
            AcsAuthBadgeGroup _Item = default(AcsAuthBadgeGroup);
            List<AcsAuthBadgeGroup> Lista = new List<AcsAuthBadgeGroup>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsAuthBadgeGroupGet(TenantID, AcsAuthBadgeGroupID, AcsBadgeID, AcsGateGroupID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsAuthBadgeGroup();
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

        public int AcsAuthBadgeGroupUpd(int TenantID, AcsAuthBadgeGroup Item)
        {
            return ItemDAL.AcsAuthBadgeGroupUpd(TenantID, Item);
        }

        public int AcsAuthBadgeGroupDel(int TenantID, int AcsAuthBadgeGroupID)
        {
            return ItemDAL.AcsAuthBadgeGroupDel(TenantID, AcsAuthBadgeGroupID);
        }

        AcsAuthBadgeGroup PopulateFromReader(SqlDataReader dr)
        {
            AcsAuthBadgeGroup Item = new AcsAuthBadgeGroup();
            Item.AcsAuthBadgeGroupID = Util.NullNumberToZero(dr["AcsAuthBadgeGroupID"]);
            Item.AcsBadgeID = Util.NullNumberToZero(dr["AcsBadgeID"]);
            Item.AcsGateGroupID = Util.NullNumberToZero(dr["AcsGateGroupID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
