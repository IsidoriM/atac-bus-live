using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Patrol_BLL : BLLBase
    {
        private Patrol_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Patrol_BLL()
        {
            ItemDAL = new Patrol_DAL();
        }

        public List<Patrol> PatrolGet(int PageNumber, int PageSize)
        {
            Patrol _Item = default(Patrol);
            List<Patrol> Lista = new List<Patrol>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.PatrolGet(PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new Patrol();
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

        public int PatrolUpd(Patrol Item)
        {
            return ItemDAL.PatrolUpd(Item);
        }

        public int PatrolDel(int PatrolID)
        {
            return ItemDAL.PatrolDel(PatrolID);
        }

        Patrol PopulateFromReader(SqlDataReader dr)
        {
            Patrol Item = new Patrol();
            Item.PatrolID = Util.NullNumberToZero(dr["PatrolID"]);
            Item.PatrolName = Util.NullStringToEmpty(dr["PatrolName"]);
            Item.PatrolTime = Util.NullNumberToZero(dr["PatrolTime"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
