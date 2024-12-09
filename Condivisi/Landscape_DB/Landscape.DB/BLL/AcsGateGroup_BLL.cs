using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsGateGroup_BLL : BLLBase
    {
        private AcsGateGroup_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsGateGroup_BLL()
        {
            ItemDAL = new AcsGateGroup_DAL();
        }

        public List<AcsGateGroup> AcsGateGroupGet(int UserID, int TenantID, int AcsGateGroupID, string AcsGateGroupName, int AcsGateGroupLocationID, string AcsGateGroupLocationName, int PageNumber, int PageSize)
        {
            AcsGateGroup _Item = default(AcsGateGroup);
            List<AcsGateGroup> Lista = new List<AcsGateGroup>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsGateGroupGet(UserID, TenantID, AcsGateGroupID, AcsGateGroupName, AcsGateGroupLocationID, AcsGateGroupLocationName, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsGateGroup();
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

        public int AcsGateGroupUpd(int UserID, int TenantID, AcsGateGroup Item)
        {
            return ItemDAL.AcsGateGroupUpd(UserID, TenantID, Item);
        }

        public int AcsGateGroupDel(int TenantID, int AcsGateGroupID)
        {
            return ItemDAL.AcsGateGroupDel(TenantID, AcsGateGroupID);
        }

        AcsGateGroup PopulateFromReader(SqlDataReader dr)
        {
            AcsGateGroup Item = new AcsGateGroup();
            Item.AcsGateGroupID = Util.NullNumberToZero(dr["AcsGateGroupID"]);
            Item.AcsGateGroupName = Util.NullStringToEmpty(dr["AcsGateGroupName"]);
            Item.AcsGateGroupLocationID = Util.NullNumberToZero(dr["AcsGateGroupLocationID"]);
            Item.AcsGateGroupLocationName = Util.NullStringToEmpty(dr["AcsGateGroupLocationName"]);
            Item.TenantID = Util.NullNumberToZero(dr["TenantID"]);
            Item.TenantName = Util.NullStringToEmpty(dr["TenantName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
