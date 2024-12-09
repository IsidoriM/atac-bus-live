using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsGroupFreeAccess_BLL : BLLBase
    {
        private AcsGroupFreeAccess_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsGroupFreeAccess_BLL()
        {
            ItemDAL = new AcsGroupFreeAccess_DAL();
        }

        public List<AcsGroupFreeAccess> AcsGroupFreeAccessGet(int AcsGroupFreeAccessID, int AcsGateGroupID, int AcsTimeID, int PageNumber, int PageSize)
        {
            AcsGroupFreeAccess _Item = default(AcsGroupFreeAccess);
            List<AcsGroupFreeAccess> Lista = new List<AcsGroupFreeAccess>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsGroupFreeAccessGet(AcsGroupFreeAccessID, AcsGateGroupID, AcsTimeID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsGroupFreeAccess();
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

        public int AcsGroupFreeAccessUpd(int TenantID, AcsGroupFreeAccess Item)
        {
            return ItemDAL.AcsGroupFreeAccessUpd(TenantID, Item);
        }

        public int AcsGroupFreeAccessDel(int TenantID, int AcsGroupFreeAccessID)
        {
            return ItemDAL.AcsGroupFreeAccessDel(TenantID, AcsGroupFreeAccessID);
        }

        AcsGroupFreeAccess PopulateFromReader(SqlDataReader dr)
        {
            AcsGroupFreeAccess Item = new AcsGroupFreeAccess();
            Item.AcsGroupFreeAccessID = Util.NullNumberToZero(dr["AcsGroupFreeAccessID"]);
            Item.AcsGateGroupID = Util.NullNumberToZero(dr["AcsGateGroupID"]);
            Item.AcsTimeID = Util.NullNumberToZero(dr["AcsTimeID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
