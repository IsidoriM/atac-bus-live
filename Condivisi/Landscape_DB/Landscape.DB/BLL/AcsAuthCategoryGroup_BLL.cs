using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsAuthCategoryGroup_BLL : BLLBase
    {
        private AcsAuthCategoryGroup_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsAuthCategoryGroup_BLL()
        {
            ItemDAL = new AcsAuthCategoryGroup_DAL();
        }

        public List<AcsAuthCategoryGroup> AcsAuthCategoryGroupGet(int AcsAuthCategoryGroupID, int AcsGateGroupID, int AcsCategoryID, int PageNumber, int PageSize)
        {
            AcsAuthCategoryGroup _Item = default(AcsAuthCategoryGroup);
            List<AcsAuthCategoryGroup> Lista = new List<AcsAuthCategoryGroup>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsAuthCategoryGroupGet(AcsAuthCategoryGroupID, AcsGateGroupID, AcsCategoryID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsAuthCategoryGroup();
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

        public int AcsAuthCategoryGroupUpd(int TenantID, AcsAuthCategoryGroup Item)
        {
            return ItemDAL.AcsAuthCategoryGroupUpd(TenantID, Item);
        }

        public int AcsAuthCategoryGroupDel(int AcsAuthCategoryGroupID)
        {
            return ItemDAL.AcsAuthCategoryGroupDel(AcsAuthCategoryGroupID);
        }

        AcsAuthCategoryGroup PopulateFromReader(SqlDataReader dr)
        {
            AcsAuthCategoryGroup Item = new AcsAuthCategoryGroup();
            Item.AcsAuthCategoryGroupID = Util.NullNumberToZero(dr["AcsAuthCategoryGroupID"]);
            Item.AcsGateGroupID = Util.NullNumberToZero(dr["AcsGateGroupID"]);
            Item.AcsCategoryID = Util.NullNumberToZero(dr["AcsCategoryID"]);
            Item.AcsGateGroupName = Util.NullStringToEmpty(dr["AcsGateGroupName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
