using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class MultiAttribStateClass_BLL : BLLBase
    {
        private MultiAttribStateClass_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public MultiAttribStateClass_BLL()
        {
            ItemDAL = new MultiAttribStateClass_DAL();
        }

        public List<MultiAttribStateClass> MultiAttribStateClassGet(int MultiAttribStateClassID, String MultiAttribStateClassName, int PageNumber, int PageSize)
        {
            MultiAttribStateClass _Item = default(MultiAttribStateClass);
            List<MultiAttribStateClass> Lista = new List<MultiAttribStateClass>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.MultiAttribStateClassGet(MultiAttribStateClassID, MultiAttribStateClassName, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new MultiAttribStateClass();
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

        public int MultiAttribStateClassUpd(MultiAttribStateClass Item)
        {
            return ItemDAL.MultiAttribStateClassUpd(Item);
        }

        public int MultiAttribStateClassDel(int MultiAttribStateClassID)
        {
            return ItemDAL.MultiAttribStateClassDel(MultiAttribStateClassID);
        }

        MultiAttribStateClass PopulateFromReader(SqlDataReader dr)
        {
            MultiAttribStateClass Item = new MultiAttribStateClass();
            Item.MultiAttribStateClassID = Util.NullNumberToZero(dr["MultiAttribStateClassID"]);
            Item.MultiAttribStateClassName = Util.NullStringToEmpty(dr["MultiAttribStateClassName"]);
            Item.MultiAttribStateClassDescr = Util.NullStringToEmpty(dr["MultiAttribStateClassDescr"]);
            Item.MultiAttribStateClassDeleteDate = Util.NullDateTimeToDBNull(dr["MultiAttribStateClassDeleteDate"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
