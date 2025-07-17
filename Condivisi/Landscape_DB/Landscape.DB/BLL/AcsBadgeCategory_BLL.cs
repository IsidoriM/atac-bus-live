using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsBadgeCategory_BLL : BLLBase
    {
        private AcsBadgeCategory_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsBadgeCategory_BLL()
        {
            ItemDAL = new AcsBadgeCategory_DAL();
        }

        public List<AcsBadgeCategory> AcsBadgeCategoryGet(int UserID, int AcsBadgeCategoryID, int AcsBadgeID, int AcsCategoryID, int PageNumber, int PageSize)
        {
            AcsBadgeCategory _Item = default(AcsBadgeCategory);
            List<AcsBadgeCategory> Lista = new List<AcsBadgeCategory>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsBadgeCategoryGet(UserID, AcsBadgeCategoryID, AcsBadgeID, AcsCategoryID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsBadgeCategory();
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

        public int AcsBadgeCategoryUpd(int UserID, AcsBadgeCategory Item)
        {
            return ItemDAL.AcsBadgeCategoryUpd(UserID, Item);
        }

        public int AcsBadgeCategoryDel(int UserID, int AcsBadgeCategoryID)
        {
            return ItemDAL.AcsBadgeCategoryDel(UserID, AcsBadgeCategoryID);
        }

        AcsBadgeCategory PopulateFromReader(SqlDataReader dr)
        {
            AcsBadgeCategory Item = new AcsBadgeCategory();
            Item.AcsBadgeCategoryID = Util.NullNumberToZero(dr["AcsBadgeCategoryID"]);
            Item.AcsBadgeID = Util.NullNumberToZero(dr["AcsBadgeID"]);
            Item.AcsCategoryID = Util.NullNumberToZero(dr["AcsCategoryID"]);
            Item.AcsCategoryName = Util.NullStringToEmpty(dr["AcsCategoryName"]);
            Item.AcsBadgeCode = Util.NullStringToEmpty(dr["AcsBadgeCode"]);
            Item.AcsBadgeSN = Util.NullStringToEmpty(dr["AcsBadgeSN"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
