using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsArea_BLL : BLLBase
    {
        private AcsArea_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsArea_BLL()
        {
            ItemDAL = new AcsArea_DAL();
        }

        public List<AcsArea> AcsAreaGet(int TenantID, int AcsAreaID, string AcsAreaName, int AcsLocationID, bool? AcsAreaIsOutside, int PageNumber, int PageSize)
        {
            AcsArea _Item = default(AcsArea);
            List<AcsArea> Lista = new List<AcsArea>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsAreaGet(TenantID, AcsAreaID, AcsAreaName, AcsLocationID, AcsAreaIsOutside, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsArea();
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


        AcsArea PopulateFromReader(SqlDataReader dr)
        {
            AcsArea Item = new AcsArea();
            Item.AcsAreaID = Util.NullNumberToZero(dr["AcsAreaID"]);
            Item.AcsAreaName = Util.NullStringToEmpty(dr["AcsAreaName"]);
            Item.AcsLocationID = Util.NullNumberToZero(dr["AcsLocationID"]);
            Item.AcsAreaDescr = Util.NullStringToEmpty(dr["AcsAreaDescr"]);
            Item.AcsAreaIsOutside = Util.NullBooleanToFalse(dr["AcsAreaIsOutside"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
        public int AcsAreaUpd(AcsArea Item)
        {
            return ItemDAL.AcsAreaUpd(Item);
        }

        public int AcsAreaDel(int AcsBadgeTypeID)
        {
            return ItemDAL.AcsAreaDel(AcsBadgeTypeID);
        }
    }
}
