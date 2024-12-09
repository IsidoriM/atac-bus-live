using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class MultiAttrib_BLL : BLLBase
    {
        private MultiAttrib_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public MultiAttrib_BLL()
        {
            ItemDAL = new MultiAttrib_DAL();
        }

        public List<MultiAttrib> MultiAttribGet(int MultiAttribID, int PageNumber, int PageSize, String MultiAttribName)
        {
            MultiAttrib _Item = default(MultiAttrib);
            List<MultiAttrib> Lista = new List<MultiAttrib>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.MultiAttribGet(MultiAttribID, PageNumber, PageSize, MultiAttribName);
                while (oReader.Read())
                {
                    _Item = new MultiAttrib();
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

        public int MultiAttribUpd(MultiAttrib Item)
        {
            return ItemDAL.MultiAttribUpd(Item);
        }

        public int MultiAttribDel(int MultiAttribID)
        {
            return ItemDAL.MultiAttribDel(MultiAttribID);
        }

        public int MultiAttribChkAdd(int MultiAttribID, int AttribID)
        {
            return ItemDAL.MultiAttribChkAdd(MultiAttribID, AttribID);
        }

        MultiAttrib PopulateFromReader(SqlDataReader dr)
        {
            MultiAttrib Item = new MultiAttrib();
            Item.MultiAttribID = Util.NullNumberToZero(dr["MultiAttribID"]);
            Item.MultiAttribName = Util.NullStringToEmpty(dr["MultiAttribName"]);
            Item.MultiAttribDescr = Util.NullStringToEmpty(dr["MultiAttribDescr"]);
            Item.MultiAttribDisableHistory = Util.NullBooleanToFalse(dr["MultiAttribDisableHistory"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
