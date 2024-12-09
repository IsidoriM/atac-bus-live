using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsTimeCategoryGroup_BLL : BLLBase
    {
        private AcsTimeCategoryGroup_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsTimeCategoryGroup_BLL()
        {
            ItemDAL = new AcsTimeCategoryGroup_DAL();
        }

        public List<AcsTimeCategoryGroup> AcsTimeCategoryGroupGet(int AcsTimeCategoryGroupID, int AcsAuthCategoryGroupID, int AcsTimeID, int AcsGateGroupID, int AcsCategoryID, int PageNumber, int PageSize)
        {
            AcsTimeCategoryGroup _Item = default(AcsTimeCategoryGroup);
            List<AcsTimeCategoryGroup> Lista = new List<AcsTimeCategoryGroup>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsTimeCategoryGroupGet(AcsTimeCategoryGroupID, AcsAuthCategoryGroupID, AcsTimeID, AcsGateGroupID, AcsCategoryID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsTimeCategoryGroup();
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

        public int AcsTimeCategoryGroupUpd(AcsTimeCategoryGroup Item)
        {
            return ItemDAL.AcsTimeCategoryGroupUpd(Item);
        }

        public int AcsTimeCategoryGroupDel(int AcsTimeCategoryGroupID)
        {
            return ItemDAL.AcsTimeCategoryGroupDel(AcsTimeCategoryGroupID);
        }

        AcsTimeCategoryGroup PopulateFromReader(SqlDataReader dr)
        {
            AcsTimeCategoryGroup Item = new AcsTimeCategoryGroup();
            Item.AcsTimeCategoryGroupID = Util.NullNumberToZero(dr["AcsTimeCategoryGroupID"]);
            Item.AcsAuthCategoryGroupID = Util.NullNumberToZero(dr["AcsAuthCategoryGroupID"]);
            Item.AcsTimeID = Util.NullNumberToZero(dr["AcsTimeID"]);
            Item.AcsTimeName = Util.NullStringToEmpty(dr["AcsTimeName"]);
            Item.AcsGateGroupID = Util.NullNumberToZero(dr["AcsGateGroupID"]);
            Item.AcsGateGroupName = Util.NullStringToEmpty(dr["AcsGateGroupName"]);
            Item.AcsCategoryID = Util.NullNumberToZero(dr["AcsCategoryID"]);
            Item.AcsCategoryName = Util.NullStringToEmpty(dr["AcsCategoryName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
