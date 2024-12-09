using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class ViewLayout_BLL : BLLBase
    {
        private ViewLayout_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public ViewLayout_BLL()
        {
            ItemDAL = new ViewLayout_DAL();
        }

        public List<ViewLayout> ViewLayoutGet(int ViewLayoutID, String ViewLayoutName, int PageNumber, int PageSize)
        {
            ViewLayout _Item = default(ViewLayout);
            List<ViewLayout> Lista = new List<ViewLayout>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ViewLayoutGet(ViewLayoutID, ViewLayoutName, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new ViewLayout();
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

        //public int ViewLayoutUpd(ViewLayout Item)
        //{
        //    return ItemDAL.ViewLayoutUpd(Item);
        //}

        //public int ViewLayoutDel(int ViewLayoutID)
        //{
        //    return ItemDAL.ViewLayoutDel(ViewLayoutID);
        //}

        ViewLayout PopulateFromReader(SqlDataReader dr)
        {
            ViewLayout Item = new ViewLayout();
            Item.ViewLayoutID = Util.NullNumberToZero(dr["ViewLayoutID"]);
            Item.ViewLayoutDescr = Util.NullStringToEmpty(dr["ViewLayoutDescr"]);
            Item.ViewLayoutName = Util.NullStringToEmpty(dr["ViewLayoutName"]);
            Item.ViewLayoutWidth = Util.NullNumberToZero(dr["ViewLayoutWidth"]);
            Item.ViewLayoutHeight = Util.NullNumberToZero(dr["ViewLayoutHeight"]);
            Item.ViewLayoutFps = Util.NullNumberToZero(dr["ViewLayoutFps"]);
            Item.ViewLayoutThumb = !dr.IsDBNull(dr.GetOrdinal("ViewLayoutThumb")) ? dr.GetSqlBinary(dr.GetOrdinal("ViewLayoutThumb")).Value : null;
            return Item;
        }
    }
}
