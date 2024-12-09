using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsBadgeType_BLL : BLLBase
    {
        private AcsBadgeType_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsBadgeType_BLL()
        {
            ItemDAL = new AcsBadgeType_DAL();
        }

        public List<AcsBadgeType> AcsBadgeTypeGet(int AcsBadgeTypeID, string AcsBadgeTypeName, int PageNumber, int PageSize)
        {
            AcsBadgeType _Item = default(AcsBadgeType);
            List<AcsBadgeType> Lista = new List<AcsBadgeType>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsBadgeTypeGet(AcsBadgeTypeID, AcsBadgeTypeName, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsBadgeType();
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

        public int AcsBadgeTypeUpd(AcsBadgeType Item)
        {
            return ItemDAL.AcsBadgeTypeUpd(Item);
        }

        public int AcsBadgeTypeDel(int AcsBadgeTypeID)
        {
            return ItemDAL.AcsBadgeTypeDel(AcsBadgeTypeID);
        }

        AcsBadgeType PopulateFromReader(SqlDataReader dr)
        {
            AcsBadgeType Item = new AcsBadgeType();
            Item.AcsBadgeTypeID = Util.NullNumberToZero(dr["AcsBadgeTypeID"]);
            Item.AcsBadgeTypeName = Util.NullStringToEmpty(dr["AcsBadgeTypeName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
