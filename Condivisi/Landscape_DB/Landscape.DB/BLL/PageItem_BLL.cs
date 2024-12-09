using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class PageItem_BLL : BLLBase
    {
        private PageItem_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public PageItem_BLL()
        {
            ItemDAL = new PageItem_DAL();
        }

        public List<PageItem> PageItemGet(int PageID, int PageItemParentID)
        {
            PageItem _Item = default(PageItem);
            List<PageItem> Lista = new List<PageItem>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.PageItemGet(PageID, PageItemParentID);
                while (oReader.Read())
                {
                    _Item = new PageItem();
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

        public int PageItemUpd(PageItem Item)
        {
            return ItemDAL.PageItemUpd(Item);
        }

        public int PageItemDel(int PageItemID)
        {
            return ItemDAL.PageItemDel(PageItemID);
        }

        PageItem PopulateFromReader(SqlDataReader dr)
        {
            PageItem Item = new PageItem();
            Item.PageItemID = Util.NullNumberToZero(dr["PageItemID"]);
            Item.PageItemName = Util.NullStringToEmpty(dr["PageItemName"]);
            Item.PageItemPageID = Util.NullNumberToZero(dr["PageItemPageID"]);
            Item.PageItemPageItemTypeID = Util.NullNumberToZero(dr["PageItemPageItemTypeID"]);
            Item.PageItemParentID = Util.NullNumberToZero(dr["PageItemParentID"]);
            Item.NodeLevel = Util.NullNumberToZero(dr["NodeLevel"]);
            Item.PageItemAttribs = Util.NullStringToEmpty(dr["PageItemAttribs"]);
            Item.PageItemTypeName = Util.NullStringToEmpty(dr["PageItemTypeName"]);
            return Item;
        }
    }
}
