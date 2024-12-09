using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class View_BLL : BLLBase
    {
        private View_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public View_BLL()
        {
            ItemDAL = new View_DAL();
        }

        public List<View> ViewGet(int ViewID, String ViewName, int PageNumber, int PageSize, bool Patrol)
        {
            View _Item = default(View);
            List<View> Lista = new List<View>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ViewGet(ViewID, ViewName, PageNumber, PageSize, Patrol);
                while (oReader.Read())
                {
                    _Item = new View();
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

        public int ViewUpd(View Item)
        {
            return ItemDAL.ViewUpd(Item);
        }

        public int ViewDel(int ViewID)
        {
            return ItemDAL.ViewDel(ViewID);
        }

        View PopulateFromReader(SqlDataReader dr)
        {
            View Item = new View();
            Item.ViewID = Util.NullNumberToZero(dr["ViewID"]);
            Item.ViewName = Util.NullStringToEmpty(dr["ViewName"]);
            Item.ViewDescr = Util.NullStringToEmpty(dr["ViewDescr"]);
            Item.ViewViewLayoutID = Util.NullNumberToZero(dr["ViewViewLayoutID"]);
            Item.ViewLayoutName = Util.NullStringToEmpty(dr["ViewLayoutName"]);
            Item.ViewLayoutThumb = !dr.IsDBNull(dr.GetOrdinal("ViewLayoutThumb")) ? dr.GetSqlBinary(dr.GetOrdinal("ViewLayoutThumb")).Value : null;
            Item.IsPatrol = Util.NullBooleanToFalse(dr["IsPatrol"]);
            Item.PatrolTime = Util.NullNumberToZero(dr["PatrolTime"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
